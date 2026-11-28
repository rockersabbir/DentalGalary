using System.Collections.Generic;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class DentalPatientOperationItemRepository : BaseRepository<DentalPatientOperationItem>
    {
        public SCHMDbContext _context;

        public DentalPatientOperationItemRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public List<DentalPatientOperationItem> GetAllByOperationId(int operationId)
        {
            return _context.DentalPatientOperationItems.Where(x => x.DentalPatientOperationId == operationId).ToList();
        }
    }
}
