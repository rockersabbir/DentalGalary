using System;

namespace DG.Repo
{
    public class CompanyUnitOfWork : IDisposable
    {

        private SCHMDbContext _context { get; set; }
        private CompanyRepository _companyRepository { get; set; }

        public CompanyUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _companyRepository = new CompanyRepository(_context);
        }
        public CompanyRepository CompanyRepository
        {
            get
            {
                return _companyRepository;
            }
        }
        public void Save(string loggedInUserId)
        {
            _context.SaveChanges(loggedInUserId);
        }
        public void Save()
        {
            _context.SaveChanges("");
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
