using System.Collections.Generic;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class PatientSyndromeConfigurationRepository : Repository<PatientSyndromeConfiguration>
    {
        public SCHMDbContext _context;

        public PatientSyndromeConfigurationRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<PatientSyndromeConfiguration> GetActiveConfigurations()
        {
            return _context.PatientSyndromeConfigurations
                .Where(x => !x.IsDeleted && x.IsActive && (x.Status == 1 || x.Status == null))
                .OrderBy(x => x.IsQuestionType ? 0 : 1)
                .ThenBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToList();
        }

        public IEnumerable<PatientSyndromeConfiguration> GetActiveByType(bool isQuestionType)
        {
            return _context.PatientSyndromeConfigurations
                .Where(x => !x.IsDeleted && x.IsActive && x.IsQuestionType == isQuestionType && (x.Status == 1 || x.Status == null))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name)
                .ToList();
        }
    }
}
