using System;
using System.Collections.Generic;
using System.Linq;
using DG.Common;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class DentalPatientOperationService
    {
        private SCHMDbContext _context;
        private DentalPatientOperationUnitOfWork _unitOfWork;

        public DentalPatientOperationService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new DentalPatientOperationUnitOfWork(_context);
        }

        public string GetSerialNumber()
        {
            return FormCode.Dental_Patient_Operation + DateTime.Now.ToString("yy") +
                   (_unitOfWork.DentalPatientOperationRepository.GetCountByYear(DateTime.Now.Year) + 1).ToString("00000");
        }

        public int AddDentalPatientOperation(DentalPatientOperation operation)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newOperation = new DentalPatientOperation
                    {
                        SerialNumber = GetSerialNumber(),
                        PatientId = operation.PatientId,
                        OperationDate = operation.OperationDate,
                        ChiefComplaint = operation.ChiefComplaint,
                        Investigation = operation.Investigation,
                        Diagnosis = operation.Diagnosis,
                        Treatment = operation.Treatment,
                        SyndromeCollection = operation.SyndromeCollection,
                        ItemCollection = operation.ItemCollection,
                        BranchId = operation.BranchId,
                        Status = operation.Status,
                        CreatedAt = operation.CreatedAt,
                        CreatedBy = operation.CreatedBy
                    };
                    _unitOfWork.DentalPatientOperationRepository.Add(newOperation);
                    _unitOfWork.Save();
                    transaction.Commit();
                    return newOperation.Id;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void EditDentalPatientOperation(DentalPatientOperation operation)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var entry = _unitOfWork.DentalPatientOperationRepository.GetOperationById(operation.Id);
                    if (entry == null)
                    {
                        return;
                    }

                    entry.PatientId = operation.PatientId;
                    entry.OperationDate = operation.OperationDate;
                    entry.ChiefComplaint = operation.ChiefComplaint;
                    entry.Investigation = operation.Investigation;
                    entry.Diagnosis = operation.Diagnosis;
                    entry.Treatment = operation.Treatment;
                    if (operation.BranchId.HasValue)
                    {
                        entry.BranchId = operation.BranchId;
                    }
                    entry.UpdatedAt = operation.UpdatedAt;
                    entry.UpdatedBy = operation.UpdatedBy;

                    var existingSyndromes = _unitOfWork.DentalPatientOperationSyndromeRepository.GetAllByOperationId(entry.Id);
                    foreach (var item in existingSyndromes)
                    {
                        _unitOfWork.DentalPatientOperationSyndromeRepository.DeletePermanent(item.Id);
                    }

                    if (operation.SyndromeCollection != null)
                    {
                        foreach (var item in operation.SyndromeCollection)
                        {
                            item.Id = 0;
                            item.DentalPatientOperationId = entry.Id;
                            _unitOfWork.DentalPatientOperationSyndromeRepository.Add(item);
                        }
                    }

                    var existingItems = _unitOfWork.DentalPatientOperationItemRepository.GetAllByOperationId(entry.Id);
                    foreach (var item in existingItems)
                    {
                        _unitOfWork.DentalPatientOperationItemRepository.DeletePermanent(item.Id);
                    }

                    if (operation.ItemCollection != null)
                    {
                        foreach (var item in operation.ItemCollection)
                        {
                            item.Id = 0;
                            item.DentalPatientOperationId = entry.Id;
                            _unitOfWork.DentalPatientOperationItemRepository.Add(item);
                        }
                    }

                    _unitOfWork.DentalPatientOperationRepository.Update(entry);
                    _unitOfWork.Save();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public IEnumerable<DentalPatientOperation> GetDentalPatientOperationPagedList(int index, int length, string sDateFrom, string sDateTo, string sSerialNumber, string sPatientName, int? sPatientId, int? sBranchId,
            string sortColumnName, string sortDirection, out int recordsTotal, out int recordsFiltered)
        {
            var fromDate = string.IsNullOrEmpty(sDateFrom) ? DateTime.Now.Date : Convert.ToDateTime(sDateFrom);
            var toDate = (string.IsNullOrEmpty(sDateTo) ? DateTime.Now : Convert.ToDateTime(sDateTo)).AddDays(1);
            return _unitOfWork.DentalPatientOperationRepository.GetDynamic(out recordsTotal, out recordsFiltered,
                x => (sSerialNumber == null || x.SerialNumber.Contains(sSerialNumber)) &&
                     (sPatientId == null || sPatientId == 0 || x.PatientId == sPatientId) &&
                     (sPatientName == null || (x.Patient != null && x.Patient.Name.Contains(sPatientName))) &&
                     (sDateFrom == null || x.OperationDate >= fromDate) &&
                     (sDateTo == null || x.OperationDate < toDate) &&
                     (sBranchId == null || x.BranchId == sBranchId),
                sortColumnName + " " + sortDirection, "Patient,ItemCollection,Branch",
                index, length);
        }

        public DentalPatientOperation GetDentalPatientOperationById(int id)
        {
            return _unitOfWork.DentalPatientOperationRepository.GetOperationById(id);
        }

        public List<DentalPatientOperationItem> GetAllItemsByOperationId(int operationId)
        {
            return _unitOfWork.DentalPatientOperationItemRepository.GetAllByOperationId(operationId);
        }

        public void DeleteDentalPatientOperation(int id, string authorizeId)
        {
            _unitOfWork.DentalPatientOperationRepository.Delete(id);
            _unitOfWork.Save(authorizeId);
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
