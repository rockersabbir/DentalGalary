using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using DG.Services;

namespace DG.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            DatabaseStartup.ApplyMigrations();
        }

        protected void Application_BeginRequest()
        {
            if (string.Equals(Request.HttpMethod, "OPTIONS", StringComparison.OrdinalIgnoreCase))
            {
                Response.StatusCode = 200;
                Response.SuppressContent = true;
                CompleteRequest();
            }
        }
    }
    public static class ProjectGlobalProperties
    {
        public const string ProjectTitle = "Dental Clinic";
        public static string LogoPath = "~/Content/images/Siemens-logo-ingenuity.png"; //sbl
        public static string LogoPathFevicon = "~/Content/Images/siemens-icon.png";
        public const string ProjectDescription = "Code Creation";
        public const string CopyRightName = "Code Creation";
        public const string DeveloperName = "Code Creation";
        public const string DeveloperWebsite = "";
        public static int DeploymentYear = DateTime.Now.Year;
        public static string AppVersion = "1.1";
        public static string AppLastUpdate = "12-09-2018";

    }
}
