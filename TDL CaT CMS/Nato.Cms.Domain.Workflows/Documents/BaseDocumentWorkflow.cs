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
        /// The published date of the draft document is then set to now.
        /// The <see cref="CapabilityTeamDocumentRevision"/> is then saved.
        /// </summary>
        /// <returns>The revision that has been published.</returns>
        /// <exception cref="NoDraftDocumentException">Thrown if a draft document does not contain a revision.</exception>
        public virtual CapabilityTeamDocumentRevision Publish()
        {
            var revisionToPublish = m_document.GetUnpublishedRevision();

            if (revisionToPublish == null)
            {
                throw new NoDraftDocumentException("Document does not contain a draft revision.");
            }

            var documentSharePointConnector = new DocumentSharePointConnector(m_sharePointContext, UnitOfWork, m_logger);
            documentSharePointConnector.PublishDraft(revisionToPublish);

            revisionToPublish.SetToApproved(DateTime.Now);

            UnitOfWork.GetRepository<CapabilityTeamDocumentRevision>().Save(revisionToPublish);

            return revisionToPublish;
        }
    }
}
