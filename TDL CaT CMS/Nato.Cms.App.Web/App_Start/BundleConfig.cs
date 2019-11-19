using System.Web.Optimization;
using Nato.Cms.App.Web.App_Start;
using Nato.Cms.App.Web.Helpers;

namespace Nato.Cms.App.Web
{
    /// <summary>
    /// Bundle management.
    /// </summary>
    public class BundleConfig
    {
        /// <summary>
        /// Registers bundles.
        /// </summary>
        /// <remarks>
        /// For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        /// </remarks>
        /// <param name="bundles">Bundle collection to add to.</param>
        public static void RegisterBundles(BundleCollection bundles)
        {
#if (DEBUG == false)
            // Enable bundle optimizations in release mode.
            BundleTable.EnableOptimizations = true;
#endif

            bundles.Add(
                new ScriptBundle("~/bundles/jquery").Include(
                    "~/Scripts/jquery-{version}.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/jquery-ui").Include(
                    "~/Scripts/jquery-ui-1.12.1/jquery-ui.js"));
            bundles.Add(
                new StyleBundle("~/Content/jquery-ui").IncludeWithCssRewriteUrlTransform(
                    "~/Scripts/jquery-ui-1.12.1/jquery-ui.css"));

            bundles.Add(
                new ScriptBundle("~/bundles/jqueryval").Include(
                    "~/Scripts/jquery.validate.*",
                    "~/Scripts/jquery.validateSetDateFormat.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/jqueryajax").Include(
                    "~/Scripts/jquery.unobtrusive-ajax*"));

            bundles.Add(
                new ScriptBundle("~/bundles/wbbiefixes").Include(
                    "~/Content/wysibb/theme/default/wbbie8fixes.css"));

            bundles.Add(
                new ScriptBundle("~/bundles/dgwm").Include(
                    "~/Scripts/Dgwm/review-action-sorter.js"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(
                new ScriptBundle("~/bundles/modernizr").Include(
                    "~/Scripts/modernizr-*"));

            bundles.Add(
                new ScriptBundle("~/bundles/bootstrap").Include(
                    "~/Scripts/bootstrap.js"));
            bundles.Add(
                new StyleBundle("~/Content/bootstrap").IncludeWithCssRewriteUrlTransform(
                    "~/Content/bootstrap.css"));

            bundles.Add(
                new StyleBundle("~/Content/css").IncludeWithCssRewriteUrlTransform(
                    "~/Content/site.css",
                    "~/Content/notifications.css",
                    "~/Content/Navbar.css",
                    "~/Content/MeetingDocument.css"));

            bundles.Add(
                new ScriptBundle("~/bundles/formatter").Include(
                    "~/Scripts/firstopinion-formatter.js-51c068b/dist/jquery.formatter.js"));

            bundles.Add(
                new StyleBundle("~/Content/DataTables-Bootstrap").IncludeWithCssRewriteUrlTransform(
                    "~/Content/DataTables/css/dataTables.bootstrap.css",
                    "~/Content/DataTables/css/buttons.bootstrap.css",
                    "~/Content/DataTables/css/fixedColumns.bootstrap.css"));
            bundles.Add(
                new ScriptBundle("~/bundles/DataTables-Generic").Include(
                    "~/Scripts/moment.min.js",
                    "~/Scripts/DataTables/jquery.dataTables.min.js",
                    "~/Scripts/DataTables/dataTables.bootstrap.js",
                    "~/Scripts/DataTables/dataTables.fixedColumns.js",
                    "~/Scripts/DataTables/dataTables.buttons.js",
                    "~/Scripts/DataTables/buttons.html5.js",
                    "~/Scripts/DataTables/buttons.bootstrap.js",
                    "~/Scripts/DataTables-Plugins/sorting/datetime-moment.js",
                    "~/Scripts/DataTable-GenericInit.js"));
            bundles.Add(
                new ScriptBundle("~/bundles/DataTables-Basic").Include(
                    "~/Scripts/moment.min.js",
                    "~/Scripts/DataTables/jquery.dataTables.min.js",
                    "~/Scripts/DataTables/dataTables.bootstrap.js",
                    "~/Scripts/DataTables/dataTables.fixedColumns.js",
                    "~/Scripts/DataTables/dataTables.buttons.js",
                    "~/Scripts/DataTables/buttons.html5.js",
                    "~/Scripts/DataTables/buttons.bootstrap.js",
                    "~/Scripts/DataTables-Plugins/sorting/datetime-moment.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/ltIE9helpers").Include(
                    "~/Scripts/html5shiv.js",
                    "~/Scripts/respond.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/helpers").Include(
                    "~/Scripts/Helpers/*.js"));

            var bootStrapToggleBundle =
                new Bundle("~/Content/bootstraptoggle").Include("~/Content/less/bootstrap-toggle.less");
            bootStrapToggleBundle.Transforms.Add(new LessTransform());
            bootStrapToggleBundle.Transforms.Add(new CssMinify());
            bundles.Add(bootStrapToggleBundle);

            bundles.Add(
                new ScriptBundle("~/bundles/bootstraptoggle")
                    .Include("~/Scripts/bootstrap-toggle.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/editors").Include(
                    "~/Scripts/Editors/*.js"));

            bundles.Add(
                new StyleBundle("~/Content/font-awesome")
                    .IncludeWithCssRewriteUrlTransform("~/Content/font-awesome.css"));

            bundles.Add(
                new ScriptBundle("~/bundles/dateTimePicker").Include(
                    "~/Scripts/moment.js",
                    "~/Scripts/bootstrap-datetimepicker.js"));
            bundles.Add(
                new StyleBundle("~/Content/dateTimePicker").IncludeWithCssRewriteUrlTransform(
                    "~/Content/bootstrap-datetimepicker.css"));

            bundles.Add(
                new ScriptBundle("~/bundles/sprintfjs")
                .Include("~/Scripts/sprintf.js-1.0.3/src/sprintf.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/UserDetailsFormHandlers")
                .Include("~/Scripts/UserDetailsFormHandlers/*.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/es5-shim")
                .Include("~/Scripts/es5-shim-4.5.8/es5-shim.js")
                .Include("~/Scripts/es5-shim-4.5.8/es5-sham.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/downloadpromptjs")
                .Include("~/Scripts/bootbox.min.js", "~/Scripts/DownloadPrompt.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/Notifications")
                .Include("~/Scripts/NotificationManager.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/AjaxModal").Include(
                    "~/Scripts/AjaxModal.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/AjaxPanel").Include(
                    "~/Scripts/AjaxPanel.js"));

            bundles.Add(
                new StyleBundle("~/bundles/CalendarStyles").IncludeWithCssRewriteUrlTransform(
                    "~/Content/Calendar/calendar-events.css",
                    "~/Scripts/FullCalendar/fullcalendar.min.css",
                    "~/Scripts/FullCalendar/lib/cupertino/jquery-ui.min.css"));

            bundles.Add(
                new ScriptBundle("~/bundles/ChangeProposalDetails").Include(
                    "~/Scripts/Documents/change-proposal-details.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/Calendar").Include(
                    "~/Scripts/FullCalendar/fullcalendar.min.js",
                    "~/Scripts/NatoCalendar/natoCalendar.js"));

            bundles.Add(
                new StyleBundle("~/bundles/PeoplePicker").IncludeWithCssRewriteUrlTransform(
                    "~/Content/PeoplePicker/people-picker.css"));

            bundles.Add(
                new ScriptBundle("~/bundles/DocumentGeneration").Include(
                    "~/Scripts/DocumentGeneration/document-generation-index.js",
                    "~/Scripts/DocumentGeneration/document-generation-helpers.js"));

            bundles.Add(new ScriptBundle("~/bundles/MeetingDocumentAssociation/PaperAssociation").Include(
                "~/Scripts/MeetingDocumentAssociation/paper-association.js"));

            bundles.Add(
                new StyleBundle("~/bundles/MeetingAttendanceList").IncludeWithCssRewriteUrlTransform(
                    "~/Content/AttendanceList/attendance-list.css"));

            bundles.Add(
                new ScriptBundle("~/bundles/AjaxForm").Include(
                    "~/Scripts/ajax-form.js"));

            bundles.Add(
                new StyleBundle("~/Content/themes/default/jsTree").IncludeWithCssRewriteUrlTransform(
                    "~/Content/themes/default/style.css"));
            bundles.Add(
                new ScriptBundle("~/bundles/jsTree").Include(
                    "~/Scripts/jstree.js"));

            bundles.Add(
                new StyleBundle("~/Content/bootstrap-multiselect").IncludeWithCssRewriteUrlTransform(
                    "~/node_modules/bootstrap-multiselect/dist/css/bootstrap-multiselect.css"));
            bundles.Add(
                new ScriptBundle("~/bundles/bootstrap-multiselect").Include(
                    "~/node_modules/bootstrap-multiselect/dist/js/bootstrap-multiselect.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/multiSelectDatabase").Include(
                    "~/Scripts/DataTables-Plugins/selecting/multiSelectDatatable.js"));

            bundles.Add(
                new ScriptBundle("~/bundles/complexSearchTypeAheadEditor").Include(
                    "~/Scripts/Editors/ComplexSearchTypeAheadEditor.js"));

        }
    }
}
