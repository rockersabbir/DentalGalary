using System;

namespace DG.Repo
{
    public class AdviceConfigurationUnitOfWork : IDisposable
    {
        private readonly SCHMDbContext _context;
        private readonly AdviceConfigurationRepository _repository;

        public AdviceConfigurationUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _repository = new AdviceConfigurationRepository(context);
        }

        public AdviceConfigurationRepository AdviceConfigurationRepository { get { return _repository; } }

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
