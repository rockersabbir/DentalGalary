using DG.Entities;
using DG.Services;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;

namespace DG.Web.Models
{
    [NotMapped]
    public class UserModel : User
    {
        private UserService _userService;
        private GeneralConfigService _generalConfigService;
        //private DesignationService _generalConfigService;

        public IEnumerable<SelectListItem> Departments { get; set; }
        public IEnumerable<SelectListItem> Designations { get; set; }

        public int CurrentUserId { get; set; }
        public UserModel()
        {
            _userService = new UserService();
            _generalConfigService = new GeneralConfigService();

            Departments = new SelectList(_generalConfigService.GetAllDepartments(), "Id", "ConfigValue");
            Designations = new SelectList(_generalConfigService.GetAllDesignations(), "Id", "ConfigValue");
            CurrentUserId = AuthenticatedUser.GetUserFromIdentity().UserId;
        }
        public IEnumerable<User> GetAllUser()
        {
            return _userService.GetAllUsers();
        }
        public IEnumerable<User> GetAllUsersSearchList(UserSearchModel model)
        {
            var usersSearchList = _userService.GetAllUsersSearchList(model.SName);
            return usersSearchList;
        }
        public IEnumerable<User> GetAllUsersPagedList(UserSearchModel model)
        {
            var userPagedList = _userService.GetAllUsersPagedList(model.Page, model.PageSize, model.SName, BranchContext.GetFilterBranchId(), model.Sort, model.SortDir, out int totalRecords, out int recordsFiltered).ToList();
            model.TotalRecords = recordsFiltered;
            return userPagedList;
        }
        public User GetUserById(int id)
        {
            return _userService.GetUserById(id);
        }
        public User GetUserByUsername(string username)
        {
            return _userService.GetUserByUsername(username);
        }

        public IEnumerable<User> GetAllAcM()
        {
            return _userService.GetAllAcM();
        }
        public int GetMyAcMId(int userId)
        {
            var acmList = GetAllAcM();

            if (acmList.Any(x => x.Id == userId))
            {
                return userId;
            }
            else if (_userService.GetSupervisorId(userId)>0 && acmList.Any(x => x.Id == _userService.GetSupervisorId(userId)))
            {
                return _userService.GetSupervisorId(userId);
            }
            return 0;
        }
        public bool IsUserNameExist(string UserName, string InitialUserName)
        {
            return _userService.IsUserNameExist(UserName, InitialUserName);
        }
        public bool IsEmailExist(string Email, string InitialEmail)
        {
            return _userService.IsEmailExist(Email, InitialEmail);
        }
        public void Delete(int id)
        {
            _userService.DeleteUser(id, CurrentUserId);
        }
        public void Active(int id)
        {
            _userService.ActiveUser(id, CurrentUserId);
        }
        public void Inactive(int id)
        {
            _userService.InactiveUser(id, CurrentUserId);
        }

        public void ResetPassword(int id)
        {
            var user = _userService.GetUserById(id);
            MD5 md5Hash = MD5.Create();
            if (user != null)
            {
                string password = "12345";
                _userService.ResetPassword(id, GetMd5Hash(md5Hash, password));
            }
        }

        static string GetMd5Hash(MD5 md5Hash, string input)
        {

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }
        public List<string> GetAllModule()
        {
            return _userService.GetAllModules();
        }

        public List<string> GetAllAction()
        {
            return _userService.GetAllActions();
        }
    }
}