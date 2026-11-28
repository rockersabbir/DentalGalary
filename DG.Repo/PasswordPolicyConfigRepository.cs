using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class PasswordPolicyConfigRepository : Repository<PasswordPolicyConfig>
    {
        private SCHMDbContext _context;
        public PasswordPolicyConfigRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public PasswordPolicyConfig GetByUserType(string userType)
        {
            return _context.PasswordPolicyConfigs.FirstOrDefault(x => x.UserType.ToUpper() == userType.ToUpper());
        }
    }
}
