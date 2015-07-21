using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Workflows.Documents.Exceptions;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Base work flow which all documents share.
    /// </summary>
    public class BaseDocumentWorkflow : IDocumentWorkflow
    {
        /// <summary>
        /// SharePoint context to use for SharePoint operations.
        /// </summary>
        private readonly ClientContext m_sharePointContext;

        /// <summary>
        /// Unit of Work to use for database access.
        /// </summary>
        protected readonly UnitOfWork UnitOfWork;

        /// <summary>
        /// Logger to use for writing log messages.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// The document the work flow is operating on.
        /// </summary>
        private readonly Document m_document;

        /// <summary>
        /// Creates a new instance of the base document work flow.
        /// </summary>
        /// <param name="sharePointContext">SharePoint context to use for SharePoint operations.</param>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="logger">Logger to use for writing log messages.</param>
        /// <param name="document">The document the work flow is operating on.</param>
        public BaseDocumentWorkflow(ClientContext sharePointContext, UnitOfWork unitOfWork, ILogger logger, Document document)
        {
            m_sharePointContext = sharePointContext;
            UnitOfWork = unitOfWork;
            m_logger = logger;

            m_document = document;
        }

        /// <summary>
        /// Publishes a documents revision.
        /// Gets the draft document.
        /// Checks to see if it is null.
        /// The draft is published to Share Point.
        /// The published file is then converted to PDF.
        /// The <see cref="RevisionStatus"/> is then set to Approved.
        /// The published date of the draft document is then set not now.
        /// The <see cref="Revision"/> is then saved.
        /// </summary>
        /// <returns>The revision that has been published.</returns>
        /// <exception cref="NoDraftDocumentException">Thrown if a draft document does not contain a revision.</exception>
        public virtual Revision Publish()
        {
            var revisionToPublish = m_document.GetDraft();

            if (revisionToPublish == null)
            {
                throw new NoDraftDocumentException("Document does not contain a draft revision.");
            }

            var documentSharePointConnector = new DocumentSharePointConnector(m_sharePointContext, m_logger);
            var publishedFile = documentSharePointConnector.PublishDraft(revisionToPublish);

            if (publishedFile.ConvertsToPdf())
            {
                try
                {
                    VerifyPdfConversion(revisionToPublish, publishedFile);
                }
                catch (PdfConversionTimeoutException)
                {
                    //TODO: Handle this.
                }
            }

            revisionToPublish.Status = RevisionStatus.Approved;
            revisionToPublish.SetApprovedDate(DateTime.Now);

            UnitOfWork.GetRepository<Revision>().Save(revisionToPublish);

            return revisionToPublish;
        }

        /// <summary>
        /// Checks to see if an uploaded document has been converted to a PDF by the SharePoint server.
        /// </summary>
        /// <param name="revision">The revision that has been published.</param>
        /// <param name="originalFile">The current file that has been published but has not been converted.</param>
        private void VerifyPdfConversion(Revision revision, SharePointFile originalFile)
        {
            //Time (seconds) to wait before the PDF conversion is considered to have failed.
            const int PDF_CONVERSION_TIMEOUT = 30;

            //Time (milliseconds) to wait before polling SharePoint to see if the PDF file exists yet.
            const int PDF_CONVERSION_CHECK_INTERVAL = 1000;

            var sharePointConnector = new DocumentSharePointConnector(m_sharePointContext, m_logger);
            var publishedList = sharePointConnector.GetPublishedRevisionsList(revision);

            var pdfFileType = UnitOfWork.GetRepository<FileType>().GetPdf();
            var pdfFileName = Path.GetFileNameWithoutExtension(originalFile.Name) + ".pdf";

            var startTime = DateTime.Now;
            var secondsSinceFirstCheck = default(double);

            do
            {
                Thread.Sleep(PDF_CONVERSION_CHECK_INTERVAL);

                m_sharePointContext.Load(publishedList.RootFolder.Files);
                m_sharePointContext.ExecuteQuery();

                if (publishedList.RootFolder.Files.Any(file => file.Name == pdfFileName))
                {
                    revision.File.Type = pdfFileType;
                }

                var currentTime = DateTime.Now;
                var timePassed = currentTime - startTime;
                secondsSinceFirstCheck = timePassed.TotalSeconds;
            } while (secondsSinceFirstCheck <= PDF_CONVERSION_TIMEOUT
                && revision.File.Type.Id != pdfFileType.Id);

            if (revision.File.Type.Id != pdfFileType.Id)
            {
                var errorMessage = string.Format("PDF conversion timed out for revision ID: {0}.", revision.Id);
                m_logger.Warn(errorMessage);
                throw new PdfConversionTimeoutException(errorMessage);
            }
        }
    }
}
