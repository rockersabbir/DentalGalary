using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web.Mvc;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class PrescriptionAdviceOption
    {
        public int AdviceConfigurationId { get; set; }
        public string Name { get; set; }
        public bool Selected { get; set; }
    }

    [NotMapped]
    public class PrescriptionModel : Prescription
    {
        private readonly PrescriptionService _service;
        private readonly PatientService _patientService;
        private readonly MedicineConfigurationService _medicineService;
        private readonly AdviceConfigurationService _adviceService;
        private readonly CompanyService _companyService;

        public List<PrescriptionMedicine> MedicineList { get; set; }
        public List<PrescriptionAdviceOption> AdviceOptions { get; set; }
        public IEnumerable<SelectListItem> PatientSelectLists { get; set; }
        public IEnumerable<SelectListItem> MedicineSelectLists { get; set; }
        public IEnumerable<SelectListItem> InstructionSelectLists { get; set; }
        public Company Clinic { get; set; }

        public PrescriptionModel()
        {
            _service = new PrescriptionService();
            _patientService = new PatientService();
            _medicineService = new MedicineConfigurationService();
            _adviceService = new AdviceConfigurationService();
            _companyService = new CompanyService();

            PrescriptionDate = DateTime.Now;
            SerialNumber = "Auto";
            Clinic = _companyService.GetCompanies();
            PatientSelectLists = _patientService.GetActivePatients(BranchContext.GetFilterBranchId()).Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = string.Format("{0} ({1}) {2}", c.Name, c.PatientCode, string.IsNullOrEmpty(c.ContactNumber) ? "" : "- " + c.ContactNumber)
            });
            MedicineSelectLists = _medicineService.GetActive().Select(m => new SelectListItem
            {
                Value = m.Id.ToString(),
                Text = string.IsNullOrEmpty(m.Strength) ? m.Name : m.Name + " " + m.Strength
            });
            InstructionSelectLists = new[]
            {
                new SelectListItem { Text = "After meal", Value = "After meal" },
                new SelectListItem { Text = "Before meal", Value = "Before meal" },
                new SelectListItem { Text = "With meal", Value = "With meal" },
                new SelectListItem { Text = "As directed", Value = "As directed" }
            };
            MedicineList = new List<PrescriptionMedicine>
            {
                new PrescriptionMedicine { Morning = 1, Noon = 0, Night = 1, DurationDays = 5, Instruction = "After meal" }
            };
            AdviceOptions = _adviceService.GetActive().Select(a => new PrescriptionAdviceOption
            {
                AdviceConfigurationId = a.Id,
                Name = a.Name
            }).ToList();
        }

        public PrescriptionModel(int id) : this()
        {
            var entry = _service.GetById(id);
            if (entry == null)
            {
                return;
            }
            Id = entry.Id;
            SerialNumber = entry.SerialNumber;
            PatientId = entry.PatientId;
            Patient = entry.Patient;
            DentalPatientOperationId = entry.DentalPatientOperationId;
            BranchId = entry.BranchId;
            Branch = entry.Branch;
            PrescriptionDate = entry.PrescriptionDate;
            Notes = entry.Notes;
            MedicineCollection = entry.MedicineCollection;
            AdviceCollection = entry.AdviceCollection;
            MedicineList = entry.MedicineCollection != null && entry.MedicineCollection.Any()
                ? entry.MedicineCollection.Where(x => !x.IsDeleted).OrderBy(x => x.DisplayOrder).ToList()
                : MedicineList;
            if (entry.AdviceCollection != null)
            {
                var selected = entry.AdviceCollection.Where(x => !x.IsDeleted).Select(x => x.AdviceConfigurationId).ToList();
                foreach (var option in AdviceOptions)
                {
                    option.Selected = selected.Contains(option.AdviceConfigurationId);
                }
            }
        }

        public IEnumerable<Prescription> GetList(int? patientId = null)
        {
            return _service.GetList(BranchContext.GetFilterBranchId(), patientId);
        }

        public int Add()
        {
            CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            BranchId = BranchContext.GetStampBranchId(BranchId);
            BindCollections();
            return _service.Add(this);
        }

        public void Edit()
        {
            UpdatedAt = DateTime.Now;
            UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            if (BranchContext.IsSuperAdmin())
            {
                BranchId = BranchContext.GetStampBranchId(BranchId);
            }
            else
            {
                BranchId = null;
            }
            BindCollections();
            _service.Edit(this);
        }

        public void Delete(int id)
        {
            _service.Delete(id, AuthenticatedUser.GetUserFromIdentity().UserId.ToString());
        }

        public string ValidateMedicines()
        {
            var lines = (MedicineList ?? new List<PrescriptionMedicine>())
                .Where(x => x.MedicineConfigurationId > 0)
                .ToList();
            if (!lines.Any())
            {
                return "Select at least one medicine.";
            }
            return null;
        }

        private void BindCollections()
        {
            var medicines = (MedicineList ?? new List<PrescriptionMedicine>())
                .Where(x => x.MedicineConfigurationId > 0)
                .ToList();
            var order = 1;
            foreach (var line in medicines)
            {
                var config = _medicineService.GetById(line.MedicineConfigurationId);
                line.MedicineNameSnapshot = config != null ? config.Name : line.MedicineNameSnapshot;
                line.StrengthSnapshot = config != null ? config.Strength : line.StrengthSnapshot;
                line.DisplayOrder = order++;
            }
            MedicineCollection = medicines;

            var selected = (AdviceOptions ?? new List<PrescriptionAdviceOption>())
                .Where(x => x.Selected && x.AdviceConfigurationId > 0)
                .ToList();
            var adviceOrder = 1;
            var advices = new List<PrescriptionAdvice>();
            foreach (var option in selected)
            {
                var config = _adviceService.GetById(option.AdviceConfigurationId);
                advices.Add(new PrescriptionAdvice
                {
                    AdviceConfigurationId = option.AdviceConfigurationId,
                    AdviceTextSnapshot = config != null ? config.Name : option.Name,
                    DisplayOrder = adviceOrder++
                });
            }
            AdviceCollection = advices;
        }
    }
}
