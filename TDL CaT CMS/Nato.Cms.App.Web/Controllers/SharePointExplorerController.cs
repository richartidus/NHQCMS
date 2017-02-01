using System;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.SharePointExplorer;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for exploring the contents of a SharePoint <see cref="ClientContext"/>.
    /// </summary>
    [RequireSuperUser]
    public class SharePointExplorerController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SharePointExplorerController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public SharePointExplorerController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Gets the initial page for the controller.
        /// </summary>
        /// <returns>View containing logic to AJAX load further contents.</returns>
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Loads the content for a node in the explorer tree.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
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
                case SharePointType.ListContentType:
                    partialView = LoadListContentTypeNode(query);
                    break;
                case SharePointType.WebContentType:
                    partialView = LoadWebContentTypeNode(query);
                    break;
                case SharePointType.AvailableWebContentType:
                    partialView = LoadAvailableWebContentTypeNode(query);
                    break;
                case SharePointType.Field:
                    partialView = LoadFieldNode(query);
                    break;
                case SharePointType.FieldLink:
                    partialView = LoadFieldLinkNode(query);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(query.NodeType), query.NodeType, null);
            }

            return partialView;
        }

        /// <summary>
        /// Loads a node representing a <see cref="FieldLink"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadFieldLinkNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var requestedFieldLink = default(FieldLink);
            var webContainingFields = default(Microsoft.SharePoint.Client.Web);
            var requestedContentType = default(ContentType);

            switch (query.FieldParentType)
            {
                case SharePointType.ListContentType:
                    webContainingFields = context.Site.OpenWebById(query.WebId);
                    var requestedList = webContainingFields.Lists.GetById(query.ListId);
                    requestedContentType = requestedList.ContentTypes.GetById(query.ContentTypeId);
                    requestedFieldLink = requestedContentType.FieldLinks.GetById(query.FieldId);
                    break;
                case SharePointType.WebContentType:
                    webContainingFields = context.Site.OpenWebById(query.WebId);
                    requestedContentType = webContainingFields.ContentTypes.GetById(query.ContentTypeId);
                    requestedFieldLink = requestedContentType.FieldLinks.GetById(query.FieldId);
                    break;
                case SharePointType.AvailableWebContentType:
                    webContainingFields = context.Site.OpenWebById(query.WebId);
                    requestedContentType = webContainingFields.AvailableContentTypes.GetById(query.ContentTypeId);
                    requestedFieldLink = requestedContentType.FieldLinks.GetById(query.FieldId);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            context.Load(requestedFieldLink);
            context.ExecuteQuery();

            return PartialView("_FieldLinkList", requestedFieldLink);
        }

        /// <summary>
        /// Loads a node representing a <see cref="FieldLink"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadFieldNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var requestedField = default(Field);
            var webContainingFields = default(Microsoft.SharePoint.Client.Web);
            var requestedList = default(List);
            var requestedContentType = default(ContentType);

            switch (query.FieldParentType)
            {
                case SharePointType.ListContentType:
                    webContainingFields = context.Site.OpenWebById(query.WebId);
                    requestedList = webContainingFields.Lists.GetById(query.ListId);
                    requestedContentType = requestedList.ContentTypes.GetById(query.ContentTypeId);
                    requestedField = requestedContentType.Fields.GetById(query.FieldId);
                    break;
                case SharePointType.Web:
                    webContainingFields = context.Site.OpenWebById(query.WebId);
                    requestedField = webContainingFields.Fields.GetById(query.FieldId);
                    break;
                case SharePointType.WebContentType:
                    webContainingFields = context.Site.OpenWebById(query.WebId);
                    requestedContentType = webContainingFields.ContentTypes.GetById(query.ContentTypeId);
                    requestedField = requestedContentType.Fields.GetById(query.FieldId);
                    break;
                case SharePointType.AvailableWebContentType:
                    webContainingFields = context.Site.OpenWebById(query.WebId);
                    requestedContentType = webContainingFields.AvailableContentTypes.GetById(query.ContentTypeId);
                    requestedField = requestedContentType.Fields.GetById(query.FieldId);
                    break;
                case SharePointType.List:
                    webContainingFields = context.Site.OpenWebById(query.WebId);
                    requestedList = webContainingFields.Lists.GetById(query.ListId);
                    requestedField = requestedList.Fields.GetById(query.FieldId);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            context.Load(requestedField);
            context.Load(requestedField, field => field.SchemaXmlWithResourceTokens);
            context.ExecuteQuery();

            return PartialView("_FieldList", requestedField);
        }

        /// <summary>
        /// Loads a node representing a <see cref="ContentType"/> that is in <see cref="List.ContentTypes"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadListContentTypeNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingList = context.Site.OpenWebById(query.WebId);
            var requestedList = webContainingList.Lists.GetById(query.ListId);
            var requestedContentType = requestedList.ContentTypes.GetById(query.ContentTypeId);

            context.Load(requestedContentType);
            context.Load(
                requestedContentType,
                contentType => contentType.Fields.Include(
                    field => field.Id,
                    field => field.Title),
                contentType => contentType.FieldLinks.Include(
                    fieldLink => fieldLink.Id,
                    fieldLink => fieldLink.Name),
                contentType => contentType.SchemaXmlWithResourceTokens);
            context.ExecuteQuery();

            return PartialView("_ContentTypeList", new ContentTypeWrapper { ContentType = requestedContentType, ContentTypeType = SharePointType.ListContentType, ListId = query.ListId, WebId = query.WebId });
        }

        /// <summary>
        /// Loads a node representing a <see cref="ContentType"/> that is in
        /// <see cref="Microsoft.SharePoint.Client.Web.ContentTypes"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadWebContentTypeNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingContentType = context.Site.OpenWebById(query.WebId);
            var requestedContentType = webContainingContentType.ContentTypes.GetById(query.ContentTypeId);

            context.Load(requestedContentType);
            context.Load(
                requestedContentType,
                contentType => contentType.Fields.Include(
                    field => field.Id,
                    field => field.Title),
                contentType => contentType.FieldLinks.Include(
                    fieldLink => fieldLink.Id,
                    fieldLink => fieldLink.Name),
                contentType => contentType.SchemaXmlWithResourceTokens);
            context.ExecuteQuery();

            return PartialView("_ContentTypeList", new ContentTypeWrapper { ContentType = requestedContentType, ContentTypeType = SharePointType.WebContentType, WebId = query.WebId });
        }

        /// <summary>
        /// Loads a node representing a <see cref="ContentType"/> that is in
        /// <see cref="Microsoft.SharePoint.Client.Web.AvailableContentTypes"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadAvailableWebContentTypeNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingContentType = context.Site.OpenWebById(query.WebId);
            var requestedContentType = webContainingContentType.AvailableContentTypes.GetById(query.ContentTypeId);

            context.Load(requestedContentType);
            context.Load(
                requestedContentType,
                contentType => contentType.Fields.Include(
                    field => field.Id,
                    field => field.Title),
                contentType => contentType.FieldLinks.Include(
                    fieldLink => fieldLink.Id,
                    fieldLink => fieldLink.Name),
                contentType => contentType.SchemaXmlWithResourceTokens);
            context.ExecuteQuery();

            return PartialView("_ContentTypeList", new ContentTypeWrapper { ContentType = requestedContentType, ContentTypeType = SharePointType.AvailableWebContentType, WebId = query.WebId });
        }

        /// <summary>
        /// Loads a node representing a <see cref="List"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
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

        /// <summary>
        /// Loads a node representing a <see cref="ClientContext"/>.
        /// </summary>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadClientContextNode()
        {
            var context = GetSharePointContext();

            context.Load(context.Web, web => web.Id, web => web.Title);
            context.ExecuteQuery();

            return PartialView("_ContextList", context);
        }

        /// <summary>
        /// Loads a node representing a <see cref="Site"/>.
        /// </summary>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadSiteNode()
        {
            var context = GetSharePointContext();

            context.Load(context.Site);
            context.Load(context.Site, site => site.CanUpgrade, site => site.UpgradeInfo, site => site.Usage, site => site.RootWeb.Id, site => site.RootWeb.Title, site => site.Features.Include(feature => feature.DefinitionId));

            context.ExecuteQuery();

            return PartialView("_SiteList", context.Site);
        }

        /// <summary>
        /// Loads a node representing a <see cref="Microsoft.SharePoint.Client.Web"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadWebNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var requestedWeb = context.Site.OpenWebById(query.WebId);
            context.Load(requestedWeb);
            context.Load(requestedWeb, web => web.AllowCreateDeclarativeWorkflowForCurrentUser, web => web.AllowDesignerForCurrentUser, web => web.AllowMasterPageEditingForCurrentUser, web => web.AllowRevertFromTemplateForCurrentUser, web => web.AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser, web => web.AllowSavePublishDeclarativeWorkflowForCurrentUser, web => web.DesignerDownloadUrlForCurrentUser, web => web.EffectiveBasePermissions, web => web.RequestAccessEmail, web => web.HasUniqueRoleAssignments, web => web.SaveSiteAsTemplateEnabled, web => web.ShowUrlStructureForCurrentUser, web => web.SupportedUILanguageIds, web => web.Features, web => web.AvailableContentTypes.Include(availableContentType => availableContentType.Id, availableContentType => availableContentType.Name), web => web.ContentTypes.Include(contentType => contentType.Id, contentType => contentType.Name), web => web.Fields.Include(field => field.Id, field => field.Title), web => web.Lists.Include(list => list.Id, list => list.Title), web => web.Webs.Include(subWeb => subWeb.Id, subWeb => subWeb.Title));

            context.ExecuteQuery();

            return PartialView("_WebList", requestedWeb);
        }
    }
}