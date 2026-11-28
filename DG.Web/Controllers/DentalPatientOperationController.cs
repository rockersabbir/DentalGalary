using System.Web.Mvc;
using PagedList;
using DG.Entities;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class DentalPatientOperationController : Controller
    {
        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Index(DentalPatientOperationSearchModel model)
        {
            var operationModel = new DentalPatientOperationModel();
            model.PatientSelectLists = operationModel.PatientSelectLists;
            model.DentalPatientOperationPagedList = new StaticPagedList<DentalPatientOperation>(
                operationModel.GetDentalPatientOperationPagedList(model),
                model.Page, model.PageSize, model.TotalRecords);
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Add()
        {
            return View(new DentalPatientOperationModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Add(DentalPatientOperationModel model)
        {
            var itemError = model.ValidateItems();
            if (!string.IsNullOrEmpty(itemError))
            {
                ModelState.AddModelError("", itemError);
            }
            if (ModelState.IsValid)
            {
                var id = model.AddDentalPatientOperation();
                var warning = model.SaveUploadedFiles(id, Request.Files);
                if (!string.IsNullOrEmpty(warning))
                {
                    TempData["AttachmentWarning"] = warning;
                }
                return RedirectToAction("Details", new { id });
            }
            return View(new DentalPatientOperationModel
            {
                PatientId = model.PatientId,
                OperationDate = model.OperationDate,
                ChiefComplaint = model.ChiefComplaint,
                Investigation = model.Investigation,
                Diagnosis = model.Diagnosis,
                Treatment = model.Treatment,
                SyndromeResponseList = model.SyndromeResponseList,
                ItemList = model.ItemList
            });
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Details(int id)
        {
            var model = new DentalPatientOperationModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Edit(int id)
        {
            var model = new DentalPatientOperationModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Edit(DentalPatientOperationModel model)
        {
            var itemError = model.ValidateItems();
            if (!string.IsNullOrEmpty(itemError))
            {
                ModelState.AddModelError("", itemError);
            }
            if (ModelState.IsValid)
            {
                model.EditDentalPatientOperation();
                var warning = model.SaveUploadedFiles(model.Id, Request.Files);
                if (!string.IsNullOrEmpty(warning))
                {
                    TempData["AttachmentWarning"] = warning;
                }
                return RedirectToAction("Details", new { id = model.Id });
            }
            var reload = new DentalPatientOperationModel(model.Id)
            {
                PatientId = model.PatientId,
                OperationDate = model.OperationDate,
                ChiefComplaint = model.ChiefComplaint,
                Investigation = model.Investigation,
                Diagnosis = model.Diagnosis,
                Treatment = model.Treatment,
                SyndromeResponseList = model.SyndromeResponseList,
                ItemList = model.ItemList
            };
            return View(reload);
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Delete(int id)
        {
            new DentalPatientOperationModel().DeleteDentalPatientOperation(id);
            return Json(new { meg = "success" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult DeleteAttachment(int id)
        {
            var error = new DentalPatientOperationModel().DeleteAttachment(id);
            if (!string.IsNullOrEmpty(error))
            {
                return Json(new { success = false, message = error });
            }
            return Json(new { success = true, message = "Deleted" });
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Print(int id)
        {
            var model = new DentalPatientOperationModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                new DentalPatientOperationModel().Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
