using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class ExpenseRepository : Repository<Expense>
    {
        private readonly SCHMDbContext _context;

        public ExpenseRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Expense> GetExpenses(int? branchId, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Expenses
                .Include(x => x.ExpenseCategory)
                .Include(x => x.Branch)
                .Where(x => !x.IsDeleted);
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            if (fromDate.HasValue)
            {
                query = query.Where(x => x.ExpenseDate >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                query = query.Where(x => x.ExpenseDate < toDate.Value);
            }
            return query.OrderByDescending(x => x.ExpenseDate).ThenByDescending(x => x.Id).ToList();
        }

        public decimal GetTotal(int? branchId, DateTime fromDate, DateTime toDate)
        {
            var query = _context.Expenses.Where(x => !x.IsDeleted && x.ExpenseDate >= fromDate && x.ExpenseDate < toDate);
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            return query.Any() ? query.Sum(x => x.Amount) : 0;
        }
    }
}
