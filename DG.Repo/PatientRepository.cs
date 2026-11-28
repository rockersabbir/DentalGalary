using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class PatientRepository : Repository<Patient>
    {
        public SCHMDbContext _context;

        public PatientRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public int GetCountByYear(int year)
        {
            return _context.Patients.Count(s => s.CreatedAt.HasValue && s.CreatedAt.Value.Year == year);
        }

        public bool IsPatientCodeExist(string patientCode)
        {
            return _context.Patients.Any(x => !x.IsDeleted && x.PatientCode == patientCode);
        }
    }
}
