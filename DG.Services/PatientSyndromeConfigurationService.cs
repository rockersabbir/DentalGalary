using System.Collections.Generic;
using System.Linq;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class PatientSyndromeConfigurationService
    {
        private SCHMDbContext _context;
        private PatientSyndromeConfigurationUnitOfWork _unitOfWork;

        public PatientSyndromeConfigurationService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new PatientSyndromeConfigurationUnitOfWork(_context);
        }

        public IEnumerable<PatientSyndromeConfiguration> GetAllConfigurations()
        {
            return _unitOfWork.PatientSyndromeConfigurationRepository.GetAll()
                .OrderBy(x => x.IsQuestionType ? 0 : 1)
                .ThenBy(x => x.DisplayOrder)
                .ThenBy(x => x.Name);
        }

        public IEnumerable<PatientSyndromeConfiguration> GetActiveConfigurations()
        {
            return _unitOfWork.PatientSyndromeConfigurationRepository.GetActiveConfigurations();
        }

        public IEnumerable<PatientSyndromeConfiguration> GetActiveByType(bool isQuestionType)
        {
            return _unitOfWork.PatientSyndromeConfigurationRepository.GetActiveByType(isQuestionType);
        }

        public PatientSyndromeConfiguration GetById(int id)
        {
            return _unitOfWork.PatientSyndromeConfigurationRepository.GetById(id);
        }

        public void AddConfiguration(PatientSyndromeConfiguration configuration)
        {
            var entry = new PatientSyndromeConfiguration
            {
                Name = configuration.Name,
                DisplayOrder = configuration.DisplayOrder,
                IsQuestionType = configuration.IsQuestionType,
                IsActive = configuration.IsActive,
                Status = 1,
                CreatedBy = configuration.CreatedBy
            };
            _unitOfWork.PatientSyndromeConfigurationRepository.Add(entry);
            _unitOfWork.Save();
        }

        public void EditConfiguration(PatientSyndromeConfiguration configuration)
        {
            var entry = GetById(configuration.Id);
            if (entry != null)
            {
                entry.Name = configuration.Name;
                entry.DisplayOrder = configuration.DisplayOrder;
                entry.IsQuestionType = configuration.IsQuestionType;
                entry.IsActive = configuration.IsActive;
                entry.Status = configuration.IsActive ? (byte)1 : (byte)0;
                entry.UpdatedAt = configuration.UpdatedAt;
                entry.UpdatedBy = configuration.UpdatedBy;
                _unitOfWork.PatientSyndromeConfigurationRepository.Update(entry);
                _unitOfWork.Save();
            }
        }

        public void DeleteConfiguration(int id, string currUserId)
        {
            _unitOfWork.PatientSyndromeConfigurationRepository.Delete(id);
            _unitOfWork.Save(currUserId);
        }

        public void Dispose()
        {
            _unitOfWork.Dispose();
        }
    }
}
