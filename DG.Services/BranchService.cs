using System;
using System.Collections.Generic;
using System.Linq;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class BranchService
    {
        private readonly SCHMDbContext _context;
        private readonly BranchUnitOfWork _unitOfWork;

        public BranchService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new BranchUnitOfWork(_context);
        }

        public IEnumerable<Branch> GetAllBranches()
        {
            return _unitOfWork.BranchRepository.GetAll().OrderBy(x => x.Name);
        }

        public IEnumerable<Branch> GetActiveBranches()
        {
            return _unitOfWork.BranchRepository.GetActiveBranches();
        }

        public Branch GetBranchById(int id)
        {
            return _unitOfWork.BranchRepository.GetById(id);
        }

        public void AddBranch(Branch branch)
        {
            var entry = new Branch
            {
                Name = branch.Name,
                Address = branch.Address,
                Phone = branch.Phone,
                IsActive = branch.IsActive,
                Status = 1,
                CreatedBy = branch.CreatedBy
            };
            _unitOfWork.BranchRepository.Add(entry);
            _unitOfWork.Save(branch.CreatedBy.HasValue ? branch.CreatedBy.ToString() : "");
        }

        public void EditBranch(Branch branch)
        {
            var entry = GetBranchById(branch.Id);
            if (entry == null)
            {
                return;
            }
            entry.Name = branch.Name;
            entry.Address = branch.Address;
            entry.Phone = branch.Phone;
            entry.IsActive = branch.IsActive;
            entry.UpdatedAt = DateTime.Now;
            entry.UpdatedBy = branch.UpdatedBy;
            _unitOfWork.BranchRepository.Update(entry);
            _unitOfWork.Save(branch.UpdatedBy.HasValue ? branch.UpdatedBy.ToString() : "");
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
