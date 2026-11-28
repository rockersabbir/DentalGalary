using System;

namespace DG.Repo
{
    public class BranchUnitOfWork : IDisposable
    {
        private readonly SCHMDbContext _context;
        private readonly BranchRepository _branchRepository;

        public BranchUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _branchRepository = new BranchRepository(_context);
        }

        public BranchRepository BranchRepository
        {
            get { return _branchRepository; }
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
