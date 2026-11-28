using System;
using System.Security.Principal;
using System.Web.Mvc;
namespace DG.Web.Models
{
    [Authorize]
    public static class AuthenticatedUser
    {
        public static AuthenticatedUserModel GetUserFromIdentity()
        {
            var authenticatedUserData = System.Web.HttpContext.Current.User.Identity.Name;

            return ParseIdentity(authenticatedUserData);
        }
        public static AuthenticatedUserModel GetUserFromIdentity(IPrincipal user)
        {
            var authenticatedUserData = user == null ? System.Web.HttpContext.Current.User.Identity.Name : user.Identity.Name;
            return ParseIdentity(authenticatedUserData);
        }

        private static AuthenticatedUserModel ParseIdentity(string authenticatedUserData)
        {
            var parts = authenticatedUserData.Split('|');
            int? branchId = null;
            if (parts.Length > 5)
            {
                int parsed;
                if (int.TryParse(parts[5], out parsed) && parsed > 0)
                {
                    branchId = parsed;
                }
            }
            return new AuthenticatedUserModel
            {
                UserId = Convert.ToInt32(parts[0]),
                Username = parts[1],
                FullName = parts[2],
                ImageLink = (string.IsNullOrEmpty(parts[3]))
                    ? "~/Content/img/no-image.jpg"
                    : "~" + parts[3],
                Roles = parts.Length > 4 ? parts[4].Split('~') : new string[0],
                BranchId = branchId
            };
        }
    }
    public class AuthenticatedUserModel
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string ImageLink { get; set; }
        public string[] Roles { get; set; }
        public int? BranchId { get; set; }
    }
}