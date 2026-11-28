using System;
using System.Collections.Generic;
using System.Linq;
using DG.Common;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class PrescriptionService
    {
        private readonly SCHMDbContext _context;
        private readonly PrescriptionUnitOfWork _unitOfWork;

        public PrescriptionService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new PrescriptionUnitOfWork(_context);
        }

        public string GetSerialNumber()
        {
            return FormCode.Prescription + DateTime.Now.ToString("yy") +
                   (_unitOfWork.PrescriptionRepository.GetCountByYear(DateTime.Now.Year) + 1).ToString("00000");
        }

        public IEnumerable<Prescription> GetList(int? branchId, int? patientId)
        {
            return _unitOfWork.PrescriptionRepository.GetList(branchId, patientId);
        }

        public Prescription GetById(int id)
        {
            return _unitOfWork.PrescriptionRepository.GetByIdWithDetails(id);
        }

        public int Add(Prescription prescription)
        {
            var entry = new Prescription
            {
                SerialNumber = GetSerialNumber(),
                PatientId = prescription.PatientId,
                DentalPatientOperationId = prescription.DentalPatientOperationId,
                BranchId = prescription.BranchId,
                PrescriptionDate = prescription.PrescriptionDate,
                Notes = prescription.Notes,
                Status = 1,
                CreatedBy = prescription.CreatedBy,
                MedicineCollection = prescription.MedicineCollection,
                AdviceCollection = prescription.AdviceCollection
            };
            _unitOfWork.PrescriptionRepository.Add(entry);
            _unitOfWork.Save();
            return entry.Id;
        }

        public void Edit(Prescription prescription)
        {
            var entry = _unitOfWork.PrescriptionRepository.GetByIdWithDetails(prescription.Id);
            if (entry == null)
            {
                return;
            }

            entry.PatientId = prescription.PatientId;
            entry.DentalPatientOperationId = prescription.DentalPatientOperationId;
            if (prescription.BranchId.HasValue)
            {
                entry.BranchId = prescription.BranchId;
            }
            entry.PrescriptionDate = prescription.PrescriptionDate;
            entry.Notes = prescription.Notes;
            entry.UpdatedAt = prescription.UpdatedAt;
            entry.UpdatedBy = prescription.UpdatedBy;

            var medicines = _unitOfWork.PrescriptionRepository.GetMedicines(entry.Id).ToList();
            foreach (var item in medicines)
            {
                _context.PrescriptionMedicines.Remove(item);
            }
            var advices = _unitOfWork.PrescriptionRepository.GetAdvices(entry.Id).ToList();
            foreach (var item in advices)
            {
                _context.PrescriptionAdvices.Remove(item);
            }

            if (prescription.MedicineCollection != null)
            {
                foreach (var item in prescription.MedicineCollection)
                {
                    item.Id = 0;
                    item.PrescriptionId = entry.Id;
                    _context.PrescriptionMedicines.Add(item);
                }
            }
            if (prescription.AdviceCollection != null)
            {
                foreach (var item in prescription.AdviceCollection)
                {
                    item.Id = 0;
                    item.PrescriptionId = entry.Id;
                    _context.PrescriptionAdvices.Add(item);
                }
            }

            _unitOfWork.PrescriptionRepository.Update(entry);
            _unitOfWork.Save();
        }

        public void Delete(int id, string currUserId)
        {
            _unitOfWork.PrescriptionRepository.Delete(id);
            _unitOfWork.Save(currUserId);
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
