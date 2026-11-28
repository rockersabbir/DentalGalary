using System.Web;
using System.Web.Optimization;

namespace DG.Web
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            //style=================
            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/site.css",
                      "~/Content/dental-theme.css"));

            bundles.Add(new StyleBundle("~/Content/bootstrap").Include(
                      "~/Plugins/bootstrap/dist/css/bootstrap.min.css"));
            bundles.Add(new StyleBundle("~/Content/font-awesome").Include(
                   "~/Content/font-awesome.min.css"));
            bundles.Add(new StyleBundle("~/Content/ionicons").Include(
                      "~/Plugins/Ionicons/css/ionicons.min.css"));
            bundles.Add(new StyleBundle("~/Content/jquery-jvectormap").Include(
                      "~/Plugins/jvectormap/jquery-jvectormap-1.2.2.css"));
            bundles.Add(new StyleBundle("~/Content/_all-skins").Include(
                 "~/Content/skins/_all-skins.min.css"));
            bundles.Add(new StyleBundle("~/Content/AdminLTE").Include(
            "~/Content/AdminLTE.min.css"));
            bundles.Add(new StyleBundle("~/Content/bootstrap-daterangepicker").Include(
          "~/Plugins/bootstrap-daterangepicker/daterangepicker.css"));
            bundles.Add(new StyleBundle("~/Content/bootstrap-datepicker").Include(
         "~/Plugins/bootstrap-datepicker/dist/css/bootstrap-datepicker.min.css"));
            bundles.Add(new StyleBundle("~/Content/bootstrap-timepicker").Include(
      "~/Plugins/bootstrap-timepicker/bootstrap-timepicker.css"));
            bundles.Add(new StyleBundle("~/Content/jquery-confirm").Include(
    "~/Plugins/JqueryConfirm/jquery-confirm.min.css"));
            bundles.Add(new StyleBundle("~/Content/Select2").Include(
        "~/Plugins/select2/dist/css/select2.min.css"));
            //scripts=======
            bundles.Add(new ScriptBundle("~/bundles/theme-jquery").Include(
               "~/Plugins/jquery/dist/jquery.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
               "~/Plugins/bootstrap/dist/js/bootstrap.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/fastclick").Include(
              "~/Plugins/fastclick/lib/fastclick.js"));
            bundles.Add(new ScriptBundle("~/bundles/select2").Include(
            "~/Plugins/select2/dist/js/select2.full.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/adminlte").Include(
            "~/Scripts/adminlte.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/jquery-sparkline").Include(
            "~/Plugins/jquery-sparkline/dist/jquery.sparkline.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/jquery-jvectormap").Include(
            "~/Plugins/jvectormap/jquery-jvectormap-1.2.2.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/jquery-jvectormap-world").Include(
       "~/Plugins/jvectormap/jquery-jvectormap-world-mill-en.js"));
            bundles.Add(new ScriptBundle("~/bundles/jquery-slimscroll").Include(
  "~/Plugins/jquery-slimscroll/jquery.slimscroll.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/chart-js").Include(
  "~/Plugins/Chart.js/Chart.js"));
            bundles.Add(new ScriptBundle("~/bundles/dashboard2").Include(
  "~/Scripts/dashboard2.js"));
            bundles.Add(new ScriptBundle("~/bundles/demo").Include(
  "~/Scripts/demo.js"));
            bundles.Add(new ScriptBundle("~/bundles/moment").Include(
            "~/Plugins/moment/min/moment.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/daterangepicker").Include(
             "~/Plugins/bootstrap-daterangepicker/daterangepicker.js"));
            bundles.Add(new ScriptBundle("~/bundles/bootstrap-datepicker").Include(
           "~/Plugins/bootstrap-datepicker/dist/js/bootstrap-datepicker.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/bootstrap-timepicker").Include(
          "~/Plugins/bootstrap-timepicker/bootstrap-timepicker.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/jquery-confirm").Include(
        "~/Plugins/JqueryConfirm/jquery-confirm.min.js"));
            bundles.Add(new ScriptBundle("~/bundles/Select2").Include(
      "~/Plugins/select2/dist/js/select2.full.js"));
            //project js==============
            bundles.Add(new ScriptBundle("~/bundles/AjaxCall").Include(
  "~/Scripts/AjaxCall.js"));
            bundles.Add(new ScriptBundle("~/bundles/common").Include(
 "~/Scripts/Common.js"));
            bundles.Add(new ScriptBundle("~/bundles/DentalPatientOperation").Include(
            "~/Scripts/dentalPatientOperation.js"));


            //ck Editor
            bundles.Add(new ScriptBundle("~/bundles/CkEditor").Include(
 "~/Scripts/ckEditor/adapters/jquery.js",
 "~/Scripts/ckEditor/ckeditor.js"));

            //--------------Jquery Confirm------------------
            bundles.Add(new StyleBundle("~/Content/jquery-confirm").Include("~/Content/jquery-confirm.min.css"));
            bundles.Add(new ScriptBundle("~/bundles/jquery-confirm").Include("~/Scripts/jquery-confirm.min.js"));

            // Barcode //
            bundles.Add(new ScriptBundle("~/bundles/barcode").Include("~/Scripts/BarcodeJs.all.min.js"));

            // Spark Pie Chart //
            bundles.Add(new ScriptBundle("~/bundles/sparkline").Include("~/Plugins/jquery-sparkline/dist/jquery.sparkline.js"));
        }
    }
}
