using System;
using System.Linq;
using System.Web;

namespace DG.Web.Models
{
    public static class BranchContext
    {
        public const string SessionKey = "SelectedBranchId";

        public static bool IsSuperAdmin()
        {
            if (HttpContext.Current == null || HttpContext.Current.User == null || !HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return false;
            }
            var user = AuthenticatedUser.GetUserFromIdentity();
            return user.Roles != null && user.Roles.Any(r => r == "Global_SupAdmin");
        }

        public static int? GetUserBranchId()
        {
            if (HttpContext.Current == null || HttpContext.Current.User == null || !HttpContext.Current.User.Identity.IsAuthenticated)
            {
                return null;
            }
            return AuthenticatedUser.GetUserFromIdentity().BranchId;
        }

        public static int? GetFilterBranchId()
        {
            if (IsSuperAdmin())
            {
                var session = HttpContext.Current.Session;
                if (session != null && session[SessionKey] != null)
                {
                    var selected = Convert.ToInt32(session[SessionKey]);
                    return selected > 0 ? selected : (int?)null;
                }
                return null;
            }
            return GetUserBranchId();
        }

        public static int? GetStampBranchId(int? postedBranchId)
        {
            if (IsSuperAdmin())
            {
                if (postedBranchId.HasValue && postedBranchId.Value > 0)
                {
                    return postedBranchId;
                }
                return GetFilterBranchId();
            }
            return GetUserBranchId();
        }

        public static bool CanAccess(int? rowBranchId)
        {
            if (IsSuperAdmin())
            {
                return true;
            }
            var mine = GetUserBranchId();
            return mine.HasValue && rowBranchId == mine;
        }
    }
}
