using System.Collections.Generic;
using System.Linq;
using DG.Entities;
using DG.Common;

namespace DG.Repo
{
    public class GeneralConfigRepository : Repository<GeneralConfig>
    {
        public SCHMDbContext _context;

        public GeneralConfigRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }
        public IEnumerable<GeneralConfig> GetAllByKey(string key)
        {
            return _context.GeneralConfigs.Where(x => !x.IsDeleted && x.ConfigKey.Equals(key)).OrderBy(x => x.ConfigValue);
        }

        public GeneralConfig GetByKey(string key)
        {
            return _context.GeneralConfigs.FirstOrDefault(x => !x.IsDeleted && x.ConfigKey.Equals(key));
        }
        public GeneralConfig GetByValue(string key, string value)
        {
            return _context.GeneralConfigs.FirstOrDefault(x => !x.IsDeleted && x.ConfigKey.Equals(key) && x.ConfigValue.ToLower().Equals(value.ToLower()));
        }
        public bool IsAgentNameNotExist(string AgentName, string InitialAgentName)
        {
            bool isNotExist = true;
            if (AgentName != string.Empty && InitialAgentName == "undefined")
            {
                var isExist = _context.GeneralConfigs.Any(x => !x.IsDeleted && x.ConfigKey.Equals(EnumGeneralConfigKey.Agent.ToString()) && x.ConfigValue.ToLower().Equals(AgentName.ToLower()));
                if (isExist)
                {
                    isNotExist = false;
                }
            }
            if (AgentName != string.Empty && InitialAgentName != "undefined")
            {
                var isExist = _context.GeneralConfigs.Any(x => !x.IsDeleted && x.ConfigKey.Equals(EnumGeneralConfigKey.Agent.ToString()) && x.ConfigValue.ToLower().Equals(AgentName.ToLower()) && x.ConfigValue.ToLower() != InitialAgentName.ToLower());
                if (isExist)
                {
                    isNotExist = false;
                }
            }
            return isNotExist;
        }
        public bool IsCountryMasterNotExist(string CountryName, string InitialCountryName)
        {
            bool isNotExist = true;
            if (CountryName != string.Empty && InitialCountryName == "undefined")
            {
                var isExist = _context.GeneralConfigs.Any(x => !x.IsDeleted && x.ConfigKey.Equals(EnumGeneralConfigKey.CountryMaster.ToString()) && x.ConfigValue.ToLower().Equals(CountryName.ToLower()));
                if (isExist)
                {
                    isNotExist = false;
                }
            }
            if (CountryName != string.Empty && InitialCountryName != "undefined")
            {
                var isExist = _context.GeneralConfigs.Any(x => !x.IsDeleted && x.ConfigKey.Equals(EnumGeneralConfigKey.CountryMaster.ToString()) && x.ConfigValue.ToLower().Equals(CountryName.ToLower()) && x.ConfigValue.ToLower() != InitialCountryName.ToLower());
                if (isExist)
                {
                    isNotExist = false;

                }
            }
            return isNotExist;
        }
        public bool IsDepartmentNotExist(string DepartmentName, string InitialDepartmentName)
        {
            bool isNotExist = true;
            if (DepartmentName != string.Empty && InitialDepartmentName == "undefined")
            {
                var isExist = _context.GeneralConfigs.Any(x => !x.IsDeleted && x.ConfigKey.Equals(EnumGeneralConfigKey.Department.ToString()) && x.ConfigValue.ToLower().Equals(DepartmentName.ToLower()));
                if (isExist)
                {
                    isNotExist = false;
                }
            }
            if (DepartmentName != string.Empty && InitialDepartmentName != "undefined")
            {
                var isExist = _context.GeneralConfigs.Any(x => !x.IsDeleted && x.ConfigKey.Equals(EnumGeneralConfigKey.Department.ToString()) && x.ConfigValue.ToLower().Equals(DepartmentName.ToLower()) && x.ConfigValue.ToLower() != InitialDepartmentName.ToLower());
                if (isExist)
                {
                    isNotExist = false;
                }
            }
            return isNotExist;
        }
        public bool IsDesignationNotExist(string DesignationName, string InitialDesignationName)
        {
            bool isNotExist = true;
            if (DesignationName != string.Empty && InitialDesignationName == "undefined")
            {
                var isExist = _context.GeneralConfigs.Any(x => !x.IsDeleted && x.ConfigKey.Equals(EnumGeneralConfigKey.Designation.ToString()) && x.ConfigValue.ToLower().Equals(DesignationName.ToLower()));
                if (isExist)
                {
                    isNotExist = false;
                }
            }
            if (DesignationName != string.Empty && InitialDesignationName != "undefined")
            {
                var isExist = _context.GeneralConfigs.Any(x => !x.IsDeleted && x.ConfigKey.Equals(EnumGeneralConfigKey.Designation.ToString()) && x.ConfigValue.ToLower().Equals(DesignationName.ToLower()) && x.ConfigValue.ToLower() != InitialDesignationName.ToLower());
                if (isExist)
                {
                    isNotExist = false;
                }
            }
            return isNotExist;
        }
    }
}
