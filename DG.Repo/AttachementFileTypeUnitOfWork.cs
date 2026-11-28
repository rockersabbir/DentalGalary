using System;

namespace DG.Repo
{
    public class AttachementFileTypeUnitOfWork : IDisposable
    {
        private SCHMDbContext _context { get; set; }
        private AttachementFileTypeRepository _attachementFileTypeRepository { get; set; }

        public AttachementFileTypeUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _attachementFileTypeRepository = new AttachementFileTypeRepository(_context);
        }

        public AttachementFileTypeRepository AttachementFileTypeRepository
        {
            get
            {
                return _attachementFileTypeRepository;
            }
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
