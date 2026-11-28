using System.Collections.Generic;
using System.Linq;
using DG.Repo;
using DG.Entities;

namespace DG.Services
{
    public class PasswordPolicyConfigService
    {
        private SCHMDbContext _context { get; set; }
        private PasswordPolicyConfigUnitOfWork passwordPolicyConfigUnitOfWork { get; set; }
        public PasswordPolicyConfigService()
        {
            _context = new SCHMDbContext();
            passwordPolicyConfigUnitOfWork = new PasswordPolicyConfigUnitOfWork(_context);
        }

        public void AddPasswordPolicyConfig(PasswordPolicyConfig passwordPolicyConfig, int authorizeId)
        {
            var newPasswordPolicyConfig = new PasswordPolicyConfig()
            {
                UserType = passwordPolicyConfig.UserType,
                PasswordExpire = passwordPolicyConfig.PasswordExpire,
                LockUnathorizeAccess = passwordPolicyConfig.LockUnathorizeAccess,
                SessionOutTime = passwordPolicyConfig.SessionOutTime,
                MaxLegth = passwordPolicyConfig.MaxLegth,
                MinLegth = passwordPolicyConfig.MinLegth,
                RequireLowerCase = passwordPolicyConfig.RequireLowerCase,
                MinLowerCase = passwordPolicyConfig.MinLowerCase,
                RequireUpperCase = passwordPolicyConfig.RequireUpperCase,
                MinUpperCase = passwordPolicyConfig.MinUpperCase,
                RequireSpecialChar = passwordPolicyConfig.RequireSpecialChar,
                MinSpecialChar = passwordPolicyConfig.MinSpecialChar,
                RequiredNumericChar = passwordPolicyConfig.RequiredNumericChar,
                MinNumber = passwordPolicyConfig.MinNumber,
                Status = passwordPolicyConfig.Status,

            };
            passwordPolicyConfigUnitOfWork.PasswordPolicyConfigRepository.Add(newPasswordPolicyConfig);
            passwordPolicyConfigUnitOfWork.Save(authorizeId.ToString());
        }


        public void EditPasswordPolicyConfig(PasswordPolicyConfig passwordPolicyConfig, int authorizeId)
        {
            var passwordPolicyEntry = passwordPolicyConfigUnitOfWork.PasswordPolicyConfigRepository.GetById(passwordPolicyConfig.Id);
            if (passwordPolicyEntry != null)
            {

                passwordPolicyEntry.PasswordExpire = passwordPolicyConfig.PasswordExpire;
                passwordPolicyEntry.LockUnathorizeAccess = passwordPolicyConfig.LockUnathorizeAccess;
                passwordPolicyEntry.SessionOutTime = passwordPolicyConfig.SessionOutTime;
                passwordPolicyEntry.MaxLegth = passwordPolicyConfig.MaxLegth;
                passwordPolicyEntry.MinLegth = passwordPolicyConfig.MinLegth;
                passwordPolicyEntry.RequireLowerCase = passwordPolicyConfig.RequireLowerCase;
                passwordPolicyEntry.MinLowerCase = passwordPolicyEntry.RequireLowerCase ? passwordPolicyConfig.MinLowerCase : 0;
                passwordPolicyEntry.RequireUpperCase = passwordPolicyConfig.RequireUpperCase;
                passwordPolicyEntry.MinUpperCase = passwordPolicyConfig.RequireUpperCase ? passwordPolicyConfig.MinUpperCase : 0;
                passwordPolicyEntry.RequireSpecialChar = passwordPolicyConfig.RequireSpecialChar;
                passwordPolicyEntry.MinSpecialChar = passwordPolicyConfig.RequireSpecialChar ? passwordPolicyConfig.MinSpecialChar : 0;
                passwordPolicyEntry.RequiredNumericChar = passwordPolicyConfig.RequiredNumericChar;
                passwordPolicyEntry.MinNumber = passwordPolicyConfig.RequiredNumericChar ? passwordPolicyConfig.MinNumber : 0;
                passwordPolicyEntry.Status = passwordPolicyConfig.Status;
                passwordPolicyConfigUnitOfWork.PasswordPolicyConfigRepository.Update(passwordPolicyEntry);
                passwordPolicyConfigUnitOfWork.Save(authorizeId.ToString());
            }
        }
        public IEnumerable<PasswordPolicyConfig> GetAllPasswordPolicyConfig()
        {
            return passwordPolicyConfigUnitOfWork.PasswordPolicyConfigRepository.GetAll().Where(x => x.Status != 0);
        }
        public PasswordPolicyConfig GetById(int id)
        {
            return passwordPolicyConfigUnitOfWork.PasswordPolicyConfigRepository.GetById(id);
        }

        public PasswordPolicyConfig GetPasswordPolicyByUserType(string userType)
        {
            return passwordPolicyConfigUnitOfWork.PasswordPolicyConfigRepository.GetByUserType(userType);
        }
        public void Dispose()
        {
            passwordPolicyConfigUnitOfWork.Dispose();
        }
    }
}
