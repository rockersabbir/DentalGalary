using DG.Web.Models;
using System.Web.Mvc;

namespace DG.Web.Controllers
{
    [Authorize]
  
    public class CompanyController : Controller
    {
        // GET: Company
        //public ActionResult Index()
        //{
        //    return View((new CompanyModel().GetAllCompanies() ));
        //}
        [Roles("Global_SupAdmin,Others_Configuration")]
        public ActionResult Details()
        {
            return View((new CompanyModel().GetCompanies()));
        }
        [Roles("Global_SupAdmin,Others_Configuration")]
        public ActionResult Edit(int id)
        {
            return View((new CompanyModel(id)));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CompanyModel CompanyModel)
        {
            if (ModelState.IsValid)
            {
                CompanyModel.EditCompany();
                return RedirectToAction("Details");
            }
            return View(CompanyModel);
        }
    }
}