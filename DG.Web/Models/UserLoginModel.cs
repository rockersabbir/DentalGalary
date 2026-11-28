using System.ComponentModel.DataAnnotations;
using DG.Entities;
using DG.Services;


namespace DG.Web.Models
{
    public class UserLoginModel
    {
        [Required]
        [Display(Name = "Username")]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }

        private UserService _userService;
        public UserLoginModel()
        {
            _userService = new UserService();
        }
        public User GetUserById(int id)
        {
            return _userService.GetUserById(id);
        }
        public User GetUserByUsername(string username)
        {
            return _userService.GetUserByUsername(username);
        }
        public bool CheckUsernameIsValid(string username)
        {
            return _userService.CheckUsernameIsValid(username);
        }
        public User GetValidUserByPassword(string username, string password)
        {
            return _userService.GetValidUserByPassword(username, password);
        }
        public void SaveLogin(string userId, string sessionId, bool loggedIn)
        {
            _userService.SaveLogin(userId, sessionId, loggedIn);
        }
        public bool IsLockedOut(int id)
        {
            return _userService.IsLockedOut(id);
        }
        public bool IsLockedOut(User user)
        {
            return _userService.IsLockedOut(user);
        }
        public bool GetLockoutEnabled(int id)
        {
            return _userService.GetLockoutEnabled(id);
        }
        public bool GetLockoutEnabled(User user)
        {
            return _userService.GetLockoutEnabled(user);
        }
        public bool IsPasswordValidityExpired(int id)
        {
            return _userService.IsPasswordValidityExpired(id);
        }
        public bool IsPasswordValidityExpired(User user)
        {
            return _userService.IsPasswordValidityExpired(user);
        }
        public bool IsFirstLogin(int id)
        {
            return _userService.IsFirstLogin(id);
        }
        public bool IsFirstLogin(User user)
        {
            return _userService.IsFirstLogin(user);
        }
        public void AccessFailed(int id)
        {
            _userService.AccessFailed(id);
        }
        public int GetMaxAccesFailedAttempt(int id)
        {
            return _userService.GetMaxAccesFailedAttempt(id);
        }

        public int GetMaxAccesFailedAttempt(User user)
        {
            return _userService.GetMaxAccesFailedAttempt(user);
        }
        public void ResetAccesFailedCount(int id)
        {
            _userService.ResetAccesFailedCount(id);
        }
        public void ResetAccesFailedCount(User user)
        {
            _userService.ResetAccesFailedCount(user);
        }
        public string[] GetRolesByUserId(int id)
        {
            return _userService.GetRolesById(id);
        }
        public string GetRolesStringByUserId(int id)
        {
            string rolesString = "";
            foreach (var rolePermission in GetRolesByUserId(id))
            {
                rolesString += rolePermission + "~";
            }
            rolesString = rolesString.Trim('~', ' ');
            return rolesString;
        }
    }
    public class ChangePsswordViewModel
    {
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string OldPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [System.ComponentModel.DataAnnotations.Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        private UserService _userService;
        public ChangePsswordViewModel()
        {
            _userService = new UserService();
        }
        public void SaveNewPassword(string userName, string hashNewPassword)
        {
            _userService.SaveNewPassword(userName, hashNewPassword);
        }
        public User GetUserById(int id)
        {
            return _userService.GetUserById(id);
        }
        public User GetUserByUsername(string username)
        {
            return _userService.GetUserByUsername(username);
        }
        public bool CheckUsernameIsValid(string username)
        {
            return _userService.CheckUsernameIsValid(username);
        }
        public User GetValidUserByPassword(string username, string password)
        {
            return _userService.GetValidUserByPassword(username, password);
        }
    }
    public class ResetPassViewModel
    {
        public int UserId { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string ReturnToken { get; set; }
    }
}