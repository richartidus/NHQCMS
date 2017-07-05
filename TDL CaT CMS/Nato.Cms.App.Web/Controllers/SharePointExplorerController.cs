using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.SharePointExplorer;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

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
                case NodeType.ClientContext:
                    partialView = LoadClientContextNode();
                    break;
                case NodeType.Site:
                    partialView = LoadSiteNode();
                    break;
                case NodeType.Web:
                    partialView = LoadWebNode(query);
                    break;
                case NodeType.List:
                    partialView = LoadListNode(query);
                    break;
                case NodeType.ListContentType:
                    partialView = LoadListContentTypeNode(query);
                    break;
                case NodeType.WebContentType:
                    partialView = LoadWebContentTypeNode(query);
                    break;
                case NodeType.AvailableWebContentType:
                    partialView = LoadAvailableWebContentTypeNode(query);
                    break;
                case NodeType.Field:
                    partialView = LoadFieldNode(query);
                    break;
                case NodeType.FieldLink:
                    partialView = LoadFieldLinkNode(query);
                    break;
                case NodeType.RootFolder:
                    partialView = LoadRootFolderNode(query);
                    break;
                case NodeType.File:
                    partialView = LoadFileNode(query);
                    break;
                case NodeType.AvailableField:
                    partialView = LoadAvailableFieldNode(query);
                    break;
                case NodeType.User:
                    partialView = LoadUserNode(query);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(query.NodeType), query.NodeType, null);
            }

            return partialView;
        }

        /// <summary>
        /// Downloads a file.
        /// </summary>
        /// <param name="serverRelativeFile">Server relative URL to the file.</param>
        /// <param name="webId">ID of the web containing the file.</param>
        /// <returns>The downloaded file.</returns>
        public ActionResult DownloadFile(string serverRelativeFile, Guid webId)
        {
            var context = GetSharePointContext();

            var webContainingFile = context.Site.OpenWebById(webId);

            var file = webContainingFile.GetFileByServerRelativeUrl(serverRelativeFile);
            context.Load(file);
            context.ExecuteQuery();

            var streamResult = file.OpenBinaryStream();
            context.ExecuteQuery();

            // Return the file stream from the result. 
            return new FileStreamResult(streamResult.Value, "application/octet-stream")
            {
                FileDownloadName = file.Name
            };
        }

        /// <summary>
        /// Discards a check out on a file.
        /// </summary>
        /// <param name="serverRelativeFile">Server relative URL to the file.</param>
        /// <param name="webId">ID of the web containing the file.</param>
        /// <returns>Confirmation that check out has completed.</returns>
        public ActionResult DiscardCheckOutOnFile(string serverRelativeFile, Guid webId)
        {
            var context = GetSharePointContext();

            var webContainingFile = context.Site.OpenWebById(webId);

            var file = webContainingFile.GetFileByServerRelativeUrl(serverRelativeFile);
            context.Load(file);
            context.ExecuteQuery();

            file.UndoCheckOut();
            context.ExecuteQuery();

            return View();
        }

        /// <summary>
        /// Deletes a file.
        /// </summary>
        /// <param name="serverRelativeFile">Server relative URL to the file.</param>
        /// <param name="webId">ID of the web containing the file.</param>
        /// <returns>The downloaded file.</returns>
        public ActionResult DeleteFile(string serverRelativeFile, Guid webId)
        {
            var context = GetSharePointContext();

            var webContainingFile = context.Site.OpenWebById(webId);

            var file = webContainingFile.GetFileByServerRelativeUrl(serverRelativeFile);
            context.Load(file);
            context.ExecuteQuery();

            file.DeleteObject();
            file.Context.ExecuteQuery();

            return View();
        }

        /// <summary>
        /// Loads a node representing a <see cref="FieldLink"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadFieldLinkNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingFieldLink = default(Microsoft.SharePoint.Client.Web);
            var contentTypeContainingFieldLink = default(ContentType);
            var requestedFieldLink = default(FieldLink);

            switch (query.FieldParentType)
            {
                case NodeType.ListContentType:
                    webContainingFieldLink = context.Site.OpenWebById(query.WebId);
                    var requestedList = webContainingFieldLink.Lists.GetById(query.ListId);
                    contentTypeContainingFieldLink = requestedList.ContentTypes.GetById(query.ContentTypeId);
                    requestedFieldLink = contentTypeContainingFieldLink.FieldLinks.GetById(query.FieldId);
                    break;
                case NodeType.WebContentType:
                    webContainingFieldLink = context.Site.OpenWebById(query.WebId);
                    contentTypeContainingFieldLink = webContainingFieldLink.ContentTypes.GetById(query.ContentTypeId);
                    requestedFieldLink = contentTypeContainingFieldLink.FieldLinks.GetById(query.FieldId);
                    break;
                case NodeType.AvailableWebContentType:
                    webContainingFieldLink = context.Site.OpenWebById(query.WebId);
                    contentTypeContainingFieldLink = webContainingFieldLink.AvailableContentTypes.GetById(query.ContentTypeId);
                    requestedFieldLink = contentTypeContainingFieldLink.FieldLinks.GetById(query.FieldId);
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

            var webContainingField = default(Microsoft.SharePoint.Client.Web);
            var listContainingField = default(List);
            var contentTypeContainingField = default(ContentType);
            var requestedField = default(Field);

            switch (query.FieldParentType)
            {
                case NodeType.ListContentType:
                    webContainingField = context.Site.OpenWebById(query.WebId);
                    listContainingField = webContainingField.Lists.GetById(query.ListId);
                    contentTypeContainingField = listContainingField.ContentTypes.GetById(query.ContentTypeId);
                    requestedField = contentTypeContainingField.Fields.GetById(query.FieldId);
                    break;
                case NodeType.Web:
                    webContainingField = context.Site.OpenWebById(query.WebId);
                    requestedField = webContainingField.Fields.GetById(query.FieldId);
                    break;
                case NodeType.WebContentType:
                    webContainingField = context.Site.OpenWebById(query.WebId);
                    contentTypeContainingField = webContainingField.ContentTypes.GetById(query.ContentTypeId);
                    requestedField = contentTypeContainingField.Fields.GetById(query.FieldId);
                    break;
                case NodeType.AvailableWebContentType:
                    webContainingField = context.Site.OpenWebById(query.WebId);
                    contentTypeContainingField = webContainingField.AvailableContentTypes.GetById(query.ContentTypeId);
                    requestedField = contentTypeContainingField.Fields.GetById(query.FieldId);
                    break;
                case NodeType.List:
                    webContainingField = context.Site.OpenWebById(query.WebId);
                    listContainingField = webContainingField.Lists.GetById(query.ListId);
                    requestedField = listContainingField.Fields.GetById(query.FieldId);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            context.Load(requestedField);
            context.Load(
                requestedField,
                field => field.SchemaXmlWithResourceTokens);
            context.ExecuteQuery();

            return PartialView("_FieldList", requestedField);
        }

        /// <summary>
        /// Loads a node representing a <see cref="Field"/> in AvailableFields.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadAvailableFieldNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingField = context.Site.OpenWebById(query.WebId);
            var requestedAvailableField = webContainingField.AvailableFields.GetById(query.FieldId);

            context.Load(requestedAvailableField);
            context.Load(
                requestedAvailableField,
                field => field.SchemaXmlWithResourceTokens);
            context.ExecuteQuery();

            return PartialView("_FieldList", requestedAvailableField);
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

            return PartialView(
                "_ContentTypeList",
                new ContentTypeWrapper
                {
                    ContentType = requestedContentType,
                    ContentTypeType = NodeType.ListContentType,
                    WebId = query.WebId,
                    ListId = query.ListId
                });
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

            return PartialView(
                "_ContentTypeList",
                new ContentTypeWrapper
                {
                    ContentType = requestedContentType,
                    ContentTypeType = NodeType.WebContentType,
                    WebId = query.WebId
                });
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

            return PartialView(
                "_ContentTypeList",
                new ContentTypeWrapper
                {
                    ContentType = requestedContentType,
                    ContentTypeType = NodeType.AvailableWebContentType,
                    WebId = query.WebId
                });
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
                list => list.ContentTypes.Include(
                    contentType => contentType.Id,
                    contentType => contentType.Name),
                list => list.DataSource,
                list => list.DefaultDisplayFormUrl,
                list => list.DefaultEditFormUrl,
                list => list.DefaultNewFormUrl,
                list => list.DefaultViewUrl,
                list => list.EffectiveBasePermissions,
                list => list.EffectiveBasePermissionsForUI,
                list => list.Fields.Include(
                    field => field.Id,
                    field => field.Title),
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

            context.Load(
                context.Web,
                web => web.Id,
                web => web.Title);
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
            context.Load(
                context.Site,
                site => site.CanUpgrade,
                site => site.UpgradeInfo,
                site => site.Usage,
                site => site.RootWeb.Id,
                site => site.RootWeb.Title,
                site => site.Features);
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
            context.Load(
                requestedWeb,
                web => web.AllowCreateDeclarativeWorkflowForCurrentUser,
                web => web.AllowDesignerForCurrentUser,
                web => web.AllowMasterPageEditingForCurrentUser,
                web => web.AllowRevertFromTemplateForCurrentUser,
                web => web.AllowSaveDeclarativeWorkflowAsTemplateForCurrentUser,
                web => web.AllowSavePublishDeclarativeWorkflowForCurrentUser,
                web => web.CurrentUser.Id,
                web => web.DesignerDownloadUrlForCurrentUser,
                web => web.EffectiveBasePermissions,
                web => web.HasUniqueRoleAssignments,
                web => web.SaveSiteAsTemplateEnabled,
                web => web.ShowUrlStructureForCurrentUser,
                web => web.SupportedUILanguageIds,
                web => web.Features,
                web => web.AvailableContentTypes.Include(
                    availableContentType => availableContentType.Id,
                    availableContentType => availableContentType.Name),
                web => web.ContentTypes.Include(
                    contentType => contentType.Id,
                    contentType => contentType.Name),
                web => web.Fields.Include(
                    field => field.Id,
                    field => field.Title),
                web => web.Lists.Include(
                    list => list.Id,
                    list => list.Title),
                web => web.Webs.Include(
                    subWeb => subWeb.Id,
                    subWeb => subWeb.Title),
                web => web.AvailableFields.Include(
                    availableField => availableField.Id,
                    availableField => availableField.Title),
                web => web.SiteUsers.Include(
                    user => user.Id,
                    user => user.Title));
            context.ExecuteQuery();

            return PartialView("_WebList", requestedWeb);
        }

        /// <summary>
        /// Loads a node representing a <see cref="Folder"/> in the root of a <see cref="List"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadRootFolderNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingList = context.Site.OpenWebById(query.WebId);
            var requestedList = webContainingList.Lists.GetById(query.ListId);

            context.Load(requestedList.RootFolder);
            context.Load(
                requestedList.RootFolder,
                rootFolder => rootFolder.ContentTypeOrder,
                rootFolder => rootFolder.Files.Include(
                    file => file.Name),
                rootFolder => rootFolder.UniqueContentTypeOrder);
            context.ExecuteQuery();

            return PartialView(
                "_RootFolderList",
                new RootFolderWrapper
                {
                    WebId = query.WebId,
                    ListId = query.ListId,
                    RootFolder = requestedList.RootFolder
                });
        }

        /// <summary>
        /// Loads a node representing a <see cref="File"/> in the root folder of a <see cref="List"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadFileNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();

            var webContainingList = context.Site.OpenWebById(query.WebId);
            var listContainingFile = webContainingList.Lists.GetById(query.ListId);

            var fileName = query.FileName;
            var fileQuery = context
                .LoadQuery(listContainingFile.RootFolder.Files.Where(file => file.Name == fileName));
            context.ExecuteQuery();

            var requestedFile = fileQuery.Single();
            context.Load(requestedFile);
            context.Load(
                requestedFile,
                file => file.ListItemAllFields,
                file => file.Author.Id,
                file => file.CheckedOutByUser.Id,
                file => file.LockedByUser.Id,
                file => file.ModifiedBy.Id);
            context.ExecuteQuery();

            return PartialView("_FileList", new FileWrapper { File = requestedFile, WebId = query.WebId });
        }

        /// <summary>
        /// Loads a node representing a <see cref="User"/>.
        /// </summary>
        /// <param name="query">Query for node to load.</param>
        /// <returns>Node results.</returns>
        private PartialViewResult LoadUserNode(LoadNodeQuery query)
        {
            var context = GetSharePointContext();
            var user = context.Web.GetUserById(query.UserId);

            context.Load(user);
            context.ExecuteQuery();

            return PartialView("_UserList", user);
        }
    }
}