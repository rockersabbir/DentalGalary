using System;

namespace DG.Repo
{
    public class DentalPatientOperationUnitOfWork : IDisposable
    {
        public SCHMDbContext _context;
        private DentalPatientOperationRepository _dentalPatientOperationRepository;
        private DentalPatientOperationItemRepository _dentalPatientOperationItemRepository;
        private DentalPatientOperationSyndromeRepository _dentalPatientOperationSyndromeRepository;

        public DentalPatientOperationUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _dentalPatientOperationRepository = new DentalPatientOperationRepository(_context);
            _dentalPatientOperationItemRepository = new DentalPatientOperationItemRepository(_context);
            _dentalPatientOperationSyndromeRepository = new DentalPatientOperationSyndromeRepository(_context);
        }

        public DentalPatientOperationRepository DentalPatientOperationRepository
        {
            get { return _dentalPatientOperationRepository; }
        }

        public DentalPatientOperationItemRepository DentalPatientOperationItemRepository
        {
            get { return _dentalPatientOperationItemRepository; }
        }

        public DentalPatientOperationSyndromeRepository DentalPatientOperationSyndromeRepository
        {
            get { return _dentalPatientOperationSyndromeRepository; }
        }

        public void Save(string loggedInUserId)
        {
            _context.SaveChanges(loggedInUserId);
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
