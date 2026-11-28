using System.Collections.Generic;
using System.Linq;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class ExpenseCategoryService
    {
        private readonly SCHMDbContext _context;
        private readonly ExpenseCategoryUnitOfWork _unitOfWork;

        public ExpenseCategoryService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new ExpenseCategoryUnitOfWork(_context);
        }

        public IEnumerable<ExpenseCategory> GetAll()
        {
            return _unitOfWork.ExpenseCategoryRepository.GetAll().OrderBy(x => x.DisplayOrder).ThenBy(x => x.Name);
        }

        public IEnumerable<ExpenseCategory> GetActive()
        {
            return _unitOfWork.ExpenseCategoryRepository.GetActiveCategories();
        }

        public ExpenseCategory GetById(int id)
        {
            return _unitOfWork.ExpenseCategoryRepository.GetById(id);
        }

        public void Add(ExpenseCategory category)
        {
            var entry = new ExpenseCategory
            {
                Name = category.Name,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive,
                Status = 1,
                CreatedBy = category.CreatedBy
            };
            _unitOfWork.ExpenseCategoryRepository.Add(entry);
            _unitOfWork.Save();
        }

        public void Edit(ExpenseCategory category)
        {
            var entry = GetById(category.Id);
            if (entry == null)
            {
                return;
            }
            entry.Name = category.Name;
            entry.DisplayOrder = category.DisplayOrder;
            entry.IsActive = category.IsActive;
            entry.Status = category.IsActive ? (byte)1 : (byte)0;
            entry.UpdatedAt = category.UpdatedAt;
            entry.UpdatedBy = category.UpdatedBy;
            _unitOfWork.ExpenseCategoryRepository.Update(entry);
            _unitOfWork.Save();
        }

        public void Delete(int id, string currUserId)
        {
            _unitOfWork.ExpenseCategoryRepository.Delete(id);
            _unitOfWork.Save(currUserId);
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
