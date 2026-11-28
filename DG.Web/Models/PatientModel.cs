using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class PatientModel : Patient
    {
        private PatientService _patientService;

        public PatientModel()
        {
            _patientService = new PatientService();
            IsActive = true;
        }

        public PatientModel(int? id) : this()
        {
            if (id != null)
            {
                var entry = _patientService.GetPatientById(id.Value);
                if (entry != null)
                {
                    Id = entry.Id;
                    PatientCode = entry.PatientCode;
                    Name = entry.Name;
                    Age = entry.Age;
                    DateOfBirth = entry.DateOfBirth;
                    Gender = entry.Gender;
                    ContactNumber = entry.ContactNumber;
                    Address = entry.Address;
                    Occupation = entry.Occupation;
                    Employer = entry.Employer;
                    ParentName = entry.ParentName;
                    Notes = entry.Notes;
                    BranchId = entry.BranchId;
                    Branch = entry.Branch;
                    IsActive = entry.IsActive;
                    Status = entry.Status;
                    CreatedAt = entry.CreatedAt;
                    CreatedBy = entry.CreatedBy;
                    UpdatedAt = entry.UpdatedAt;
                    UpdatedBy = entry.UpdatedBy;
                }
            }
        }

        public IEnumerable<Patient> GetAllPatients()
        {
            return _patientService.GetAllPatients(BranchContext.GetFilterBranchId());
        }

        public IEnumerable<Patient> GetActivePatients()
        {
            return _patientService.GetActivePatients(BranchContext.GetFilterBranchId());
        }

        public IEnumerable<Patient> SearchPatients(string name, string contactNumber)
        {
            var patients = _patientService.GetAllPatients(BranchContext.GetFilterBranchId());
            if (!string.IsNullOrWhiteSpace(name))
            {
                patients = patients.Where(x => x.Name != null && x.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (!string.IsNullOrWhiteSpace(contactNumber))
            {
                patients = patients.Where(x => x.ContactNumber != null && x.ContactNumber.IndexOf(contactNumber, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            return patients;
        }

        public void AddPatient()
        {
            base.Status = 1;
            base.CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            base.BranchId = BranchContext.GetStampBranchId(BranchId);
            _patientService.AddPatient(this);
        }

        public void EditPatient()
        {
            base.UpdatedAt = DateTime.Now;
            base.UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _patientService.EditPatient(this);
        }

        public void DeletePatient(int id)
        {
            _patientService.DeletePatient(id, AuthenticatedUser.GetUserFromIdentity().UserId.ToString());
        }

        public void Dispose()
        {
            _patientService.Dispose();
        }
    }
}
