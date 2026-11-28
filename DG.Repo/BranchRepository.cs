using System.Collections.Generic;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class BranchRepository : Repository<Branch>
    {
        private readonly SCHMDbContext _context;

        public BranchRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<Branch> GetActiveBranches()
        {
            return _context.Branches.Where(x => !x.IsDeleted && x.IsActive).OrderBy(x => x.Name);
        }
    }
}
