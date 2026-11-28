using System.Web.Mvc;

namespace DG.Web.Controllers
{
    public class ErrorHandlerController : Controller
    {
        // GET: ErrorHandler
        public ActionResult UnAuthenticError()
        {
            return View();
        }
    }
}