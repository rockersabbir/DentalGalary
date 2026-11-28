using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class CompanyModel : Company
    {
        private CompanyService _companyService;
        public CompanyModel()
        {
            _companyService = new CompanyService();
        }

        public CompanyModel(int? id) : this()
        {
            if (id != null)
            {
                var companyEntry = _companyService.GetCompanyById(id.Value);
                Id = companyEntry.Id;
                Name = companyEntry.Name;
                Address = companyEntry.Address;
                Phone = companyEntry.Phone;
                Email = companyEntry.Email;

                CreatedAt = companyEntry.CreatedAt;
                CreatedBy = companyEntry.CreatedBy;
                CreatedByUser = companyEntry.CreatedByUser;
                UpdatedAt = companyEntry.UpdatedAt;
                UpdatedBy = companyEntry.UpdatedBy;
                UpdatedByUser = companyEntry.UpdatedByUser;
                Status = companyEntry.Status;
            }
        }
        public IEnumerable<Company> GetAllCompanies()
        {
            return _companyService.GetAllCompanies();
        }
        public Company GetCompanies()
        {
            return _companyService.GetCompanies();
        }
        public void AddCompany()
        {
            base.Status = 1;
            base.CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _companyService.AddCompany(this);
        }
        public void EditCompany()
        {
            base.UpdatedAt = DateTime.Now;
            base.UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _companyService.EditCompany(this);
        }
        public void DeleteCategory(int id)
        {
            _companyService.DeleteCompany(id, AuthenticatedUser.GetUserFromIdentity().UserId.ToString());
        }

        public bool IsCompanyNameExist(string Name, string InitialName)
        {
            return _companyService.IsCompanyNameExist(Name, InitialName);
        }

        public void Dispose()
        {
            _companyService.Dispose();
        }
    }
}