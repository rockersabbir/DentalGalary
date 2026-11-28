using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class DashboardService
    {
        private readonly SCHMDbContext _context;

        public DashboardService()
        {
            _context = new SCHMDbContext();
        }

        public int GetPatientCount(int? branchId)
        {
            var query = _context.Patients.Where(x => !x.IsDeleted);
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            return query.Count();
        }

        public int GetOperationCount(int? branchId, DateTime fromDate, DateTime toDate)
        {
            var query = _context.DentalPatientOperations.Where(x => !x.IsDeleted && x.OperationDate >= fromDate && x.OperationDate < toDate);
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            return query.Count();
        }

        public decimal GetPaidTotal(int? branchId, DateTime fromDate, DateTime toDate)
        {
            var query = from item in _context.DentalPatientOperationItems
                        join op in _context.DentalPatientOperations on item.DentalPatientOperationId equals op.Id
                        where !item.IsDeleted && !op.IsDeleted && op.OperationDate >= fromDate && op.OperationDate < toDate
                        select new { op.BranchId, item.Paid, item.Amount };
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            return query.Any() ? query.Sum(x => x.Paid) : 0;
        }

        public decimal GetAmountTotal(int? branchId, DateTime fromDate, DateTime toDate)
        {
            var query = from item in _context.DentalPatientOperationItems
                        join op in _context.DentalPatientOperations on item.DentalPatientOperationId equals op.Id
                        where !item.IsDeleted && !op.IsDeleted && op.OperationDate >= fromDate && op.OperationDate < toDate
                        select new { op.BranchId, item.Amount };
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            return query.Any() ? query.Sum(x => x.Amount) : 0;
        }

        public IEnumerable<DentalPatientOperation> GetRecentOperations(int? branchId, int take)
        {
            var query = _context.DentalPatientOperations.Include(x => x.Patient).Include(x => x.Branch).Where(x => !x.IsDeleted);
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            return query.OrderByDescending(x => x.OperationDate).ThenByDescending(x => x.Id).Take(take).ToList();
        }

        public int GetPrescriptionCount(int? branchId, DateTime fromDate, DateTime toDate)
        {
            var query = _context.Prescriptions.Where(x => !x.IsDeleted && x.PrescriptionDate >= fromDate && x.PrescriptionDate < toDate);
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            return query.Count();
        }

        public IEnumerable<Prescription> GetRecentPrescriptions(int? branchId, int take)
        {
            var query = _context.Prescriptions.Include(x => x.Patient).Include(x => x.Branch).Include(x => x.MedicineCollection).Where(x => !x.IsDeleted);
            if (branchId.HasValue)
            {
                query = query.Where(x => x.BranchId == branchId);
            }
            return query.OrderByDescending(x => x.PrescriptionDate).ThenByDescending(x => x.Id).Take(take).ToList();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
