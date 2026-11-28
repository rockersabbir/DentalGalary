using System.Linq;
using System.Web.Mvc;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class ExpenseCategoryController : Controller
    {
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Index()
        {
            var models = new ExpenseCategoryModel().GetAll()
                .Select(c => new ExpenseCategoryModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    DisplayOrder = c.DisplayOrder,
                    IsActive = c.IsActive
                });
            return View(models);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Add()
        {
            return View(new ExpenseCategoryModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Add(ExpenseCategoryModel model)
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
            var model = new ExpenseCategoryModel(id);
            if (!(model.Id > 0))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Edit(ExpenseCategoryModel model)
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
            new ExpenseCategoryModel().Delete(id);
            return Json(new { msg = "success" });
        }
    }
}
