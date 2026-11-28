using System.Linq;
using System.Web.Mvc;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class PatientSyndromeConfigurationController : Controller
    {
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Index()
        {
            var models = new PatientSyndromeConfigurationModel().GetAllConfigurations()
                .Select(c => new PatientSyndromeConfigurationModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    DisplayOrder = c.DisplayOrder,
                    IsQuestionType = c.IsQuestionType,
                    IsActive = c.IsActive
                });
            return View(models);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Add()
        {
            return View(new PatientSyndromeConfigurationModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Add(PatientSyndromeConfigurationModel model)
        {
            if (ModelState.IsValid)
            {
                model.AddConfiguration();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Edit(int id)
        {
            var model = new PatientSyndromeConfigurationModel(id);
            if (!(model.Id > 0))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Edit(PatientSyndromeConfigurationModel model)
        {
            if (ModelState.IsValid)
            {
                model.EditConfiguration();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Delete(int id)
        {
            new PatientSyndromeConfigurationModel().DeleteConfiguration(id);
            return Json(new { msg = "success" });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                new PatientSyndromeConfigurationModel().Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
