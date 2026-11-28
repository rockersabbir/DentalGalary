using DG.Web.Models;
using System.Web.Mvc;
using DG.Common;
namespace DG.Web.Controllers
{
    [Authorize]
    
    public class PasswordPolicyConfigController : Controller
    {
        [Roles("Global_SupAdmin,Others_Configuration")]
        public ActionResult Index()
        {
            return View(new PasswordPolicyConfigModel().GetAll());
        }

        public ActionResult Edit()
        {
            return View(new PasswordPolicyConfigModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PasswordPolicyConfigModel model)
        {
            if (ModelState.IsValid)
            {
                model.Edit();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        public ActionResult PasswordEncrypt()
        {
            return View();
        }

        public JsonResult PasswordEncryptJson(string password)
        {
            return Json(new { EncryptPassword = password.Encrypt() });
        }
    }
}