using System;

namespace DG.Repo
{
    public class PrescriptionUnitOfWork : IDisposable
    {
        private readonly SCHMDbContext _context;
        private readonly PrescriptionRepository _repository;

        public PrescriptionUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _repository = new PrescriptionRepository(context);
        }

        public SCHMDbContext Context { get { return _context; } }
        public PrescriptionRepository PrescriptionRepository { get { return _repository; } }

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
