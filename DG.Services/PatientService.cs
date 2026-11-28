using System;
using System.Collections.Generic;
using System.Linq;
using DG.Common;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class PatientService
    {
        private SCHMDbContext _context;
        private PatientUnitOfWork _patientUnitOfWork;

        public PatientService()
        {
            _context = new SCHMDbContext();
            _patientUnitOfWork = new PatientUnitOfWork(_context);
        }

        public IEnumerable<Patient> GetAllPatients(int? branchId = null)
        {
            var patients = _patientUnitOfWork.PatientRepository.GetAll();
            if (branchId.HasValue)
            {
                patients = patients.Where(x => x.BranchId == branchId);
            }
            return patients.OrderBy(x => x.Name);
        }

        public IEnumerable<Patient> GetActivePatients(int? branchId = null)
        {
            var patients = _patientUnitOfWork.PatientRepository.GetAll()
                .Where(x => x.IsActive && (x.Status == 1 || x.Status == null));
            if (branchId.HasValue)
            {
                patients = patients.Where(x => x.BranchId == branchId);
            }
            return patients.OrderBy(x => x.Name);
        }

        public Patient GetPatientById(int id)
        {
            return _patientUnitOfWork.PatientRepository.GetById(id);
        }

        public string GetPatientCode()
        {
            return FormCode.Patient + DateTime.Now.ToString("yy") +
                   (_patientUnitOfWork.PatientRepository.GetCountByYear(DateTime.Now.Year) + 1).ToString("00000");
        }

        public void AddPatient(Patient patient)
        {
            var newPatient = new Patient
            {
                PatientCode = GetPatientCode(),
                Name = patient.Name,
                Age = ResolveAge(patient),
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                ContactNumber = patient.ContactNumber,
                Address = patient.Address,
                Occupation = patient.Occupation,
                Employer = patient.Employer,
                ParentName = patient.ParentName,
                Notes = patient.Notes,
                IsActive = patient.IsActive,
                BranchId = patient.BranchId,
                Status = 1,
                CreatedBy = patient.CreatedBy
            };
            _patientUnitOfWork.PatientRepository.Add(newPatient);
            _patientUnitOfWork.Save();
        }

        public void EditPatient(Patient patient)
        {
            var entry = GetPatientById(patient.Id);
            if (entry != null)
            {
                entry.Name = patient.Name;
                entry.Age = ResolveAge(patient);
                entry.DateOfBirth = patient.DateOfBirth;
                entry.Gender = patient.Gender;
                entry.ContactNumber = patient.ContactNumber;
                entry.Address = patient.Address;
                entry.Occupation = patient.Occupation;
                entry.Employer = patient.Employer;
                entry.ParentName = patient.ParentName;
                entry.Notes = patient.Notes;
                entry.IsActive = patient.IsActive;
                entry.Status = patient.IsActive ? (byte)1 : (byte)0;
                entry.UpdatedAt = patient.UpdatedAt;
                entry.UpdatedBy = patient.UpdatedBy;
                _patientUnitOfWork.PatientRepository.Update(entry);
                _patientUnitOfWork.Save();
            }
        }

        public void DeletePatient(int id, string currUserId)
        {
            _patientUnitOfWork.PatientRepository.Delete(id);
            _patientUnitOfWork.Save(currUserId);
        }

        private int? ResolveAge(Patient patient)
        {
            if (patient.DateOfBirth.HasValue)
            {
                var today = DateTime.Today;
                var age = today.Year - patient.DateOfBirth.Value.Year;
                if (patient.DateOfBirth.Value.Date > today.AddYears(-age))
                {
                    age--;
                }
                return age < 0 ? 0 : age;
            }
            return patient.Age;
        }

        public void Dispose()
        {
            _patientUnitOfWork.Dispose();
        }
    }
}
