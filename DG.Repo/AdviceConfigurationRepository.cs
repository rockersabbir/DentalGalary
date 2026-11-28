using System.Collections.Generic;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class AdviceConfigurationRepository : Repository<AdviceConfiguration>
    {
        private readonly SCHMDbContext _context;

        public AdviceConfigurationRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<AdviceConfiguration> GetActive()
        {
            return _context.AdviceConfigurations
                .Where(x => !x.IsDeleted && x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToList();
        }

        public IEnumerable<AdviceConfiguration> GetAllOrdered()
        {
            return _context.AdviceConfigurations
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToList();
        }
    }
}
