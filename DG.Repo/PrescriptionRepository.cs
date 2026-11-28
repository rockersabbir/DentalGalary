using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class PrescriptionRepository : Repository<Prescription>
    {
        private readonly SCHMDbContext _context;

        public PrescriptionRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public Prescription GetByIdWithDetails(int id)
        {
            return _context.Prescriptions
                .Include(x => x.Patient)
                .Include(x => x.Branch)
                .Include(x => x.MedicineCollection)
                .Include(x => x.AdviceCollection)
                .FirstOrDefault(x => x.Id == id && !x.IsDeleted);
        }

        public IEnumerable<Prescription> GetList(int? branchId, int? patientId)
        {
            var query = _context.Prescriptions
                .Include(x => x.Patient)
                .Include(x => x.Branch)
                .Include(x => x.MedicineCollection)
                .Where(x => !x.IsDeleted);
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            if (patientId.HasValue)
            {
                query = query.Where(x => x.PatientId == patientId);
            }
            return query.OrderByDescending(x => x.PrescriptionDate).ThenByDescending(x => x.Id).ToList();
        }

        public int GetCountByYear(int year)
        {
            return _context.Prescriptions.Count(x => !x.IsDeleted && x.CreatedAt.HasValue && x.CreatedAt.Value.Year == year);
        }

        public IEnumerable<PrescriptionMedicine> GetMedicines(int prescriptionId)
        {
            return _context.PrescriptionMedicines
                .Where(x => x.PrescriptionId == prescriptionId && !x.IsDeleted)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToList();
        }

        public IEnumerable<PrescriptionAdvice> GetAdvices(int prescriptionId)
        {
            return _context.PrescriptionAdvices
                .Where(x => x.PrescriptionId == prescriptionId && !x.IsDeleted)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToList();
        }
    }
}
