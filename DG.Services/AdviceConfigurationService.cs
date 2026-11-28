using System.Collections.Generic;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class AdviceConfigurationService
    {
        private readonly SCHMDbContext _context;
        private readonly AdviceConfigurationUnitOfWork _unitOfWork;

        public AdviceConfigurationService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new AdviceConfigurationUnitOfWork(_context);
        }

        public IEnumerable<AdviceConfiguration> GetAll()
        {
            return _unitOfWork.AdviceConfigurationRepository.GetAllOrdered();
        }

        public IEnumerable<AdviceConfiguration> GetActive()
        {
            return _unitOfWork.AdviceConfigurationRepository.GetActive();
        }

        public AdviceConfiguration GetById(int id)
        {
            return _unitOfWork.AdviceConfigurationRepository.GetById(id);
        }

        public void Add(AdviceConfiguration item)
        {
            _unitOfWork.AdviceConfigurationRepository.Add(new AdviceConfiguration
            {
                Name = item.Name,
                DisplayOrder = item.DisplayOrder,
                IsActive = item.IsActive,
                Status = 1,
                CreatedBy = item.CreatedBy
            });
            _unitOfWork.Save();
        }

        public void Edit(AdviceConfiguration item)
        {
            var entry = GetById(item.Id);
            if (entry == null)
            {
                return;
            }
            entry.Name = item.Name;
            entry.DisplayOrder = item.DisplayOrder;
            entry.IsActive = item.IsActive;
            entry.Status = item.IsActive ? (byte)1 : (byte)0;
            entry.UpdatedAt = item.UpdatedAt;
            entry.UpdatedBy = item.UpdatedBy;
            _unitOfWork.AdviceConfigurationRepository.Update(entry);
            _unitOfWork.Save();
        }

        public void Delete(int id, string currUserId)
        {
            _unitOfWork.AdviceConfigurationRepository.Delete(id);
            _unitOfWork.Save(currUserId);
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
