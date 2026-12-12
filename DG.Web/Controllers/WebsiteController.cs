using System.Web.Mvc;
using DG.Services;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [AllowAnonymous]
    public class WebsiteController : Controller
    {
        public ActionResult Index()
        {
            return View(WebsiteModel.Load());
        }

        public ActionResult About()
        {
            return View(WebsiteModel.Load());
        }

        public ActionResult Services()
        {
            return View(WebsiteModel.Load());
        }

        public ActionResult Contact()
        {
            return View(WebsiteModel.Load());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact([Bind(Prefix = "Inquiry")] WebsiteInquiryModel inquiry)
        {
            if (inquiry == null || !ModelState.IsValid)
            {
                return View(WebsiteModel.Load(inquiry));
            }

            new WebsiteInquiryService().Add(inquiry.Name, inquiry.Phone, inquiry.Email, inquiry.PreferredDate, inquiry.Message);
            TempData["InquirySent"] = true;
            return RedirectToAction("Contact");
        }

        [Authorize]
        [Roles("Global_SupAdmin,Dental_Configuration,Dental_Patient_Operation")]
        public ActionResult Inquiries()
        {
            var rows = new WebsiteInquiryService().GetRecent();
            return View(rows);
        }
    }
}
