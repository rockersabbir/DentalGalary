using System;

namespace DG.Repo
{
    public class ExpenseCategoryUnitOfWork : IDisposable
    {
        private readonly SCHMDbContext _context;
        private readonly ExpenseCategoryRepository _repository;

        public ExpenseCategoryUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _repository = new ExpenseCategoryRepository(context);
        }

        public ExpenseCategoryRepository ExpenseCategoryRepository { get { return _repository; } }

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
