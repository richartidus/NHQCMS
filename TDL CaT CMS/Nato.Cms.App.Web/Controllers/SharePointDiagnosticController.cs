using System;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.SharePointDiagnostics;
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

        public PartialViewResult LoadNode(LoadNodeQuery query)
        {
            var partialView = default(PartialViewResult);

            switch (query.NodeType)
            {
                case SharePointType.ClientContext:
                    partialView = LoadClientContextNode();
                    break;
                case SharePointType.Site:
                    partialView = LoadSiteNode();
                    break;
                case SharePointType.Web:
                    partialView = LoadWebNode(query);
                    break;
                case SharePointType.List:
                    partialView = LoadListNode(query);
                    break;
                case SharePointType.ContentType:
                    partialView = LoadContentTypeNode(query);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(query.NodeType), query.NodeType, null);
            }

            return partialView;
        }

        private PartialViewResult LoadContentTypeNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingList = context.Site.OpenWebById(query.WebId);
            var requestedList = webContainingList.Lists.GetById(query.ListId);
            var requestedContentType = requestedList.ContentTypes.GetById(query.ContentTypeId);

            context.Load(requestedContentType);
            context.Load(requestedContentType, contentType => contentType.SchemaXmlWithResourceTokens);
            context.ExecuteQuery();

            return PartialView("_ContentTypeList", requestedContentType);
        }

        private PartialViewResult LoadListNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingList = context.Site.OpenWebById(query.WebId);
            var requestedList = webContainingList.Lists.GetById(query.ListId);

            context.Load(requestedList);
            context.Load(
                requestedList,
                list => list.BrowserFileHandling,
                list => list.ContentTypes.Include(contentType => contentType.Id, contentType => contentType.Name),
                list => list.DataSource,
                list => list.DefaultDisplayFormUrl,
                list => list.DefaultEditFormUrl,
                list => list.DefaultNewFormUrl,
                list => list.DefaultViewUrl,
                list => list.EffectiveBasePermissions,
                list => list.EffectiveBasePermissionsForUI,
                list => list.Fields.Include(field => field.Id, field => field.Title),
                list => list.HasUniqueRoleAssignments,
                list => list.IsSiteAssetsLibrary,
                list => list.OnQuickLaunch,
                list => list.ParentWeb.Id,
                list => list.SchemaXml,
                list => list.ValidationFormula,
                list => list.ValidationMessage);

            context.ExecuteQuery();
            return PartialView("_ListList", requestedList);
        }

        private PartialViewResult LoadClientContextNode()
        {
            var context = GetSharePointContext();

            context.Load(context.Web, web => web.Id);
            context.ExecuteQuery();

            return PartialView("_ContextList", context);
        }

        private PartialViewResult LoadSiteNode()
        {
            var context = GetSharePointContext();

            context.Load(context.Site);
            context.Load(
                context.Site,
                site => site.CanUpgrade,
                site => site.UpgradeInfo,
                site => site.Usage,
                site => site.RootWeb.Id);

            context.ExecuteQuery();

            return PartialView("_SiteList", context.Site);
        }

        private PartialViewResult LoadWebNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var requestedWeb = context.Site.OpenWebById(query.WebId);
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
                web => web.Lists.Include(list => list.Id, list => list.Title),
                web => web.AvailableContentTypes,
                web => web.AvailableContentTypes.Include(ct => ct.SchemaXmlWithResourceTokens),
                web => web.AvailableContentTypes.Include(ct => ct.Fields, ct => ct.Fields.Include(field => field.SchemaXmlWithResourceTokens)),
                web => web.AvailableContentTypes.Include(ct => ct.FieldLinks),
                web => web.ContentTypes,
                web => web.ContentTypes.Include(ct => ct.SchemaXmlWithResourceTokens),
                web => web.Webs.Include(wb => wb.Id, wb => wb.Title));

            context.ExecuteQuery();

            return PartialView("_WebList", requestedWeb);
        }
    }
}