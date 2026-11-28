using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class ExpenseCategoryModel : ExpenseCategory
    {
        private readonly ExpenseCategoryService _service;

        public ExpenseCategoryModel()
        {
            _service = new ExpenseCategoryService();
            IsActive = true;
        }

        public ExpenseCategoryModel(int? id) : this()
        {
            if (id == null)
            {
                return;
            }
            var entry = _service.GetById(id.Value);
            if (entry == null)
            {
                return;
            }
            Id = entry.Id;
            Name = entry.Name;
            DisplayOrder = entry.DisplayOrder;
            IsActive = entry.IsActive;
        }

        public IEnumerable<ExpenseCategory> GetAll()
        {
            return _service.GetAll();
        }

        public void Add()
        {
            CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _service.Add(this);
        }

        public void Edit()
        {
            UpdatedAt = DateTime.Now;
            UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _service.Edit(this);
        }

        public void Delete(int id)
        {
            _service.Delete(id, AuthenticatedUser.GetUserFromIdentity().UserId.ToString());
        }

        public void Dispose()
        {
            _service.Dispose();
        }
    }
}
