using System;

namespace DG.Repo
{
    public class MedicineConfigurationUnitOfWork : IDisposable
    {
        private readonly SCHMDbContext _context;
        private readonly MedicineConfigurationRepository _repository;

        public MedicineConfigurationUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _repository = new MedicineConfigurationRepository(context);
        }

        public MedicineConfigurationRepository MedicineConfigurationRepository { get { return _repository; } }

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
