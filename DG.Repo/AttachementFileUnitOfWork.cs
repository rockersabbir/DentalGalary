using System;

namespace DG.Repo
{
    public class AttachementFileUnitOfWork : IDisposable
    {
        private SCHMDbContext _context { get; set; }
        private AttachementFileRepository _attachementFileRepository { get; set; }

        public AttachementFileUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _attachementFileRepository = new AttachementFileRepository(_context);
        }

        public AttachementFileRepository AttachementFileRepository
        {
            get { return _attachementFileRepository; }
        }
        public void Save()
        {
            _context.SaveChanges();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
