using System.Linq;
using System.Web.Mvc;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class MedicineConfigurationController : Controller
    {
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Index()
        {
            var models = new MedicineConfigurationModel().GetAll()
                .Select(c => new MedicineConfigurationModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Strength = c.Strength,
                    DisplayOrder = c.DisplayOrder,
                    IsActive = c.IsActive
                });
            return View(models);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Add()
        {
            return View(new MedicineConfigurationModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Add(MedicineConfigurationModel model)
        {
            if (ModelState.IsValid)
            {
                model.Add();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Edit(int id)
        {
            var model = new MedicineConfigurationModel(id);
            if (!(model.Id > 0))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Edit(MedicineConfigurationModel model)
        {
            if (ModelState.IsValid)
            {
                model.Edit();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Delete(int id)
        {
            new MedicineConfigurationModel().Delete(id);
            return Json(new { msg = "success" });
        }
    }
}
