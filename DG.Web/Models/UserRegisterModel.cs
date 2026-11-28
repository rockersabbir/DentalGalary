using System;
using System.Collections.Generic;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc;
using DG.Entities;
using DG.Services;
using System.Security.Cryptography;
using System.Text;
using System.IO;
namespace DG.Web.Models
{
    [NotMapped]
    public class UserRegisterModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [Required]
        [Remote("IsUserNameExist", "User", ErrorMessage = "Username already Exist", AdditionalFields = "InitialUserName")]
        [Display(Name = "User  Name")]
        public string UserName { get; set; }
        [Required]
        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        [Remote("IsEmailExist", "User", ErrorMessage = "Email already Exist", AdditionalFields = "InitialEmail")]
        public string Email { get; set; }

        [MaxLength(1000)]
        [Display(Name = "Present Address")]
        public string PresentAddress { get; set; }
        [MaxLength(1000)]
        [Display(Name = "Permanent Address")]
        public string PermanentAddress { get; set; }

        [Display(Name = "Joining Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? JoiningDate { get; set; }

        [Display(Name = "Father Name")]
        public string FatherName { get; set; }
        [Display(Name = "Mother Name")]
        public string MotherName { get; set; }
        [Display(Name = "Spouse Name")]
        public string SpouseName { get; set; }

        public string InitialUserName { get; set; }
        public string InitialEmail { get; set; }
        [Display(Name = "Mobile")]
        public string MobileNumber { get; set; }
        [Display(Name = "Present Address")]
        public string Address { get; set; }
        //[Required]
        public string Gender { get; set; }
        public bool SupUser { get; set; }
        [Display(Name = "Image Link")]
        public string ImageFile { get; set; }
        [Display(Name = "Image")]
        public HttpPostedFileBase ImageFileBase { get; set; }
        [Display(Name = "Signature")]
        public HttpPostedFileBase SignatureFileBase { get; set; }

        [Display(Name = "User Role")]
        [Required]
        public int RoleId { get; set; }
        [ForeignKey("RoleId")]
        public virtual UserRole UserRole { get; set; }
        public byte? Status { get; set; }

        [MaxLength(1000)]
        [Display(Name = "NID No")]
        public string NidNo { get; set; }

        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }
        [ForeignKey("DepartmentId")]
        public virtual GeneralConfig Department { get; set; }
        //[Required]
        [Display(Name = "Designation")]
        public int? DesignationId { get; set; }
        [ForeignKey("DesignationId")]
        public virtual GeneralConfig Designation { get; set; }
        [Display(Name = "Clinic")]
        public int? BranchId { get; set; }
        [ForeignKey("BranchId")]
        public virtual Branch Branch { get; set; }

        [MaxLength(1000)]
        [Display(Name = "Card No")]
        public string CardNo { get; set; }
        //[Required]
        public string UserType { get; set; }
        public string UserSignature { get; set; }
        //[Required]
        public string EmployeeType { get; set; }
        public string ExpireDateStr { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ExpireDate { get; set; }

        [Display(Name = "Short Name")]
        public string ShortName { get; set; }
        [Display(Name = "Birth Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? BirthDate { get; set; }
        [Display(Name = "Supervisor")]
        public int? SuperVisorId { get; set; }
        public virtual User SuperVisor { get; set; }

        private UserService _userService;
        private GeneralConfigService _generalConfigService;
        private BranchService _branchService;
        // private DesignationService _generalConfigService;
        private UserRoleService _userRoleService;
        private PasswordPolicyConfigService passwordPolicyConfigService;
        public IEnumerable<SelectListItem> Departments { get; set; }
        public IEnumerable<SelectListItem> Designations { get; set; }
        public IEnumerable<SelectListItem> Branches { get; set; }
        public IEnumerable<UserRole> Roles { get; set; }
        public IEnumerable<SelectListItem> SuperVisorSelectList { get; set; }
        public bool CanAssignBranch { get; set; }
        public string BranchName { get; set; }
        public UserRegisterModel()
        {
            _userService = new UserService();
            _generalConfigService = new GeneralConfigService();
            _branchService = new BranchService();

            _userRoleService = new UserRoleService();
            passwordPolicyConfigService = new PasswordPolicyConfigService();
            Departments = new SelectList(_generalConfigService.GetAllDepartments(), "Id", "ConfigValue");
            Designations = new SelectList(_generalConfigService.GetAllDesignations(), "Id", "ConfigValue");
            Branches = new SelectList(_branchService.GetActiveBranches(), "Id", "Name");
            SuperVisorSelectList = new SelectList(_userService.GetAllUsers(), "Id", "Name");
            Roles = _userRoleService.GetAllRoles();
            ExpireDate = ExpireDateStr != "" ? Convert.ToDateTime(ExpireDateStr) : DateTime.Now;
            CanAssignBranch = BranchContext.IsSuperAdmin();
            if (!CanAssignBranch)
            {
                BranchId = BranchContext.GetUserBranchId();
                var ownBranch = BranchId.HasValue ? _branchService.GetBranchById(BranchId.Value) : null;
                BranchName = ownBranch != null ? ownBranch.Name : "";
            }
        }

        public UserRegisterModel(int id) : this()
        {
            var userEntry = _userService.GetUserById(id);
            if (userEntry != null)
            {
                Id = userEntry.Id;
                Name = userEntry.Name;
                UserName = userEntry.UserName;
                ShortName = userEntry.ShortName;
                BirthDate = userEntry.BirthDate;
                FatherName = userEntry.FatherName;
                MotherName = userEntry.MotherName;
                SpouseName = userEntry.SpouseName;
                PermanentAddress = userEntry.PermanentAddress;
                PresentAddress = userEntry.PresentAddress;
                NidNo = userEntry.NidNo;
                JoiningDate = userEntry.JoiningDate;
                Email = userEntry.Email;
                InitialUserName = UserName;
                InitialEmail = Email;
                MobileNumber = userEntry.MobileNumber;
                Address = userEntry.PresentAddress;
                Gender = userEntry.Gender;
                DepartmentId = userEntry.DepartmentId;
                Department = userEntry.Department;
                DesignationId = userEntry.DesignationId;
                Designation = userEntry.Designation;
                CardNo = userEntry.CardNo;
                RoleId = userEntry.RoleId.Value;
                UserRole = userEntry.UserRole;
                SuperVisorId = userEntry.SuperVisorId;
                SuperVisor = userEntry.SuperVisor;
                ImageFile = userEntry.ImageFile;
                UserType = userEntry.UserType;
                UserSignature = userEntry.UserSignature;
                EmployeeType = userEntry.EmployeeType;
                ExpireDate = userEntry.ExpireDate;
                Status = userEntry.Status;
                BranchId = userEntry.BranchId;
                Branch = userEntry.Branch;
                BranchName = userEntry.Branch != null ? userEntry.Branch.Name : BranchName;
            }
        }

        public void RegisterNewUser()
        {
            _userRoleService = new UserRoleService();
            MD5 md5Hash = MD5.Create();
            string password = "12345";
            string ImagePath = "";
            if (ImageFileBase != null)
            {
                var fileNameWithoutExt = Path.GetFileNameWithoutExtension(ImageFileBase.FileName);
                var fileExtension = Path.GetExtension(ImageFileBase.FileName);
                var finalFileName = UserName + "_ProfileImage" + string.Format("{0:yyMMddhhmmss}", DateTime.Now) + fileExtension;
                string savePath = Path.Combine(HttpContext.Current.Server.MapPath("~/Uploads/"), finalFileName);
                ImageFileBase.SaveAs(savePath);
                ImagePath = "/Uploads/" + finalFileName;

            }
            string SignPath = "";
            if (SignatureFileBase != null)
            {
                var fileNameWithoutExt = Path.GetFileNameWithoutExtension(SignatureFileBase.FileName);
                var fileExtension = Path.GetExtension(SignatureFileBase.FileName);
                var finalFileName = UserName + "_SignImage" + string.Format("{0:yyMMddhhmmss}", DateTime.Now) + fileExtension;
                string savePath = Path.Combine(HttpContext.Current.Server.MapPath("~/Uploads/"), finalFileName);
                SignatureFileBase.SaveAs(savePath);
                SignPath = "/Uploads/" + finalFileName;

            }
            int? loggedInUserId = AuthenticatedUser.GetUserFromIdentity().UserId;
            User newUser = new User
            {
                Name = Name,
                UserName = UserName,
                BirthDate = BirthDate,
                ShortName = ShortName,
                FatherName = FatherName,
                MotherName = MotherName,
                SpouseName = SpouseName,
                PermanentAddress = PermanentAddress,
                JoiningDate = JoiningDate,
                NidNo = NidNo,

                Email = Email,
                Password = GetMd5Hash(md5Hash, password),
                MobileNumber = MobileNumber,
                PresentAddress = Address,
                Gender = Gender,
                SupUser = false,
                ImageFile = ImagePath,
                DepartmentId = DepartmentId,
                DesignationId = DesignationId,
                SuperVisorId = SuperVisorId,
                CardNo = CardNo,
                Status = 1,
                CreatedBy = loggedInUserId,
                UserType = UserType,
                UserSignature = SignPath,
                RoleId = RoleId,
                BranchId = BranchContext.GetStampBranchId(BranchId),

            };
            _userService.AddUser(newUser);

        }

        public void EditUser()
        {
            _userRoleService = new UserRoleService();
            string ImagePath = "";
            int? loggedInUserId = AuthenticatedUser.GetUserFromIdentity().UserId;
            User updateUser = new User
            {
                Id = Id,
                Name = Name,
                UserName = UserName,
                ShortName = ShortName,
                BirthDate = BirthDate,
                FatherName = FatherName,
                MotherName = MotherName,
                SpouseName = SpouseName,
                PermanentAddress = PermanentAddress,
                JoiningDate = JoiningDate,
                NidNo = NidNo,
                Email = Email,
                MobileNumber = MobileNumber,
                PresentAddress = Address,
                Gender = Gender,
                DepartmentId = DepartmentId,
                DesignationId = DesignationId,
                SuperVisorId = SuperVisorId,
                CardNo = CardNo,
                RoleId = RoleId,
                UpdatedAt = DateTime.Now,
                UpdatedBy = loggedInUserId,
                UserType = UserType,
                BranchId = BranchContext.IsSuperAdmin() ? BranchId : null
            };
            if (ImageFileBase != null)
            {
                var fileNameWithoutExt = Path.GetFileNameWithoutExtension(ImageFileBase.FileName);
                var fileExtension = Path.GetExtension(ImageFileBase.FileName);
                var finalFileName = UserName + "_ProfileImage" + string.Format("{0:yyMMddhhmmss}", DateTime.Now) + fileExtension;
                string savePath = Path.Combine(HttpContext.Current.Server.MapPath("~/Uploads/"), finalFileName);
                ImageFileBase.SaveAs(savePath);
                updateUser.ImageFile = "/Uploads/" + finalFileName;
            }
            if (SignatureFileBase != null)
            {
                var fileNameWithoutExt = Path.GetFileNameWithoutExtension(SignatureFileBase.FileName);
                var fileExtension = Path.GetExtension(SignatureFileBase.FileName);
                var finalFileName = UserName + "_SignImage" + string.Format("{0:yyMMddhhmmss}", DateTime.Now) + fileExtension;
                string savePath = Path.Combine(HttpContext.Current.Server.MapPath("~/Uploads/"), finalFileName);
                SignatureFileBase.SaveAs(savePath);
                updateUser.UserSignature = "/Uploads/" + finalFileName;
            }

            _userService.EditUser(updateUser);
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

    }

}