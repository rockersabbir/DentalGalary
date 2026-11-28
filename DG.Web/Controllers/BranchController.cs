using System.Web.Mvc;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class BranchController : Controller
    {
        [Roles("Global_SupAdmin")]
        public ActionResult Select(int? id, string returnUrl)
        {
            Session[BranchContext.SessionKey] = id.HasValue && id.Value > 0 ? id.Value : 0;
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [Roles("Global_SupAdmin")]
        public ActionResult Index()
        {
            return View(new BranchModel().GetAll());
        }

        [Roles("Global_SupAdmin")]
        public ActionResult Add()
        {
            return View(new BranchModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin")]
        public ActionResult Add(BranchModel model)
        {
            if (ModelState.IsValid)
            {
                model.Add();
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [Roles("Global_SupAdmin")]
        public ActionResult Edit(int id)
        {
            var model = new BranchModel(id);
            if (!(model.Id > 0))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin")]
        public ActionResult Edit(BranchModel model)
        {
            if (ModelState.IsValid)
            {
                model.Edit();
                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}
