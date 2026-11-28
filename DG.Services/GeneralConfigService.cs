using System;
using System.Collections.Generic;
using DG.Entities;
using DG.Common;
using DG.Repo;

namespace DG.Services
{
    public class GeneralConfigService
    {
        private SCHMDbContext _context;
        private GeneralConfigUnitOfWork _generalConfigUnitOfWork;

        public GeneralConfigService()
        {
            _context = new SCHMDbContext();
            _generalConfigUnitOfWork = new GeneralConfigUnitOfWork(_context);
        }

        //public IEnumerable<Agent> GetAllAgents()
        //{
        //    var Agents = _agentUnitOfWork.AgentRepository.GetAll();
        //    return Agents.OrderBy(x => x.AgentName);
        //}

        public GeneralConfig GetGeneralConfigById(int id)
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.GetById(id);
        }

        public int AddGeneralConfig(string key, string value, byte status, int? loggedInUserId)
        {
            var newGeneralConfig = new GeneralConfig
            {
                ConfigKey = key,
                ConfigValue = value,
                Status = status,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.Now,
            };

            _generalConfigUnitOfWork.GeneralConfigRepository.Add(newGeneralConfig);
            _generalConfigUnitOfWork.Save(loggedInUserId.ToString());
            return newGeneralConfig.Id;
        }
        public void EditGeneralConfig(int id, string value, byte? status, int? loggedInUserId)
        {
            var generalConfigEntry = GetGeneralConfigById(id);
            generalConfigEntry.ConfigValue = value;
            if (status.HasValue)
            {
                generalConfigEntry.Status = status;
            }
            generalConfigEntry.UpdatedBy = loggedInUserId;
            generalConfigEntry.UpdatedAt = DateTime.Now;
            _generalConfigUnitOfWork.GeneralConfigRepository.Update(generalConfigEntry);
            _generalConfigUnitOfWork.Save(loggedInUserId.ToString());
        }
        public IEnumerable<GeneralConfig> GetAllAgents()
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.GetAllByKey(EnumGeneralConfigKey.Agent.ToString());
        }
        public IEnumerable<GeneralConfig> GetAllCountries()
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.GetAllByKey(EnumGeneralConfigKey.CountryMaster.ToString());
        }
        public GeneralConfig GetCountryByName(string countryName)
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.GetByValue(EnumGeneralConfigKey.CountryMaster.ToString(), countryName);
        }
        public IEnumerable<GeneralConfig> GetAllDepartments()
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.GetAllByKey(EnumGeneralConfigKey.Department.ToString());
        }
        public IEnumerable<GeneralConfig> GetAllDesignations()
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.GetAllByKey(EnumGeneralConfigKey.Designation.ToString());
        }
        public void DeleteGeneralConfig(int id, int? currUserId)
        {
            _generalConfigUnitOfWork.GeneralConfigRepository.Delete(id);
            _generalConfigUnitOfWork.Save(currUserId.ToString());
        }
        public bool IsAgentNameNotExist(string AgentName, string InitialAgentName)
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.IsAgentNameNotExist(AgentName, InitialAgentName);
        }
        public bool IsCountryMasterNotExist(string CountryName, string InitialCountryName)
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.IsCountryMasterNotExist(CountryName, InitialCountryName);
        }
        public bool IsDepartmentNotExist(string DepartmentName, string InitialDepartmentName)
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.IsDepartmentNotExist(DepartmentName, InitialDepartmentName);
        }
        public bool IsDesignationNotExist(string DesignationName, string InitialDesignationName)
        {
            return _generalConfigUnitOfWork.GeneralConfigRepository.IsDesignationNotExist(DesignationName, InitialDesignationName);
        }

        public void Dispose()
        {
            _generalConfigUnitOfWork.Dispose();
        }
    }
}
