using System.Linq;
using System.Web.Mvc;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Index()
        {
            var list = new ExpenseModel().GetList()
                .Select(x => new ExpenseModel
                {
                    Id = x.Id,
                    ExpenseCategoryId = x.ExpenseCategoryId,
                    ExpenseCategory = x.ExpenseCategory,
                    BranchId = x.BranchId,
                    Branch = x.Branch,
                    ExpenseDate = x.ExpenseDate,
                    Amount = x.Amount,
                    Remarks = x.Remarks
                });
            return View(list);
        }

        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Add()
        {
            return View(new ExpenseModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Add(ExpenseModel model)
        {
            if (ModelState.IsValid)
            {
                model.Add();
                return RedirectToAction("Index");
            }
            model.CategorySelectLists = new ExpenseModel().CategorySelectLists;
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Edit(int id)
        {
            var model = new ExpenseModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Edit(ExpenseModel model)
        {
            if (ModelState.IsValid)
            {
                model.Edit();
                return RedirectToAction("Index");
            }
            model.CategorySelectLists = new ExpenseModel().CategorySelectLists;
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Delete(int id)
        {
            var existing = new ExpenseModel(id);
            if (existing.Id > 0 && BranchContext.CanAccess(existing.BranchId))
            {
                existing.Delete(id);
            }
            return Json(new { msg = "success" });
        }
    }
}
