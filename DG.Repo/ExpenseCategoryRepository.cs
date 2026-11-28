using System.Collections.Generic;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class ExpenseCategoryRepository : Repository<ExpenseCategory>
    {
        private readonly SCHMDbContext _context;

        public ExpenseCategoryRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<ExpenseCategory> GetActiveCategories()
        {
            return _context.ExpenseCategories
                .Where(x => !x.IsDeleted && x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToList();
        }
    }
}
