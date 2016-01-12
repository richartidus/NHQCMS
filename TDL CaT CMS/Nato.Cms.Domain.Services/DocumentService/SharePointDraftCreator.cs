using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization;
using Nato.Cms.Domain.Services.DocumentService.SharePointMetadataMappers;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using Nato.Cms.SharePoint.ContentTypes.DgwmTypes;
using CmsGroup = Nato.Cms.Models.Domain.Group;
using SharePointFile = Microsoft.SharePoint.Client.File;
using CmsUser = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Creates & stores draft documents within SharePoint.
    /// </summary>
    public class SharePointDraftCreator
    {
        /// <summary>
        /// SharePoint context to use for SharePoint communications.
        /// </summary>
        private readonly ClientContext m_context;

        /// <summary>
        /// Logger to write messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Creates a new creator for storing draft documents within SharePoint.
        /// </summary>
        /// <param name="context">SharePoint context to use when working with SharePoint.</param>
        /// <param name="logger">Logger to write messages to.</param>
        public SharePointDraftCreator(ClientContext context, ILogger logger)
        {
            m_context = context;
            m_logger = logger;
        }

        /// <summary>
        /// Saves the draft this object represents to the relevant SharePoint list and checks it out to the
        /// context user.
        /// </summary>
        /// <param name="message">The message to record against the check in.</param>
        /// <param name="revision">The document revision of the draft to be stored.</param>
        /// <param name="stream">Stream containing the file content of the draft.</param>
        /// <param name="fileType">The type of file that the revision is.</param>
        public void SaveDraftAndCheckIn(string message, Revision revision, Stream stream, FileType fileType)
        {
            var sharePointFile = SaveDraft(revision, stream, fileType);

            try
            {
                var metadataSyncFactory = new MetadataSyncFactory(revision, sharePointFile);
                var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
                metadataSync.Sync();
            }
            catch (MetadataSyncException exception)
            {
                m_logger.Warn(exception.Message);

                //Could not update metadata using standard factory, use SharePointMetadataMapper instead.
                var sharepointMapper = SharePointMetadataMapperFactory.GetMapperForDocumentType(revision, sharePointFile);
                sharepointMapper.Sync();
            }

            sharePointFile.CheckIn(message, CheckinType.MinorCheckIn);
            m_context.ExecuteQuery();
        }

        /// <summary>
        /// Saves the draft this object represents to the relevant SharePoint list.
        /// </summary>
        /// <param name="revision">The document revision of the draft to be stored.</param>
        /// <param name="stream">Stream containing the file content of the draft.</param>
        /// <param name="fileType">The type of file that the revision is.</param>
        public SharePointFile SaveDraft(Revision revision, Stream stream, FileType fileType)
        {
            //Need to take Stream to a type of stream that can be edited so OpenXML can be changed.
            var editableStream = new MemoryStream((int)stream.Length);

            stream.CopyTo(editableStream);
            stream.Dispose();

            var draftsList = GetDraftDocumentRevisionsList(revision);

            var fileName = default(string);
            if (revision.File != null)
            {
                fileName = revision.File.FullFileName;
            }
            else
            {
                fileName = string.Format("{0}.{1}", revision.DocumentNumberForRevision, fileType.Extension);
            }

            var sharePointFileHandler = new SharePointFileHandler(m_context);
            var sharePointFile = sharePointFileHandler.StoreFileInList(draftsList, fileName, editableStream);
            m_context.Load(sharePointFile);
            m_context.ExecuteQuery();

            sharePointFile.ListItemAllFields["ContentTypeId"] = GetContentTypeIdForDocumentType(revision.Document.Type);
            sharePointFile.ListItemAllFields.Update();
            m_context.ExecuteQuery();

            try
            {
                var metadataSyncFactory = new MetadataSyncFactory(revision, sharePointFile);
                var metadataSync = metadataSyncFactory.GetMetadataSyncForDocumentType();
                metadataSync.Sync();
                m_context.ExecuteQuery();
            }
            catch (MetadataSyncException exception)
            {
                m_logger.Warn(exception.Message);

                //Could not update metadata using standard factory, use SharePointMetadataMapper instead.
                var sharepointMapper = SharePointMetadataMapperFactory.GetMapperForDocumentType(revision, sharePointFile);
                sharepointMapper.Sync();
            }

            sharePointFile.CheckOut();
            m_context.ExecuteQuery();

            return sharePointFile;
        }

        /// <summary>
        /// Gets the correct content type ID for a passed document type.
        /// </summary>
        /// <param name="documentType">The document type to get the content type id of.</param>
        /// <returns>ID of the content type of the document.</returns>
        private static string GetContentTypeIdForDocumentType(DocumentType documentType)
        {
            var contentTypeId = string.Empty;

            switch (documentType.Name)
            {
                case "Working Paper":
                    contentTypeId = WorkingPaperContentType.CONTENT_TYPE_ID;
                    break;
                case "Information Paper":
                    contentTypeId = InformationPaperContentType.CONTENT_TYPE_ID;
                    break;
                case "Comment Sheet":
                    contentTypeId = CommentSheetContentType.CONTENT_TYPE_ID;
                    break;
                case "Document":
                    contentTypeId = DocumentPaperContentType.CONTENT_TYPE_ID;
                    break;
                case "Note":
                    contentTypeId = NoteDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "Presentation":
                    contentTypeId = PresentationContentType.CONTENT_TYPE_ID;
                    break;
                case "Change Proposal":
                    contentTypeId = ChangeProposalContentType.CONTENT_TYPE_ID;
                    break;
                case "AC/322":
                    contentTypeId = Ac322ContentType.CONTENT_TYPE_ID;
                    break;
                case "Action Sheet":
                    contentTypeId = ActionSheetContentType.CONTENT_TYPE_ID;
                    break;
                case "MCM":
                    contentTypeId = McmDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "IMSWM":
                    contentTypeId = ImswmDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "IMSM":
                    contentTypeId = ImsmDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "NHQC3S":
                    contentTypeId = Nhqc3sDocumentContentType.CONTENT_TYPE_ID;
                    break;
                case "IMSTAM":
                    contentTypeId = ImstamDocumentContentType.CONTENT_TYPE_ID;
                    break;
                default:
                    throw new NotImplementedException("Document type is not implemented.");
            }

            return contentTypeId;
        }

        /// <summary>
        /// Gets the list that stores draft documents for the document owner and group.
        /// </summary>
        /// <param name="revision">The document revision of the draft to be stored.</param>
        /// <returns>List for draft documents owned by the owner and targets the document group.</returns>
        public List GetDraftDocumentRevisionsList(Revision revision)
        {
            var containerWebs = m_context.Web.Webs;
            m_context.Load(containerWebs);
            m_context.ExecuteQuery();

            var containerWeb = containerWebs.First(web =>
                web.Title == GetOwnerTypeContainerSiteTitle(revision.Document.Originator.GetType()));

            m_context.Load(containerWeb, web => web.Webs);
            m_context.ExecuteQuery();

            var ownerWeb = containerWeb.Webs.First(web => web.Title == revision.Document.Originator.Name);
            m_context.Load(ownerWeb, web => web.Lists);
            m_context.ExecuteQuery();

            var draftsList = ownerWeb.Lists.FirstOrDefault(web => web.Title == GetDraftListTitle(revision));
            if (draftsList == null)
            {
                draftsList = CreateDraftDocumentList(ownerWeb, revision);
            }

            return draftsList;
        }

        /// <summary>
        /// Gets the title of the draft revisions list for the group the document belongs to.
        /// </summary>
        /// <param name="revision">The document revision of the draft to be stored.</param>
        /// <returns></returns>
        public static string GetDraftListTitle(Revision revision)
        {
            const string DRAFT_LIBRARY_SUFFIX = "Drafts";
            return string.Format("{0} {1}", revision.Document.SubmittedTo().Name, DRAFT_LIBRARY_SUFFIX);
        }

        /// <summary>
        /// Creates a draft document revisions list in SharePoint for the group the document targets.
        /// </summary>
        /// <param name="ownerWeb">The Web to create the draft document list in.</param>
        /// <param name="revision">The document revision of the draft to be stored.</param>
        /// <returns>The created list.</returns>
        private List CreateDraftDocumentList(Web ownerWeb, Revision revision)
        {
            const string DOCUMENT_REVISION_LIST_FEATURE_ID = "851133EC-6716-42B2-98C1-33C4A0A6F7E4";
            const int DOCUMENT_REVISION_LIST_TEMPLATE_TYPE = 15001;

            var draftsListTitle = GetDraftListTitle(revision);
            var listUrl = SharePointHelper.GetUrlOfString(draftsListTitle);

            var listCreationInformation = new ListCreationInformation
            {
                Title = draftsListTitle,
                Url = listUrl,
                TemplateFeatureId = Guid.Parse(DOCUMENT_REVISION_LIST_FEATURE_ID),
                TemplateType = DOCUMENT_REVISION_LIST_TEMPLATE_TYPE
            };

            var createdList = ownerWeb.Lists.Add(listCreationInformation);
            m_context.ExecuteQuery();

            return createdList;
        }

        /// <summary>
        /// Gets the title of the container site for the passed document owner type.
        /// </summary>
        /// <param name="ownerType">Type of owner to get the SharePoint site title of.</param>
        /// <returns>The title of the container site for the document owner type.</returns>
        public static string GetOwnerTypeContainerSiteTitle(Type ownerType)
        {
            if (ownerType == typeof(Nation) || ownerType.BaseType == typeof(Nation))
            {
                return "Nations";
            }
            if (ownerType == typeof(SupportStaff) || ownerType.BaseType == typeof(SupportStaff))
            {
                return "Support Staffs";
            }
            if (ownerType == typeof(NatoBody) || ownerType.BaseType == typeof(NatoBody))
            {
                return "NATO Bodies";
            }

            throw new NotImplementedException("Passed DocumentOwner type is not implemented.");
        }
    }
}
