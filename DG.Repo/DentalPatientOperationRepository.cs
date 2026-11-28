using System.Data.Entity;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class DentalPatientOperationRepository : Repository<DentalPatientOperation>
    {
        public SCHMDbContext _context;

        public DentalPatientOperationRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public int GetCountByYear(int year)
        {
            return _context.DentalPatientOperations.Count(s => s.CreatedAt.HasValue && s.CreatedAt.Value.Year == year);
        }

        public DentalPatientOperation GetOperationById(int id)
        {
            return _context.DentalPatientOperations
                .Include(x => x.Patient)
                .Include(x => x.Branch)
                .Include(x => x.SyndromeCollection)
                .Include(x => x.ItemCollection)
                .Include(x => x.CreatedByUser)
                .Include(x => x.UpdatedByUser)
                .FirstOrDefault(x => x.Id == id && !x.IsDeleted);
        }
    }
}
