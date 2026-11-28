using DG.Entities;
using System.Collections.Generic;
using System.Linq;
using DG.Services;

namespace DG.Web.Models
{
    public class PasswordPolicyConfigModel
    {
        private PasswordPolicyConfigService PasswordPolicyConfigService;
        public List<PasswordPolicyConfig> PasswordPolicyConfigList { get; set; }
        public int AutthorizeUserId { get; set; }
        public PasswordPolicyConfigModel()
        {
            PasswordPolicyConfigService = new PasswordPolicyConfigService();
            PasswordPolicyConfigList = GetAll().ToList();
            AutthorizeUserId = AuthenticatedUser.GetUserFromIdentity().UserId;
        }
        public IEnumerable<PasswordPolicyConfig> GetAll()
        {
            return PasswordPolicyConfigService.GetAllPasswordPolicyConfig();
        }

        public void Edit()
        {
            foreach (var passwordPolicy in PasswordPolicyConfigList)
            {
                PasswordPolicyConfigService.EditPasswordPolicyConfig(passwordPolicy, AutthorizeUserId);
            }
        }

        public PasswordPolicyConfig GetPasswordPolicyByType(string userType)
        {
            return PasswordPolicyConfigService.GetPasswordPolicyByUserType(userType);
        }
    }
}