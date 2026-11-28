using System.Collections.Generic;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class MedicineConfigurationRepository : Repository<MedicineConfiguration>
    {
        private readonly SCHMDbContext _context;

        public MedicineConfigurationRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<MedicineConfiguration> GetActive()
        {
            return _context.MedicineConfigurations
                .Where(x => !x.IsDeleted && x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToList();
        }

        public IEnumerable<MedicineConfiguration> GetAllOrdered()
        {
            return _context.MedicineConfigurations
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToList();
        }
    }
}
