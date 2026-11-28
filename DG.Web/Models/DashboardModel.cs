using System;
using System.Collections.Generic;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    public class DashboardModel
    {
        public int PatientCount { get; set; }
        public int OperationsToday { get; set; }
        public int OperationsThisMonth { get; set; }
        public int PrescriptionsThisMonth { get; set; }
        public decimal AmountThisMonth { get; set; }
        public decimal PaidThisMonth { get; set; }
        public decimal DueThisMonth { get; set; }
        public decimal ExpenseThisMonth { get; set; }
        public decimal NetThisMonth { get; set; }
        public IEnumerable<DentalPatientOperation> RecentOperations { get; set; }
        public IEnumerable<Prescription> RecentPrescriptions { get; set; }
        public IEnumerable<Expense> RecentExpenses { get; set; }
        public string ClinicLabel { get; set; }

        public static DashboardModel Load()
        {
            var branchId = BranchContext.GetFilterBranchId();
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var tomorrow = today.AddDays(1);
            var nextMonth = monthStart.AddMonths(1);

            var dashboardService = new DashboardService();
            var expenseService = new ExpenseService();
            var model = new DashboardModel();
            try
            {
                model.PatientCount = dashboardService.GetPatientCount(branchId);
                model.OperationsToday = dashboardService.GetOperationCount(branchId, today, tomorrow);
                model.OperationsThisMonth = dashboardService.GetOperationCount(branchId, monthStart, nextMonth);
                model.PrescriptionsThisMonth = dashboardService.GetPrescriptionCount(branchId, monthStart, nextMonth);
                model.AmountThisMonth = dashboardService.GetAmountTotal(branchId, monthStart, nextMonth);
                model.PaidThisMonth = dashboardService.GetPaidTotal(branchId, monthStart, nextMonth);
                model.DueThisMonth = model.AmountThisMonth - model.PaidThisMonth;
                model.ExpenseThisMonth = expenseService.GetTotal(branchId, monthStart, nextMonth);
                model.NetThisMonth = model.PaidThisMonth - model.ExpenseThisMonth;
                model.RecentOperations = dashboardService.GetRecentOperations(branchId, 8);
                model.RecentPrescriptions = dashboardService.GetRecentPrescriptions(branchId, 8);
                model.RecentExpenses = expenseService.GetExpenses(branchId, monthStart, nextMonth);
                if (branchId.HasValue)
                {
                    var branch = new BranchService().GetBranchById(branchId.Value);
                    model.ClinicLabel = branch != null ? branch.Name : "Selected clinic";
                }
                else
                {
                    model.ClinicLabel = BranchContext.IsSuperAdmin() ? "All clinics" : "My clinic";
                }
            }
            finally
            {
                dashboardService.Dispose();
                expenseService.Dispose();
            }
            return model;
        }
    }
}
