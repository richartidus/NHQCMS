using System.Web;
using System.Web.Optimization;

namespace Nato.Cms.App.Web
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jquery-ui").Include(
                "~/Scripts/jquery-ui-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                "~/Scripts/bootstrap.js"));

            bundles.Add(new ScriptBundle("~/bundles/spcontext").Include(
                "~/Scripts/spcontext.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                "~/Content/bootstrap.css",
                "~/Content/site.css"));

            bundles.Add(new StyleBundle("~/Content/jquery-ui").Include(
                "~/Content/themes/base/datepicker.css",
                "~/Content/themes/base/all.css"));

            bundles.Add(new ScriptBundle("~/bundles/formatter").Include(
                "~/Scripts/firstopinion-formatter.js-51c068b/dist/jquery.formatter.js"));

            bundles.Add(new StyleBundle("~/Content/DataTables").Include(
                "~/Content/DataTables-1.10.4/css/dataTables.bootstrap.css"));
            bundles.Add(new ScriptBundle("~/bundles/DataTables-Generic").Include(
                "~/Scripts/moment.min.js",
                "~/Scripts/DataTables-1.10.4/jquery.dataTables.min.js",
                "~/Scripts/DataTables-1.10.4/dataTables.bootstrap.js",
                "~/Scripts/DataTables-Plugins/sorting/datetime-moment.js",
                "~/Scripts/DataTable-GenericInit.js"));

            bundles.Add(new ScriptBundle("~/bundles/ltIE9helpers").Include(
                "~/Scripts/html5shiv.js",
                "~/Scripts/respond.js"));
        }
    }
}
