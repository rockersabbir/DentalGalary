using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace DG.Web
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                "Users",
                "Users",
                new { controller = "User", action = "Index" });
            routes.MapRoute(
                "Roles",
                "Roles",
                new { controller = "User", action = "Roles" });
            routes.MapRoute(
                "Login",
                "Login",
                new { controller = "User", action = "Login" });
            routes.MapRoute(
                "Logout",
                "Logout",
                new { controller = "User", action = "LogOut" });
            routes.MapRoute(
                "Patients",
                "Patients",
                new { controller = "Patient", action = "Index" });
            routes.MapRoute(
                "PatientSyndromeConfigurations",
                "PatientSyndromeConfigurations",
                new { controller = "PatientSyndromeConfiguration", action = "Index" });
            routes.MapRoute(
                "DentalPatientOperations",
                "DentalPatientOperations",
                new { controller = "DentalPatientOperation", action = "Index" });

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Website", action = "Index", id = UrlParameter.Optional });
        }
    }
}
