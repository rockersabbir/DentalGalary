using System;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Security;
using System.Text;
using DG.Common;
using DG.Web.Models;
using PagedList;
using DG.Entities;
using OfficeOpenXml;
using System.IO;
using OfficeOpenXml.Style;
using System.Drawing;

namespace DG.Web.Controllers
{

    [Authorize]
    public class UserController : Controller
    {
        // GET: Admin/User

        [Roles("Global_SupAdmin,User_Configuration")]
        public ActionResult Index(UserSearchModel model)
        {
            model.UserPagedList = new StaticPagedList<User>(new UserModel().GetAllUsersPagedList(model), model.Page, model.PageSize, model.TotalRecords);
            return View(model);
        }
        #region login logout area
        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {

            if (!User.Identity.IsAuthenticated)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }

        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(UserLoginModel model, string returnUrl = "")
        {
            if (ModelState.IsValid)
            {
                TempData["PasswordAgedMessage"] = "";

                var loginModel = new UserLoginModel();
                // find user by username first
                var user = loginModel.GetUserByUsername(model.UserName);
                if (user != null)
                {
                    MD5 md5Hash = MD5.Create();
                    string hashPassword = GetMd5Hash(md5Hash, model.Password);
                    var validUser = loginModel.GetValidUserByPassword(model.UserName, hashPassword);
                    //var validCredentials = await UserManager.FindAsync(model.UserName, model.Password);
                    //if (loginModel.IsLockedOut(user.Id))
                    //{
                    //    ModelState.AddModelError("", string.Format("Your account has been locked out for {0} minutes due to multiple failed login attempts.", ConfigurationManager.AppSettings["DefaultAccountLockoutTimeSpan"].ToString()));
                    //}
                    //else if (loginModel.GetLockoutEnabled(user.Id) && validUser == null)
                    //{
                    //    loginModel.AccessFailed(user.Id);
                    //    string message;
                    //    if (loginModel.IsLockedOut(user.Id))
                    //    {
                    //        message = string.Format("Your account has been locked out for {0} minutes due to multiple failed login attempts.", ConfigurationManager.AppSettings["DefaultAccountLockoutTimeSpan"].ToString());
                    //    }
                    //    else
                    //    {
                    //        var accessFailedUser =loginModel.GetUserById(user.Id);
                    //        int accessFailedCount = loginModel.GetUserById(user.Id).AccessFailedCount??1;
                    //        int attemptsLeft =loginModel.GetMaxAccesFailedAttempt(user.Id) -accessFailedCount;

                    //        message = string.Format("Invalid password. You have {0} more attempt(s) before your account gets locked out.", attemptsLeft);

                    //    }
                    //    ModelState.AddModelError("", message);
                    //}
                    //else if (validUser == null)
                    //{
                    //    ModelState.AddModelError("", "Invalid credentials. Please try again.");
                    //}

                    if (validUser == null)
                    {
                        ModelState.AddModelError("", "Invalid credentials. Please try again.");
                    }
                    else
                    {

                        //loginModel.ResetAccesFailedCount(validUser.Id);
                        //if (loginModel.IsPasswordValidityExpired(validUser.Id))
                        //{
                        //    TempData["PasswordAgedMessage"] = "It seems your password not changed since more than 45 days! Please Change your password now.";
                        //    return RedirectToAction("ChangePassword", "User", new { userName = user.UserName.ToLower() });
                        //}
                        if (loginModel.IsFirstLogin(validUser))
                        {

                            TempData["PasswordAgedMessage"] = "Please change password at first login.";
                            return RedirectToAction("ChangePassword", "User", new { userName = user.UserName.ToLower() });
                        }

                        var branchPart = validUser.BranchId.HasValue && validUser.BranchId.Value > 0 ? validUser.BranchId.Value.ToString() : "0";
                        FormsAuthentication.SetAuthCookie(validUser.Id + "|" + validUser.UserName.ToUpper() + "|" + validUser.Name + "|" + validUser.ImageFile + "|" + loginModel.GetRolesStringByUserId(validUser.Id) + "|" + branchPart, model.RememberMe);
                        AntiForgeryHelper.ClearAntiForgeryCookie();
                        Session["sessionid"] = System.Web.HttpContext.Current.Session.SessionID;
                        loginModel.SaveLogin(validUser.UserName.ToUpper(), System.Web.HttpContext.Current.Session.SessionID.ToString(), true);

                        if (Url.IsLocalUrl(returnUrl))
                        {
                            return Redirect(returnUrl);
                        }
                        else
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Invalid username or password.");
                }
                ModelState.Remove("Password");
            }
            // If we got this far, something failed, redisplay form


            return View(model);
        }
        [Authorize]
        public ActionResult LogOut()
        {

            FormsAuthentication.SignOut();
            Session.Remove(BranchContext.SessionKey);
            AntiForgeryHelper.ClearAntiForgeryCookie();
            return RedirectToAction("Login", "User");
        }
        #endregion
        #region user register area


        [Roles("Global_SupAdmin,User_Configuration")]
        public ActionResult Register()
        {

            ViewBag.Message = "";
            TempData["RegistrationSuccess"] = "";
            //ViewBag.RoleId = new SelectList(db.Roles.Where(r => r.Status == 1).OrderBy(x => x.RoleName), "RoleId", "RoleName");
            UserRegisterModel registerModel = new UserRegisterModel();

            return View(registerModel);
        }

        // POST: /User/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(UserRegisterModel userRegister)
        {
            ViewBag.Message = "";
            if (ModelState.IsValid)
            {

                userRegister.RegisterNewUser();
                TempData["RegistrationSuccess"] = "New user registration successfully complete! Username and Password sent to user by Email.";

                return RedirectToAction("index");
            }
            else
            {
                ViewBag.Message = "Something went wrong! please try again";
            }
            //ViewBag.RoleId = new SelectList(db.Roles.Where(r => r.RoleId != 1 && r.Status == 1).OrderBy(x => x.RoleName), "RoleId", "RoleName", userRegister.RoleId);
            return View(userRegister);
        }
        #endregion

        #region user edit area

        [Roles("Global_SupAdmin,User_Configuration")]
        public ActionResult Edit(int id)
        {

            ViewBag.Message = "";
            TempData["RegistrationSuccess"] = "";
            UserRegisterModel registerModel = new UserRegisterModel(id);
            if (registerModel.Id <= 0 || !BranchContext.CanAccess(registerModel.BranchId))
            {
                return HttpNotFound();
            }

            return View(registerModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(UserRegisterModel userRegister)
        {
            ViewBag.Message = "";

            userRegister.EditUser();
            TempData["RegistrationSuccess"] = "User update successfully complete!";

            return RedirectToAction("index");
            //ViewBag.RoleId = new SelectList(db.Roles.Where(r => r.RoleId != 1 && r.Status == 1).OrderBy(x => x.RoleName), "RoleId", "RoleName", userRegister.RoleId);

        }
        #endregion
        #region user password change area
        [AllowAnonymous]
        public ActionResult ChangePassword(string userName)
        {
            ViewBag.PasswordAged = "";
            ViewBag.oldPasswordNotMatched = "";
            ViewBag.PasswordHistryAlert = "";
            ChangePsswordViewModel model = new ChangePsswordViewModel();
            if (userName != null)
            {
                model.UserName = userName;
            }
            else
            {
                model.UserName = AuthenticatedUser.GetUserFromIdentity().Username;
            }
            ViewBag.PasswordAged = TempData["PasswordAgedMessage"];
            return View(model);
        }
        // POST: /Account/ChangePassword
        [AllowAnonymous]
        [HttpPost]
        public ActionResult ChangePassword(ChangePsswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                // ChangePassword will throw an exception rather
                // than return false in certain failure scenarios.
                bool changePasswordSucceeded;
                try
                {
                    if (model.NewPassword == model.OldPassword)
                    {
                        changePasswordSucceeded = false;
                    }
                    else
                    {
                        MD5 md5Hash = MD5.Create();
                        string hashOldPassword = GetMd5Hash(md5Hash, model.OldPassword);
                        string hashNewPassword = GetMd5Hash(md5Hash, model.NewPassword);


                        var user = model.GetValidUserByPassword(model.UserName, hashOldPassword);

                        if (user == null)
                        {
                            ViewBag.oldPasswordNotMatched = "Wrong Password!";
                            changePasswordSucceeded = false;
                        }


                        //if (CheckPasswordStrength(user.UserName, user.FullName, model.NewPassword) && hashNewPassword != user.PrevLastPassword && hashNewPassword != user.LastPassword)
                        //{
                        else
                        {
                            model.SaveNewPassword(model.UserName, hashNewPassword);
                            changePasswordSucceeded = true;
                        }
                        //}
                        //else
                        //{
                        //    ViewBag.PasswordHistryAlert = "You can not use previously used password or Password should not be part of Name!";
                        //    changePasswordSucceeded = false;
                        //}
                    }
                }
                catch (Exception)
                {
                    changePasswordSucceeded = false;
                }

                if (changePasswordSucceeded == true)
                {
                    if (!User.Identity.IsAuthenticated)
                    {
                        return RedirectToAction("Login");
                    }
                    else
                    {
                        return RedirectToAction("ChangePasswordSuccess", "User");
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Current password is incorrect or new password is invalid.");
                }
            }
            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ChangePasswordSuccess
        [AllowAnonymous]
        public ActionResult ChangePasswordSuccess()
        {
            return View();
        }
        #endregion
        #region user roles configuration


        [Roles("Global_SupAdmin,Role_Configuration")]
        public ActionResult Roles()
        {
            var roles = new UserRoleModel().GetAllRoles().ToList();
            return View("RoleList", roles);
        }

        [Roles("Global_SupAdmin,Role_Configuration")]
        public ActionResult AddRole()
        {
            var roleModel = new UserRoleModel();
            return View(roleModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddRole(UserRoleModel roleModel)
        {
            try
            {
                roleModel.AddRole();
                TempData["message"] = "Successfully added Role.";
                TempData["alertType"] = "success";
            }

            catch (Exception e)
            {
                TempData["message"] = "Failed to Add Role.";
                TempData["alertType"] = "danger";
                Console.Write(e.Message);
            }

            return RedirectToAction("Roles");
        }

        [Roles("Global_SupAdmin,Role_Configuration")]
        public ActionResult EditRole(int id)
        {

            var role = new UserRoleModel(id);
            if (role == null)
            {
                return HttpNotFound();
            }
            return View(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditRole(UserRoleModel model)
        {
            model.EditRole(model.Id);
            return RedirectToAction("Roles");
        }
        #endregion


        public JsonResult IsUserNameExist(string UserName, string InitialUserName)
        {
            bool isNotExist = new UserModel().IsUserNameExist(UserName, InitialUserName);
            return Json(isNotExist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult IsEmailExist(string Email, string InitialEmail)
        {
            bool isNotExist = new UserModel().IsEmailExist(Email, InitialEmail);
            return Json(isNotExist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult IsRoleNameExist(string RoleName, string InitialRoleName)
        {
            bool isNotExist = new UserRoleModel().IsRoleNameExist(RoleName, InitialRoleName);
            return Json(isNotExist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Details(int id)
        {
            var model = new UserRegisterModel(id);
            return View(model);
        }
        public ActionResult Print(int id)
        {
            var model = new UserRegisterModel(id);
            return View(model);
        }
        public JsonResult Delete(int id)
        {
            new UserModel().Delete(id);
            return Json(new { msg = "Success" });
        }
        public JsonResult Inactive(int id)
        {
            new UserModel().Inactive(id);
            return Json(new { msg = "Success" });
        }
        public JsonResult Active(int id)
        {
            new UserModel().Active(id);
            return Json(new { msg = "Success" });
        }

        #region Export User Excel Report
        public void ExportUserExcelReport()
        {
            var userList = new UserModel().GetAllUser();

            //Initialize excel package
            ExcelPackage excel = new ExcelPackage();
            var workSheet = excel.Workbook.Worksheets.Add("User Report");
            workSheet.TabColor = System.Drawing.Color.Black;
            workSheet.DefaultRowHeight = 12;
            //Header of table  
            int recordIndex = 1;
            int recordIndexStart = recordIndex;
            workSheet.Row(recordIndex).Height = 20;
            workSheet.Row(recordIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            workSheet.Row(recordIndex).Style.Font.Bold = true;
            workSheet.Row(recordIndex).Style.Font.Size = 14;
            workSheet.Cells[recordIndex, 3].Value = ProjectGlobalProperties.ProjectTitle;
            workSheet.Cells[recordIndex, 3, recordIndex, 6].Merge = true;
            recordIndex++;
            workSheet.Row(recordIndex).Height = 20;
            workSheet.Row(recordIndex).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            workSheet.Row(recordIndex).Style.Font.Bold = true;
            workSheet.Row(recordIndex).Style.Font.Size = 14;
            workSheet.Cells[recordIndex, 3].Value = "User Report";
            workSheet.Cells[recordIndex, 3, recordIndex, 6].Merge = true;
            recordIndex++;

            // Table Header Colour //
            recordIndex += 1;
            using (ExcelRange Rng = workSheet.Cells[recordIndex, 1, recordIndex, 15])
            {
                Rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                Rng.Style.Font.Bold = true;
                Rng.Style.Fill.PatternType = ExcelFillStyle.Solid;
                Rng.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                Rng.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                Rng.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                Rng.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                Rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                Rng.Style.WrapText = true;
            }
            // Table Header //
            workSheet.Cells[recordIndex, 1].Value = "SN";
            workSheet.Cells[recordIndex, 2].Value = "Full Name";
            workSheet.Cells[recordIndex, 3].Value = "Short Name";
            workSheet.Cells[recordIndex, 4].Value = "Father Name";
            workSheet.Cells[recordIndex, 5].Value = "Mother Name";
            workSheet.Cells[recordIndex, 6].Value = "Spouse Name";
            workSheet.Cells[recordIndex, 7].Value = "Email";
            workSheet.Cells[recordIndex, 8].Value = "Mobile";
            workSheet.Cells[recordIndex, 9].Value = "Department";
            workSheet.Cells[recordIndex, 10].Value = "Designation";
            workSheet.Cells[recordIndex, 11].Value = "Card No";
            workSheet.Cells[recordIndex, 12].Value = "NID No";
            workSheet.Cells[recordIndex, 13].Value = "User Name";
            workSheet.Cells[recordIndex, 14].Value = "Role";
            workSheet.Cells[recordIndex, 15].Value = "Status";

            // Table Body //
            recordIndex++;
            var rowNo = 1;
            foreach (var item in userList)
            {
                workSheet.Cells[recordIndex, 1].Value = rowNo.ToString();
                workSheet.Cells[recordIndex, 2].Value = item.Name;
                workSheet.Cells[recordIndex, 3].Value = item.ShortName;
                workSheet.Cells[recordIndex, 4].Value = item.FatherName;
                workSheet.Cells[recordIndex, 5].Value = item.MotherName;
                workSheet.Cells[recordIndex, 6].Value = item.SpouseName;
                workSheet.Cells[recordIndex, 7].Value = item.Email;
                workSheet.Cells[recordIndex, 8].Value = item.MobileNumber;
                workSheet.Cells[recordIndex, 9].Value = item.Department != null ? item.Department.ConfigValue : "";
                workSheet.Cells[recordIndex, 10].Value = item.Designation != null ? item.Designation.ConfigValue : "";
                workSheet.Cells[recordIndex, 11].Value = item.CardNo;
                workSheet.Cells[recordIndex, 12].Value = item.NidNo;
                workSheet.Cells[recordIndex, 13].Value = item.UserName;
                workSheet.Cells[recordIndex, 14].Value = item.UserRole.RoleName;
                workSheet.Cells[recordIndex, 15].Value = Enum.GetName(typeof(EnumActiveDactiveStatus), item.Status);

                recordIndex++;
                rowNo++;
            }
            workSheet.Cells[workSheet.Dimension.Address].AutoFitColumns();
            string excelName = "User Report " + DateTime.Now.ToString("dd-MMM-yyyy");
            using (var memoryStream = new MemoryStream())
            {
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment; filename=" + excelName + ".xlsx");
                excel.SaveAs(memoryStream);
                memoryStream.WriteTo(Response.OutputStream);
                Response.Flush();
                Response.End();
            }
        }
        #endregion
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

        public JsonResult CheckValidatePassword(string password, string userName)
        {
            var user = new UserModel().GetUserByUsername(userName);
            var passwordPolicyConfig = new PasswordPolicyConfigModel().GetPasswordPolicyByType(user.UserType);
            bool minLCheck = passwordPolicyConfig.MinLegth > password.ToCharArray().Count() ? false : true;
            int minL = passwordPolicyConfig.MinLegth;
            bool maxLCheck = passwordPolicyConfig.MaxLegth <= password.ToCharArray().Count() ? false : true;
            int maxL = passwordPolicyConfig.MaxLegth;
            bool minNumberCheck = password.ToCharArray().Count(x => Char.IsDigit(x)) >= passwordPolicyConfig.MinNumber ? true : false;
            int? minNumber = passwordPolicyConfig.MinNumber;
            bool minLCharCheck = password.ToCharArray().Count(x => Char.IsLower(x)) >= passwordPolicyConfig.MinLowerCase ? true : false;
            int? minLChar = passwordPolicyConfig.MinLowerCase;
            bool minUCharCheck = password.ToCharArray().Count(x => Char.IsUpper(x)) >= passwordPolicyConfig.MinUpperCase ? true : false;
            int? minUChar = passwordPolicyConfig.MinUpperCase;
            bool minSCharCheck = password.ToCharArray().Count(x => !Char.IsLetterOrDigit(x)) >= passwordPolicyConfig.MinSpecialChar ? true : false;
            int? minSChar = passwordPolicyConfig.MinSpecialChar;
            return Json(new
            {
                minLCheck = minLCheck,
                minL = minL,
                maxLCheck = maxLCheck,
                maxL = maxL,
                minNumberCheck = minNumberCheck,
                minNumber = minNumber,
                minLCharCheck = minLCharCheck,
                minLChar = minLChar,
                minUCharCheck = minUCharCheck,
                minUChar = minUChar,
                minSCharCheck = minSCharCheck,
                minSChar = minSChar

            });
        }

        public JsonResult ResetPassword(int id)
        {
            string str = "";
            try
            {
                new UserModel().ResetPassword(id);
                str = "Password Reset Successful";
            }
            catch (Exception r)
            {
                str = r.Message;
            }
            return Json(new { msg = str });
        }
    }
}