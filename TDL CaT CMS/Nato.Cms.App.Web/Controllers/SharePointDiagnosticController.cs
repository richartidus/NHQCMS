using System;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
    public class SharePointDiagnosticController : CmsController
    {
        public SharePointDiagnosticController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        public ActionResult Index()
        {
            return View();
        }

        public PartialViewResult LoadNode(SharePointType type, string id)
        {
            var context = GetSharePointContext();
            var partialView = default(PartialViewResult);

            switch (type)
            {
                case SharePointType.ClientContext:
                    context.Load(context.Web, web => web.Id);
                    partialView = PartialView("_ContextList", context);
                    break;
                case SharePointType.Site:
                    context.Load(context.Site);
                    context.Load(context.Site, site => site.CanUpgrade, site => site.UpgradeInfo, site => site.Usage, site => site.RootWeb.Id);
                    partialView = PartialView("_SiteList", context.Site);
                    break;
                case SharePointType.Web:
                    var requestedWeb = context.Site.OpenWebById(new Guid(id));
                    context.Load(requestedWeb);
                    context.Load(
                        requestedWeb,
                        web => web.AllowCreateDeclarativeWorkflowForCurrentUser,
                        web => web.AllowDesignerForCurrentUser,
                        web => web.AllowMasterPageEditingForCurrentUser,
                        web => web.AllowRevertFromTemplateForCurrentUser,
                        web => web.AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser,
                        web => web.AllowSavePublishDeclarativeWorkflowForCurrentUser,
                        web => web.DesignerDownloadUrlForCurrentUser,
                        web => web.EffectiveBasePermissions,
                        web => web.RequestAccessEmail,
                        web => web.HasUniqueRoleAssignments,
                        web => web.SaveSiteAsTemplateEnabled,
                        web => web.ShowUrlStructureForCurrentUser,
                        web => web.SupportedUILanguageIds,
                        web => web.Features,
                        web => web.AvailableContentTypes,
                        web => web.AvailableContentTypes.Include(ct => ct.SchemaXmlWithResourceTokens),
                        web => web.AvailableContentTypes.Include(ct => ct.Fields, ct => ct.Fields.Include(field => field.SchemaXmlWithResourceTokens)),
                        web => web.AvailableContentTypes.Include(ct => ct.FieldLinks),
                        web => web.ContentTypes,
                        web => web.ContentTypes.Include(ct => ct.SchemaXmlWithResourceTokens),
                        web => web.Webs.Include(wb => wb.Id, wb => wb.Title));
                    partialView = PartialView("_WebList", requestedWeb);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }

            context.ExecuteQuery();

            return partialView;
        }

        public PartialViewResult LoadWeb(string wid)
        {
            var context = GetSharePointContext();

            var web = context.Site.OpenWebById(new Guid(wid));
            context.Load(web);
            context.ExecuteQuery();

            return PartialView("_WebList", web);
        }

        private void LoadWebs(Microsoft.SharePoint.Client.Web web)
        {
            web.Context.Load(web);
            web.Context.Load(web, w => w.Webs);
            web.Context.ExecuteQuery();

            //foreach (var subWeb in web.Webs)
            //{
            //    LoadWebs(subWeb);
            //}
        }
    }
}