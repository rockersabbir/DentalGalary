using System;

namespace DG.Repo
{
    public class PasswordPolicyConfigUnitOfWork : IDisposable
    {
        private PasswordPolicyConfigRepository passwordPolicyConfigRepository { get; set; }
        private SCHMDbContext _context { get; set; }
        public PasswordPolicyConfigUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            passwordPolicyConfigRepository = new PasswordPolicyConfigRepository(_context);
        }


        public PasswordPolicyConfigRepository PasswordPolicyConfigRepository
        {
            get
            {
                return passwordPolicyConfigRepository;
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
