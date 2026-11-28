using System;

namespace DG.Repo
{
    public class GeneralConfigUnitOfWork : IDisposable
    {

        private SCHMDbContext _context { get; set; }
        private GeneralConfigRepository _generalConfigRepository { get; set; }

        public GeneralConfigUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _generalConfigRepository = new GeneralConfigRepository(_context);
        }
        public GeneralConfigRepository GeneralConfigRepository
        {
            get
            {
                return _generalConfigRepository;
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
