using System;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Syncs;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Nato.Cms.SharePoint.Exceptions;
using File = Nato.Cms.Domain.Models.File;
using Group = Nato.Cms.Domain.Models.Group;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace DocumentMigrationTool.SharePointHelpers
{
    class DocumentSharePointConnector
    {
        /// <summary>
        /// Name of the SP site which contains group sub sites.
        /// </summary>
        private const string GROUPS_CONTAINER_WEB_NAME = "Groups";

        /// <summary>
        /// URL of the SP site which contains group sub sites.
        /// </summary>
        private const string GROUPS_CONTAINER_WEB_URL = "Groups";

        /// <summary>
        /// Context to use when working with SharePoint.
        /// </summary>
        private readonly ClientContext m_context;

        /// <summary>
        /// Logger to write messages to.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// Unit of Work to use for repository access.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Create a new instance of DocumentSharePointConnector.
        /// </summary>
        /// <param name="context">The SharePoint context to work with.</param>
        /// <param name="unitOfWork">Unit of Work to use for repository access.</param>
        /// <param name="logger">Logger to write log messages to.</param>
        public DocumentSharePointConnector(ClientContext context, UnitOfWork unitOfWork, ILogger logger)
        {
            m_context = context;
            m_unitOfWork = unitOfWork;
            m_logger = logger;
        }

        /// <summary>
        /// Opens the SP Web for the passed group.
        /// </summary>
        /// <param name="group">The group to open the web of.</param>
        /// <returns>The opened Web.</returns>
        private Web OpenGroupWeb(Group group)
        {
            var groupWebUrl = string.Format(
                "{0}/{1}/{2}",
                GetServerRelativeUrl(),
                GROUPS_CONTAINER_WEB_URL,
                SharePointHelper.GetUrlOfString(group.Name));

            m_logger.Debug("Opening group Web using URL: " + groupWebUrl);

            var groupWeb = m_context.Site.OpenWeb(groupWebUrl);
            return groupWeb;
        }

        /// <summary>
        /// Opens the SP Web for the passed document owner.
        /// </summary>
        /// <param name="documentOwner">The document owner to open the web of.</param>
        /// <returns>The opened Web.</returns>
        private Web OpenDocumentOwnerWeb(DocumentOwner documentOwner)
        {
            var ownerTypeWebTitle = SharePointWebService.GetDocumentOwnerContainerTitle(documentOwner.GetType());
            var ownerTypeWebUrl = SharePointHelper.GetUrlOfString(ownerTypeWebTitle);

            var ownerWebUrl = string.Format(
                "{0}/{1}/{2}",
                GetServerRelativeUrl(),
                ownerTypeWebUrl,
                SharePointHelper.GetUrlOfString(documentOwner.Name));

            m_logger.Debug("Opening document owner Web using URL: " + ownerWebUrl);

            var ownerWeb = m_context.Site.OpenWeb(ownerWebUrl);
            return ownerWeb;
        }

        /// <summary>
        /// Gets the server relative URL for the base web of the SharePoint context.
        /// </summary>
        /// <returns>Server relative URL to the Web of the ClientContext.</returns>
        private string GetServerRelativeUrl()
        {
            var contextWeb = m_context.Web;

            m_context.Load(contextWeb, web => web.ServerRelativeUrl);
            m_context.ExecuteQuery();

            return contextWeb.ServerRelativeUrl;
        }

        /// <summary>
        /// Generates the URL to a file which has been published to a group.
        /// Returned URL can only be opened using a the Web object of the group the revision is published to.
        /// </summary>
        /// <param name="revision">The revision to get the file URL of.</param>
        /// <returns>File URL as string.</returns>
        private string GenerateRevisionPublishedFileUrl(Revision revision, File revisionFile)
        {
            var groupWeb = OpenGroupWeb(revision.Document.Group);
            m_context.Load(groupWeb, web => web.ServerRelativeUrl);
            m_context.ExecuteQuery();

            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(revisionFile.FullFileName);

            var revisionUrl = string.Format(
                "{0}/{1}/{2}",
                groupWeb.ServerRelativeUrl,
                SharePointHelper.GetUrlOfString(PublishedRevisionListTitle(revision)),
                fileNameUrl);

            m_logger.Debug("Generated published file URL: " + revisionUrl);

            return revisionUrl;
        }

        /// <summary>
        /// Generates the URL to a file which is in draft status.
        /// Returned URL can only be opened using a the Web object of the document owner the revision is published to.
        /// </summary>
        /// <param name="revision">The revision to get the file URL of.</param>
        /// <returns>File URL as string.</returns>
        private string GenerateRevisionDraftFileUrl(Revision revision)
        {
            var documentOwnerWeb = OpenDocumentOwnerWeb(revision.Document.Originator);
            m_context.Load(documentOwnerWeb, web => web.ServerRelativeUrl);
            m_context.ExecuteQuery();

            var groupDraftLibraryUrl = SharePointHelper.GetUrlOfString(GetDraftListTitle(revision));

            var draftFileName = SharePointFilenameValidator.GetValidSharePointFilename(revision.DraftFile.FullFileName);

            var fileNameUrl = SharePointFilenameValidator.GetValidSharePointFilename(draftFileName);

            var revisionUrl = string.Format(
                "{0}/{1}/{2}",
                documentOwnerWeb.ServerRelativeUrl,
                groupDraftLibraryUrl,
                fileNameUrl);

            m_logger.Debug("Generated draft file URL: " + revisionUrl);

            return revisionUrl;
        }

        /// <summary>
        /// Gets the draft SharePoint file of a published/draft revision.
        /// </summary>
        /// <param name="revision">The revision to find the draft file of.</param>
        /// <returns>The draft file for the revision.</returns>
        public SharePointFile GetDraftRevisionFile(Revision revision)
        {
            m_logger.Trace("Getting draft revision file for revision: " + revision.Id);

            if (revision.Status != RevisionStatus.Draft && revision.Status != RevisionStatus.ApprovalPending)
            {
                m_logger.Trace("Revision " + revision.Id + " does not have draft status.");
            }

            if (revision.DraftFile == null)
            {
                m_logger.Trace("Revision " + revision.Id + " does not contain a file in the CMS DB.");
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            var ownerWeb = OpenDocumentOwnerWeb(revision.Document.Originator);
            var fileUrl = GenerateRevisionDraftFileUrl(revision);

            m_logger.Debug("Getting SP file at URL: " + fileUrl);

            var file = GetDraftFile(ownerWeb, fileUrl);
            return file;
        }

        /// <summary>
        /// Gets a draft file from a SharePoint web.
        /// </summary>
        /// <param name="ownerWeb">The Web for the owner of the file.</param>
        /// <param name="fileServerRelativeUrl">The URL to the file relative to the server.</param>
        /// <returns>SharePoint file retrieved from the Web.</returns>
        private SharePointFile GetDraftFile(Web ownerWeb, string fileServerRelativeUrl)
        {
            var draftFile = ownerWeb.GetFileByServerRelativeUrl(fileServerRelativeUrl);
            return draftFile;
        }

        /// <summary>
        /// Gets a published file from a SharePoint web.
        /// </summary>
        /// <param name="revision">The revision to get the published file of.</param>
        /// <returns>SharePoint file for the revision.</returns>
        public SharePointFile GetPublishedRevisionFile(Revision revision, File revisionFile)
        {
            if (revisionFile == null)
            {
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            var groupWeb = OpenGroupWeb(revision.Document.Group);
            var fileUrl = GenerateRevisionPublishedFileUrl(revision, revisionFile);

            m_logger.Debug("Getting SP file at URL: " + fileUrl);

            var file = groupWeb.GetFileByServerRelativeUrl(fileUrl);
            return file;
        }

        /// <summary>
        /// Publishes a draft revision to the group.
        /// </summary>
        /// <param name="draftRevision">The revision to publish.</param>
        /// <returns>SharePoint file of the published revision.</returns>
        public SharePointFile PublishDraft(Revision draftRevision)
        {
            var draftFile = GetDraftRevisionFile(draftRevision);
            var sharePointStream = draftFile.OpenBinaryStream();

            var targetList = GetPublishedRevisionsList(draftRevision);

            m_context.Load(draftFile, file => file.Name);
            m_context.ExecuteQuery();

            var stream = new MemoryStream();
            sharePointStream.Value.CopyTo(stream);

            var publishedFile = StoreFileInList(targetList, draftFile.Name, stream);
            m_context.ExecuteQuery();

            try
            {
                var streamForMetadataSync = new MemoryStream();
                sharePointStream.Value.Position = 0;
                sharePointStream.Value.CopyTo(streamForMetadataSync);
                m_context.ExecuteQuery();

                var metadataAdapterFactory = new AdapterFactory(publishedFile, streamForMetadataSync, null);
                var metadataSyncFactory = new MetadataSyncFactory(draftRevision, metadataAdapterFactory.GetAdapter());
                var metadataSync = metadataSyncFactory.GetMetadataSync();
                metadataSync.Sync();

                streamForMetadataSync.Position = 0;
                publishedFile.SaveBinary(streamForMetadataSync);
                m_context.ExecuteQuery();
            }
            catch (MetadataSyncException exception)
            {
                m_logger.Warn(exception.Message);
            }

            draftRevision.PublishedFile = new File(
                draftRevision.DraftFile.Name,
                draftRevision.DraftFile.Type,
                draftRevision.DraftFile.Author,
                DateTimeOffset.UtcNow.DateTime);

            if (publishedFile.ConvertsToPdf())
            {
                publishedFile = VerifyPdfConversion(draftRevision);
            }

            return publishedFile;
        }

        /// <summary>
        /// Gets the list that stores published documents for the document owner and group.
        /// </summary>
        /// <returns>List for published documents owned by the owner and targets the document group.</returns>
        private List GetPublishedRevisionsList(Revision draftRevision)
        {
            var containerWebs = m_context.Web.Webs;
            m_context.Load(containerWebs);
            m_context.ExecuteQuery();

            var containerWeb = containerWebs.First(web => web.Title == GROUPS_CONTAINER_WEB_NAME);

            m_context.Load(containerWeb, web => web.Webs);
            m_context.ExecuteQuery();

            var ownerWeb = containerWeb.Webs.First(web => web.Title == draftRevision.Document.Group.Name);
            m_context.Load(ownerWeb, web => web.Lists);
            m_context.ExecuteQuery();

            var publishedList = ownerWeb.Lists.FirstOrDefault(list => list.Title == PublishedRevisionListTitle(draftRevision));
            if (publishedList == null)
            {
                publishedList = CreatePublishedDocumentList(ownerWeb, draftRevision);
            }

            return publishedList;
        }

        /// <summary>
        /// Gets the title of the draft revisions list for the group the document belongs to.
        /// </summary>
        /// <param name="revision">The document revision of the draft to be stored.</param>
        /// <returns></returns>
        public static string GetDraftListTitle(Revision revision)
        {
            var listTitle = $"{revision.Document.Group.Name} Drafts";

            if (revision.Meeting != null)
            {
                listTitle = $"{listTitle} (Meeting {revision.Meeting.Number})";
            }

            return listTitle;
        }

        /// <summary>
        /// Gets the published <see cref="Revision"/> <see cref="List"/> title.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <returns>The published <see cref="Revision"/> <see cref="List"/> title.</returns>
        public string PublishedRevisionListTitle(Revision revision)
        {
            var listTitle = "Published Revisions";

            if (revision.Meeting != null)
            {
                listTitle = $"{listTitle} (Meeting {revision.Meeting.Number})";
            }

            return listTitle;
        }

        /// <summary>
        /// Creates a published document revisions list in SharePoint for the group the document targets.
        /// </summary>
        /// <param name="ownerWeb">The Web to create the published document list in.</param>
        /// <param name="revision">The document revision of the published to be stored.</param>
        /// <returns>The created list.</returns>
        private List CreatePublishedDocumentList(Web ownerWeb, Revision revision)
        {
            const string DOCUMENT_REVISION_LIST_FEATURE_ID = "851133EC-6716-42B2-98C1-33C4A0A6F7E4";
            const int DOCUMENT_REVISION_LIST_TEMPLATE_TYPE = 15002;

            var publishedListTitle = PublishedRevisionListTitle(revision);
            var listUrl = SharePointHelper.GetUrlOfString(publishedListTitle);

            var listCreationInformation = new ListCreationInformation
            {
                Title = publishedListTitle,
                Url = listUrl,
                TemplateFeatureId = Guid.Parse(DOCUMENT_REVISION_LIST_FEATURE_ID),
                TemplateType = DOCUMENT_REVISION_LIST_TEMPLATE_TYPE
            };

            var createdList = ownerWeb.Lists.Add(listCreationInformation);
            m_context.ExecuteQuery();

            return createdList;
        }

        /// <summary>
        /// Checks to see if an uploaded document has been converted to a PDF by the SharePoint server.
        /// </summary>
        /// <param name="revision">The revision that has been published.</param>
        private SharePointFile VerifyPdfConversion(Revision revision)
        {
            // Time (seconds) to wait before the PDF conversion is considered to have failed.
            const int PDF_CONVERSION_TIMEOUT = 300;

            // Time (milliseconds) to wait before polling SharePoint to see if the PDF file exists yet.
            const int PDF_CONVERSION_CHECK_INTERVAL = 2000;

            var pdfFile = default(SharePointFile);
            var pdfFileType = m_unitOfWork.GetRepository<FileType>().GetPdf();

            var startTime = DateTime.Now;
            var secondsSinceFirstCheck = default(double);

            do
            {
                Thread.Sleep(PDF_CONVERSION_CHECK_INTERVAL);

                try
                {
                    pdfFile = EnsurePdfPublished(revision);
                }
                catch (PublishedPdfNotFoundException)
                {
                    // This needs to be caught so pdfFile stays null and loop runs again.
                }

                var currentTime = DateTime.Now;
                var timePassed = currentTime - startTime;
                secondsSinceFirstCheck = timePassed.TotalSeconds;
            }
            while (secondsSinceFirstCheck <= PDF_CONVERSION_TIMEOUT
                   && revision.PublishedFile.Type.Id != pdfFileType.Id);

            if (revision.PublishedFile.Type.Id != pdfFileType.Id)
            {
                var errorMessage = string.Format("PDF conversion timed out for revision ID: {0}.", revision.Id);
                m_logger.Error(errorMessage);
                throw new PdfConversionTimeoutException(errorMessage);
            }

            return pdfFile;
        }

        /// <summary>
        /// Checks if a revision has a PDF version of its database file in the published SharePoint list.
        /// Updates the revision's file to the PDF file type if the PDF file does exist.
        /// </summary>
        /// <param name="revision">The revision to check for a PDF file of.</param>
        /// <returns>The SharePoint file that contains the published PDF.</returns>
        /// <exception cref="PublishedPdfNotFoundException">Thrown if a published PDF does not exist for the revision in SharePoint.</exception>
        public SharePointFile EnsurePdfPublished(Revision revision)
        {
            var sharePointConnector = new DocumentSharePointConnector(m_context, m_unitOfWork, m_logger);
            var pdfFileName = Path.GetFileNameWithoutExtension(revision.PublishedFile.FullFileName) + ".pdf";

            var publishedList = sharePointConnector.GetPublishedRevisionsList(revision);
            m_context.Load(publishedList.RootFolder.Files);
            m_context.ExecuteQuery();

            var pdfFile = publishedList.RootFolder.Files.FirstOrDefault(file => file.Name == pdfFileName);

            if (pdfFile == null)
            {
                throw new PublishedPdfNotFoundException(
                    string.Format(
                        "Could not find a published PDF for revision ID {0} ({1}). The list '{2}' in SharePoint web '{3}' does not contain a file named '{4}'.",
                        revision.Id,
                        revision.DocumentNumberForRevision,
                        publishedList.Title,
                        publishedList.ParentWebUrl,
                        pdfFileName));
            }

            UpdateRevisionPublishedFileToPdf(revision);

            return pdfFile;
        }

        /// <summary>
        /// Updates the <see cref="Revision"/> object so published <see cref="File"/> properties correctly
        /// reflect the state of the files within SharePoint after a PDF conversion.
        /// </summary>
        /// <param name="revision"><see cref="Revision"/> with published <see cref="File"/> that has been converted to PDF.</param>
        private void UpdateRevisionPublishedFileToPdf(Revision revision)
        {
            // Move current published file (non-PDF) to the original property.
            revision.PublishedOriginalFile = revision.PublishedFile;

            // Set published file to the newly made PDF file.
            revision.PublishedFile = new File(
                revision.PublishedOriginalFile.Name,
                m_unitOfWork.GetRepository<FileType>().GetPdf(),
                revision.PublishedOriginalFile.Author,
                DateTimeOffset.UtcNow.DateTime);
        }

        /// <summary>
        /// Creates a file in a SharePoint list.
        /// </summary>
        /// <param name="list">The list to store the file in.</param>
        /// <param name="fileName">The file name to use in the URL.</param>
        /// <param name="stream">The contents of the file being created.</param>
        /// <returns>The SharePoint file created.</returns>
        private SharePointFile StoreFileInList(List list, string fileName, Stream stream)
        {
            stream.Position = 0;
            var fileCreationInformation = new FileCreationInformation
            {
                ContentStream = stream,
                Overwrite = false,
                Url = SharePointFilenameValidator.GetValidSharePointFilename(fileName)
            };

            var createdFile = list.RootFolder.Files.Add(fileCreationInformation);

            try
            {
                m_context.ExecuteQuery();
            }
            catch (ServerException serverException)
            {
                switch (serverException.ServerErrorCode)
                {
                    case ClientErrorCodes.DocAlreadyExists:
                        throw new DocumentAlreadyExistsException(serverException);
                    default:
                        // Don't know what this error is, rethrow it.
                        throw;
                }
            }

            return createdFile;
        }
    }
}
