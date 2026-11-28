using System;

namespace DG.Repo
{
    public class ExpenseUnitOfWork : IDisposable
    {
        private readonly SCHMDbContext _context;
        private readonly ExpenseRepository _repository;

        public ExpenseUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _repository = new ExpenseRepository(context);
        }

        public ExpenseRepository ExpenseRepository { get { return _repository; } }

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
