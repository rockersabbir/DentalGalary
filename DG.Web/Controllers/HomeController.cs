using System.Web.Mvc;
using DG.Web.Models;

namespace DG.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View(DashboardModel.Load());
        }
    }
}
