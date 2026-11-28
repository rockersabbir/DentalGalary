using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DG.Common;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class DentalSyndromeResponseModel
    {
        public int? PatientSyndromeConfigurationId { get; set; }
        public string SyndromeName { get; set; }
        public bool IsQuestionType { get; set; }
        public bool? Response { get; set; }
        public int DisplayOrder { get; set; }
    }

    [NotMapped]
    public class DentalPatientOperationModel : DentalPatientOperation
    {
        public const int MaxAttachmentCount = 20;
        public const int MaxAttachmentBytes = 5 * 1024 * 1024;
        private static readonly string[] AllowedAttachmentExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf" };

        private DentalPatientOperationService _operationService;
        private PatientService _patientService;
        private PatientSyndromeConfigurationService _syndromeService;
        private CompanyService _companyService;
        private AttachementFileModel _attachmentModel;

        public List<DentalPatientOperationItem> ItemList { get; set; }
        public List<DentalSyndromeResponseModel> SyndromeResponseList { get; set; }
        public IEnumerable<SelectListItem> PatientSelectLists { get; set; }
        public Company Clinic { get; set; }
        public HttpPostedFileBase[] UploadedFiles { get; set; }
        public IList<AttachementFile> ExistingFiles { get; set; }

        public DentalPatientOperationModel()
        {
            _operationService = new DentalPatientOperationService();
            _patientService = new PatientService();
            _syndromeService = new PatientSyndromeConfigurationService();
            _companyService = new CompanyService();
            _attachmentModel = new AttachementFileModel();
            ExistingFiles = new List<AttachementFile>();

            OperationDate = DateTime.Now;
            SerialNumber = "Auto";
            Clinic = _companyService.GetCompanies();
            PatientSelectLists = _patientService.GetActivePatients(BranchContext.GetFilterBranchId()).Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = string.Format("{0} ({1}) {2}", c.Name, c.PatientCode, string.IsNullOrEmpty(c.ContactNumber) ? "" : "- " + c.ContactNumber)
            });
            SyndromeResponseList = BuildSyndromeResponses(null);
            ItemList = new List<DentalPatientOperationItem>
            {
                new DentalPatientOperationItem { ItemDate = DateTime.Now }
            };
        }

        public DentalPatientOperationModel(int id) : this()
        {
            var entry = _operationService.GetDentalPatientOperationById(id);
            if (entry != null)
            {
                Id = entry.Id;
                SerialNumber = entry.SerialNumber;
                PatientId = entry.PatientId;
                Patient = entry.Patient;
                OperationDate = entry.OperationDate;
                ChiefComplaint = entry.ChiefComplaint;
                Investigation = entry.Investigation;
                Diagnosis = entry.Diagnosis;
                Treatment = entry.Treatment;
                BranchId = entry.BranchId;
                Branch = entry.Branch;
                SyndromeCollection = entry.SyndromeCollection;
                ItemCollection = entry.ItemCollection;
                CreatedAt = entry.CreatedAt;
                CreatedBy = entry.CreatedBy;
                CreatedByUser = entry.CreatedByUser;
                UpdatedAt = entry.UpdatedAt;
                UpdatedBy = entry.UpdatedBy;
                UpdatedByUser = entry.UpdatedByUser;
                Status = entry.Status;
                SyndromeResponseList = BuildSyndromeResponses(entry.SyndromeCollection);
                ItemList = (entry.ItemCollection != null && entry.ItemCollection.Any())
                    ? entry.ItemCollection.OrderBy(x => x.ItemDate).ThenBy(x => x.Id).ToList()
                    : new List<DentalPatientOperationItem> { new DentalPatientOperationItem { ItemDate = DateTime.Now } };
                LoadExistingFiles();
            }
        }

        public int AddDentalPatientOperation()
        {
            base.Status = 1;
            base.CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            base.BranchId = BranchContext.GetStampBranchId(BranchId);
            PrepareChildCollections();
            return _operationService.AddDentalPatientOperation(this);
        }

        public void EditDentalPatientOperation()
        {
            base.UpdatedAt = DateTime.Now;
            base.UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            PrepareChildCollections();
            _operationService.EditDentalPatientOperation(this);
        }

        public List<DentalPatientOperation> GetDentalPatientOperationPagedList(DentalPatientOperationSearchModel model)
        {
            var list = _operationService.GetDentalPatientOperationPagedList(model.Page, model.PageSize, model.SDateFrom, model.SDateTo,
                model.SSerialNumber, model.SPatientName, model.SPatientId, BranchContext.GetFilterBranchId(), model.Sort, model.SortDir, out int totalRecords, out int recordsFiltered).ToList();
            model.TotalRecords = recordsFiltered;
            return list;
        }

        public void DeleteDentalPatientOperation(int id)
        {
            _operationService.DeleteDentalPatientOperation(id, AuthenticatedUser.GetUserFromIdentity().UserId.ToString());
        }

        public void LoadExistingFiles()
        {
            if (Id > 0)
            {
                ExistingFiles = _attachmentModel.GetFilesByFormCode(FormCode.Dental_Patient_Operation, Id).ToList();
            }
            else
            {
                ExistingFiles = new List<AttachementFile>();
            }
        }

        public string SaveUploadedFiles(int operationId, HttpFileCollectionBase requestFiles = null)
        {
            var files = new List<HttpPostedFileBase>();
            if (UploadedFiles != null)
            {
                files.AddRange(UploadedFiles.Where(f => f != null && f.ContentLength > 0));
            }
            if (files.Count == 0 && requestFiles != null && requestFiles.Count > 0)
            {
                for (int i = 0; i < requestFiles.Count; i++)
                {
                    var posted = requestFiles[i];
                    var key = requestFiles.AllKeys[i];
                    if (posted != null && posted.ContentLength > 0 &&
                        (string.IsNullOrEmpty(key) || key.Equals("UploadedFiles", StringComparison.OrdinalIgnoreCase)))
                    {
                        files.Add(posted);
                    }
                }
            }
            if (files.Count == 0)
            {
                return null;
            }

            var warnings = new List<string>();
            var existingCount = _attachmentModel.GetFilesByFormCode(FormCode.Dental_Patient_Operation, operationId).Count();
            var remaining = MaxAttachmentCount - existingCount;
            if (remaining <= 0)
            {
                return "Maximum of 20 attachments already reached. New files were not saved.";
            }

            var userId = AuthenticatedUser.GetUserFromIdentity().UserId;
            int saved = 0;
            foreach (var file in files)
            {
                if (saved >= remaining)
                {
                    warnings.Add("Some files were skipped because the 20-file limit was reached.");
                    break;
                }

                var extension = Path.GetExtension(file.FileName);
                if (string.IsNullOrEmpty(extension) || !AllowedAttachmentExtensions.Contains(extension.ToLowerInvariant()))
                {
                    warnings.Add(file.FileName + " was skipped (only images and PDF are allowed).");
                    continue;
                }
                if (file.ContentLength > MaxAttachmentBytes)
                {
                    warnings.Add(file.FileName + " was skipped (larger than 5 MB).");
                    continue;
                }

                _attachmentModel.SaveAttachementFile(file, FormCode.Dental_Patient_Operation, userId, null, operationId);
                saved++;
            }

            return warnings.Any() ? string.Join(" ", warnings) : null;
        }

        public string DeleteAttachment(int attachmentId)
        {
            var file = _attachmentModel.GetAttachementFileById(attachmentId);
            if (file == null || file.IsDeleted || !string.Equals(file.FormCode, FormCode.Dental_Patient_Operation, StringComparison.OrdinalIgnoreCase))
            {
                return "Attachment not found.";
            }

            _attachmentModel.DeleteAttachementFile(file.Id);
            return null;
        }

        public static bool IsImageAttachment(AttachementFile file)
        {
            if (file == null || string.IsNullOrEmpty(file.FileExtension))
            {
                return false;
            }
            var ext = file.FileExtension.ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif" || ext == ".webp";
        }

        public string ValidateItems()
        {
            if (ItemList == null)
            {
                return null;
            }

            foreach (var item in ItemList)
            {
                if (IsEmptyItem(item))
                {
                    continue;
                }
                if (item.Amount < 0 || item.Paid < 0)
                {
                    return "Amount and Paid cannot be negative.";
                }
                if (item.Paid > item.Amount)
                {
                    return "Paid cannot be greater than Amount.";
                }
            }
            return null;
        }

        private void PrepareChildCollections()
        {
            var syndromes = new List<DentalPatientOperationSyndrome>();
            if (SyndromeResponseList != null)
            {
                foreach (var response in SyndromeResponseList)
                {
                    syndromes.Add(new DentalPatientOperationSyndrome
                    {
                        PatientSyndromeConfigurationId = response.PatientSyndromeConfigurationId,
                        SyndromeNameSnapshot = response.SyndromeName,
                        IsQuestionTypeSnapshot = response.IsQuestionType,
                        Response = response.Response,
                        DisplayOrder = response.DisplayOrder
                    });
                }
            }
            base.SyndromeCollection = syndromes;

            var items = new List<DentalPatientOperationItem>();
            if (ItemList != null)
            {
                foreach (var item in ItemList)
                {
                    if (IsEmptyItem(item))
                    {
                        continue;
                    }
                    item.Due = item.Amount - item.Paid;
                    items.Add(item);
                }
            }
            base.ItemCollection = items;
        }

        private static bool IsEmptyItem(DentalPatientOperationItem item)
        {
            return string.IsNullOrWhiteSpace(item.TreatmentRecord)
                   && item.Amount == 0
                   && item.Paid == 0
                   && string.IsNullOrWhiteSpace(item.PatientSignature)
                   && string.IsNullOrWhiteSpace(item.DoctorSignature);
        }

        private List<DentalSyndromeResponseModel> BuildSyndromeResponses(ICollection<DentalPatientOperationSyndrome> savedResponses)
        {
            var result = new List<DentalSyndromeResponseModel>();
            if (savedResponses != null && savedResponses.Any())
            {
                result.AddRange(savedResponses
                    .OrderBy(x => x.IsQuestionTypeSnapshot ? 0 : 1)
                    .ThenBy(x => x.DisplayOrder)
                    .ThenBy(x => x.Id)
                    .Select(x => new DentalSyndromeResponseModel
                    {
                        PatientSyndromeConfigurationId = x.PatientSyndromeConfigurationId,
                        SyndromeName = x.SyndromeNameSnapshot,
                        IsQuestionType = x.IsQuestionTypeSnapshot,
                        Response = x.Response,
                        DisplayOrder = x.DisplayOrder
                    }));
            }

            var activeConfigs = _syndromeService.GetActiveConfigurations().ToList();
            foreach (var config in activeConfigs)
            {
                if (result.Any(x => x.PatientSyndromeConfigurationId == config.Id))
                {
                    continue;
                }
                result.Add(new DentalSyndromeResponseModel
                {
                    PatientSyndromeConfigurationId = config.Id,
                    SyndromeName = config.Name,
                    IsQuestionType = config.IsQuestionType,
                    Response = null,
                    DisplayOrder = config.DisplayOrder
                });
            }

            return result
                .OrderBy(x => x.IsQuestionType ? 0 : 1)
                .ThenBy(x => x.DisplayOrder)
                .ThenBy(x => x.SyndromeName)
                .ToList();
        }

        public void Dispose()
        {
            _operationService.Dispose();
            _patientService.Dispose();
            _syndromeService.Dispose();
            _attachmentModel.Dispose();
        }
    }
}
