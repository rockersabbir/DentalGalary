using System.Linq;
using System.Web.Mvc;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class PatientController : Controller
    {
        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Index(string sName, string sContactNumber)
        {
            ViewBag.SName = sName;
            ViewBag.SContactNumber = sContactNumber;
            var models = new PatientModel().SearchPatients(sName, sContactNumber)
                .Select(p => new PatientModel
                {
                    Id = p.Id,
                    PatientCode = p.PatientCode,
                    Name = p.Name,
                    Age = p.Age,
                    Gender = p.Gender,
                    ContactNumber = p.ContactNumber,
                    Address = p.Address,
                    Occupation = p.Occupation,
                    BranchId = p.BranchId,
                    Branch = p.Branch,
                    IsActive = p.IsActive
                });
            return View(models);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Add()
        {
            return View(new PatientModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Add(PatientModel patientModel)
        {
            if (ModelState.IsValid)
            {
                patientModel.AddPatient();
                return RedirectToAction("Index");
            }
            return View(patientModel);
        }

        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Details(int id)
        {
            var model = new PatientModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Edit(int id)
        {
            var model = new PatientModel(id);
            if (!(model.Id > 0) || !BranchContext.CanAccess(model.BranchId))
            {
                return HttpNotFound();
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Edit(PatientModel patientModel)
        {
            if (ModelState.IsValid)
            {
                patientModel.EditPatient();
                return RedirectToAction("Index");
            }
            return View(patientModel);
        }

        [Roles("Global_SupAdmin,Dental_Configuration")]
        public ActionResult Delete(int id)
        {
            new PatientModel().DeletePatient(id);
            return Json(new { msg = "success" });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                new PatientModel().Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
