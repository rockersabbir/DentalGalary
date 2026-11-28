using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web.Mvc;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class ExpenseModel : Expense
    {
        private readonly ExpenseService _service;
        private readonly ExpenseCategoryService _categoryService;

        public IEnumerable<SelectListItem> CategorySelectLists { get; set; }

        public ExpenseModel()
        {
            _service = new ExpenseService();
            _categoryService = new ExpenseCategoryService();
            ExpenseDate = DateTime.Now;
            CategorySelectLists = new SelectList(_categoryService.GetActive(), "Id", "Name");
        }

        public ExpenseModel(int id) : this()
        {
            var entry = _service.GetById(id);
            if (entry == null)
            {
                return;
            }
            Id = entry.Id;
            ExpenseCategoryId = entry.ExpenseCategoryId;
            ExpenseCategory = entry.ExpenseCategory;
            BranchId = entry.BranchId;
            Branch = entry.Branch;
            ExpenseDate = entry.ExpenseDate;
            Amount = entry.Amount;
            Remarks = entry.Remarks;
        }

        public IEnumerable<Expense> GetList()
        {
            return _service.GetExpenses(BranchContext.GetFilterBranchId(), null, null);
        }

        public void Add()
        {
            CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            BranchId = BranchContext.GetStampBranchId(BranchId);
            _service.Add(this);
        }

        public void Edit()
        {
            UpdatedAt = DateTime.Now;
            UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            if (BranchContext.IsSuperAdmin())
            {
                BranchId = BranchContext.GetStampBranchId(BranchId);
            }
            else
            {
                BranchId = null;
            }
            _service.Edit(this);
        }

        public void Delete(int id)
        {
            _service.Delete(id, AuthenticatedUser.GetUserFromIdentity().UserId.ToString());
        }

        public void Dispose()
        {
            _service.Dispose();
            _categoryService.Dispose();
        }
    }
}
