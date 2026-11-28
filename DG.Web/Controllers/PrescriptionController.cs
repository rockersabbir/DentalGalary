using System.Linq;
using System.Web.Mvc;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class PrescriptionController : Controller
    {
        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Index(int? patientId)
        {
            var list = new PrescriptionModel().GetList(patientId)
                .Select(x => new PrescriptionModel
                {
                    Id = x.Id,
                    SerialNumber = x.SerialNumber,
                    PatientId = x.PatientId,
                    Patient = x.Patient,
                    BranchId = x.BranchId,
                    Branch = x.Branch,
                    PrescriptionDate = x.PrescriptionDate,
                    MedicineCollection = x.MedicineCollection
                });
            ViewBag.PatientId = patientId;
            return View(list);
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Add(int? patientId, int? operationId)
        {
            var model = new PrescriptionModel();
            if (patientId.HasValue && patientId.Value > 0)
            {
                model.PatientId = patientId.Value;
            }
            if (operationId.HasValue && operationId.Value > 0)
            {
                model.DentalPatientOperationId = operationId.Value;
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Add(PrescriptionModel model)
        {
            var medicineError = model.ValidateMedicines();
            if (!string.IsNullOrEmpty(medicineError))
            {
                ModelState.AddModelError("", medicineError);
            }
            if (ModelState.IsValid)
            {
                var id = model.Add();
                return RedirectToAction("Print", new { id });
            }
            return View(Reload(model));
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Edit(int id)
        {
            var model = new PrescriptionModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Edit(PrescriptionModel model)
        {
            var medicineError = model.ValidateMedicines();
            if (!string.IsNullOrEmpty(medicineError))
            {
                ModelState.AddModelError("", medicineError);
            }
            if (ModelState.IsValid)
            {
                model.Edit();
                return RedirectToAction("Print", new { id = model.Id });
            }
            return View(Reload(model));
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Details(int id)
        {
            var model = new PrescriptionModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Print(int id)
        {
            var model = new PrescriptionModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Patient_Operation")]
        public ActionResult Delete(int id)
        {
            var existing = new PrescriptionModel(id);
            if (existing.Id > 0 && BranchContext.CanAccess(existing.BranchId))
            {
                existing.Delete(id);
            }
            return Json(new { msg = "success" });
        }

        private static PrescriptionModel Reload(PrescriptionModel posted)
        {
            var fresh = new PrescriptionModel();
            fresh.Id = posted.Id;
            fresh.PatientId = posted.PatientId;
            fresh.DentalPatientOperationId = posted.DentalPatientOperationId;
            fresh.PrescriptionDate = posted.PrescriptionDate;
            fresh.Notes = posted.Notes;
            fresh.BranchId = posted.BranchId;
            if (posted.MedicineList != null && posted.MedicineList.Any())
            {
                fresh.MedicineList = posted.MedicineList;
            }
            if (posted.AdviceOptions != null && fresh.AdviceOptions != null)
            {
                foreach (var option in fresh.AdviceOptions)
                {
                    var match = posted.AdviceOptions.FirstOrDefault(x => x.AdviceConfigurationId == option.AdviceConfigurationId);
                    if (match != null)
                    {
                        option.Selected = match.Selected;
                    }
                }
            }
            return fresh;
        }
    }
}
