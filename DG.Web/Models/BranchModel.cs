using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    [NotMapped]
    public class BranchModel : Branch
    {
        private readonly BranchService _branchService;

        public BranchModel()
        {
            _branchService = new BranchService();
            IsActive = true;
        }

        public BranchModel(int id) : this()
        {
            var entry = _branchService.GetBranchById(id);
            if (entry != null)
            {
                Id = entry.Id;
                Name = entry.Name;
                Address = entry.Address;
                Phone = entry.Phone;
                IsActive = entry.IsActive;
                Status = entry.Status;
            }
        }

        public IEnumerable<Branch> GetAll()
        {
            return _branchService.GetAllBranches();
        }

        public void Add()
        {
            CreatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _branchService.AddBranch(this);
        }

        public void Edit()
        {
            UpdatedBy = AuthenticatedUser.GetUserFromIdentity().UserId;
            _branchService.EditBranch(this);
        }

        public void Dispose()
        {
            _branchService.Dispose();
        }
    }
}
