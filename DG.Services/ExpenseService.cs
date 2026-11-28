using System;
using System.Collections.Generic;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class ExpenseService
    {
        private readonly SCHMDbContext _context;
        private readonly ExpenseUnitOfWork _unitOfWork;

        public ExpenseService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new ExpenseUnitOfWork(_context);
        }

        public IEnumerable<Expense> GetExpenses(int? branchId, DateTime? fromDate, DateTime? toDate)
        {
            return _unitOfWork.ExpenseRepository.GetExpenses(branchId, fromDate, toDate);
        }

        public Expense GetById(int id)
        {
            return _unitOfWork.ExpenseRepository.GetById(id);
        }

        public decimal GetTotal(int? branchId, DateTime fromDate, DateTime toDate)
        {
            return _unitOfWork.ExpenseRepository.GetTotal(branchId, fromDate, toDate);
        }

        public void Add(Expense expense)
        {
            var entry = new Expense
            {
                ExpenseCategoryId = expense.ExpenseCategoryId,
                BranchId = expense.BranchId,
                ExpenseDate = expense.ExpenseDate,
                Amount = expense.Amount,
                Remarks = expense.Remarks,
                Status = 1,
                CreatedBy = expense.CreatedBy
            };
            _unitOfWork.ExpenseRepository.Add(entry);
            _unitOfWork.Save();
        }

        public void Edit(Expense expense)
        {
            var entry = GetById(expense.Id);
            if (entry == null)
            {
                return;
            }
            entry.ExpenseCategoryId = expense.ExpenseCategoryId;
            if (expense.BranchId.HasValue)
            {
                entry.BranchId = expense.BranchId;
            }
            entry.ExpenseDate = expense.ExpenseDate;
            entry.Amount = expense.Amount;
            entry.Remarks = expense.Remarks;
            entry.UpdatedAt = expense.UpdatedAt;
            entry.UpdatedBy = expense.UpdatedBy;
            _unitOfWork.ExpenseRepository.Update(entry);
            _unitOfWork.Save();
        }

        public void Delete(int id, string currUserId)
        {
            _unitOfWork.ExpenseRepository.Delete(id);
            _unitOfWork.Save(currUserId);
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
