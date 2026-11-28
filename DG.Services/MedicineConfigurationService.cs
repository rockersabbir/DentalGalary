using System.Collections.Generic;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class MedicineConfigurationService
    {
        private readonly SCHMDbContext _context;
        private readonly MedicineConfigurationUnitOfWork _unitOfWork;

        public MedicineConfigurationService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new MedicineConfigurationUnitOfWork(_context);
        }

        public IEnumerable<MedicineConfiguration> GetAll()
        {
            return _unitOfWork.MedicineConfigurationRepository.GetAllOrdered();
        }

        public IEnumerable<MedicineConfiguration> GetActive()
        {
            return _unitOfWork.MedicineConfigurationRepository.GetActive();
        }

        public MedicineConfiguration GetById(int id)
        {
            return _unitOfWork.MedicineConfigurationRepository.GetById(id);
        }

        public void Add(MedicineConfiguration item)
        {
            _unitOfWork.MedicineConfigurationRepository.Add(new MedicineConfiguration
            {
                Name = item.Name,
                Strength = item.Strength,
                DisplayOrder = item.DisplayOrder,
                IsActive = item.IsActive,
                Status = 1,
                CreatedBy = item.CreatedBy
            });
            _unitOfWork.Save();
        }

        public void Edit(MedicineConfiguration item)
        {
            var entry = GetById(item.Id);
            if (entry == null)
            {
                return;
            }
            entry.Name = item.Name;
            entry.Strength = item.Strength;
            entry.DisplayOrder = item.DisplayOrder;
            entry.IsActive = item.IsActive;
            entry.Status = item.IsActive ? (byte)1 : (byte)0;
            entry.UpdatedAt = item.UpdatedAt;
            entry.UpdatedBy = item.UpdatedBy;
            _unitOfWork.MedicineConfigurationRepository.Update(entry);
            _unitOfWork.Save();
        }

        public void Delete(int id, string currUserId)
        {
            _unitOfWork.MedicineConfigurationRepository.Delete(id);
            _unitOfWork.Save(currUserId);
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
