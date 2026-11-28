using System;

namespace DG.Repo
{
    public class PatientSyndromeConfigurationUnitOfWork : IDisposable
    {
        private SCHMDbContext _context;
        private PatientSyndromeConfigurationRepository _patientSyndromeConfigurationRepository;

        public PatientSyndromeConfigurationUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _patientSyndromeConfigurationRepository = new PatientSyndromeConfigurationRepository(context);
        }

        public PatientSyndromeConfigurationRepository PatientSyndromeConfigurationRepository
        {
            get { return _patientSyndromeConfigurationRepository; }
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
