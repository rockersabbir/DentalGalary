using System;

namespace DG.Repo
{
    public class PatientUnitOfWork : IDisposable
    {
        private SCHMDbContext _context;
        private PatientRepository _patientRepository;

        public PatientUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _patientRepository = new PatientRepository(context);
        }

        public PatientRepository PatientRepository
        {
            get { return _patientRepository; }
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
