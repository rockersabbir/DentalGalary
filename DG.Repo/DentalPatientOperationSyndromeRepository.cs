using System.Collections.Generic;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class DentalPatientOperationSyndromeRepository : BaseRepository<DentalPatientOperationSyndrome>
    {
        public SCHMDbContext _context;

        public DentalPatientOperationSyndromeRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public List<DentalPatientOperationSyndrome> GetAllByOperationId(int operationId)
        {
            return _context.DentalPatientOperationSyndromes.Where(x => x.DentalPatientOperationId == operationId).ToList();
        }
    }
}
