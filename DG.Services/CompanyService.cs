using System.Collections.Generic;
using System.Linq;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class CompanyService
    {
        private SCHMDbContext _context;
        private CompanyUnitOfWork _companyUnitOfWork;

        public CompanyService()
        {
            _context = new SCHMDbContext();
            _companyUnitOfWork = new CompanyUnitOfWork(_context);
        }

        public IEnumerable<Company> GetAllCompanies()
        {
            var Company = _companyUnitOfWork.CompanyRepository.GetAll();
            return Company.OrderBy(x => x.Name);
        }
        public Company GetCompanies()
        {
            return _companyUnitOfWork.CompanyRepository.GetAll().FirstOrDefault();
        }
        public Company GetCompanyById(int id)
        {
            return _companyUnitOfWork.CompanyRepository.GetById(id);
        }

        public void AddCompany(Company company)
        {
            var newCompany = new Company
            {
                Name = company.Name,
                Address = company.Address,
                Phone = company.Phone,
                Email = company.Email,

                CreatedBy = company.CreatedBy
            };

            _companyUnitOfWork.CompanyRepository.Add(newCompany);
            _companyUnitOfWork.Save();
        }
        public void EditCompany(Company company)
        {
            var companyEntry = GetCompanyById(company.Id);
            companyEntry.Name = company.Name;
            companyEntry.Address = company.Address;
            companyEntry.Phone = company.Phone;
            companyEntry.Email = company.Email;

            companyEntry.UpdatedAt = company.UpdatedAt;
            companyEntry.UpdatedBy = company.UpdatedBy;
            _companyUnitOfWork.CompanyRepository.Update(companyEntry);
            _companyUnitOfWork.Save();
        }

        public void DeleteCompany(int id, string currUserId)
        {
            _companyUnitOfWork.CompanyRepository.Delete(id);
            _companyUnitOfWork.Save(currUserId);
        }
        public bool IsCompanyNameExist(string Name, string InitialName)
        {
            return _companyUnitOfWork.CompanyRepository.IsCompanyNameExist(Name, InitialName);
        }

        public void Dispose()
        {
            _companyUnitOfWork.Dispose();
        }
    }
}
