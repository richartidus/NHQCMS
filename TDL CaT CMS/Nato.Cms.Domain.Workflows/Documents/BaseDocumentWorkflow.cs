using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Workflows.Documents.Exceptions;
using Nato.Cms.Logging;
using CmsUser = Nato.Cms.Domain.Models.User;


namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Base work flow which all documents share.
    /// </summary>
    public class BaseDocumentWorkflow : IDocumentWorkflow
    {
        /// <summary>
        /// The document the work flow is operating on.
        /// </summary>
        private readonly Document m_document;

        /// <summary>
        /// Logger to use for writing log messages.
        /// </summary>
        private readonly ILogger m_logger;

        /// <summary>
        /// SharePoint context to use for SharePoint operations.
        /// </summary>
        private readonly ClientContext m_sharePointContext;

        /// <summary>
        /// Unit of Work to use for database access.
        /// </summary>
        protected readonly UnitOfWork UnitOfWork;

        /// <summary>
        /// Service for interacting with SharePoint files.
        /// </summary>
        private readonly IDocumentService _sharePointDocumentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDocumentWorkflow"/> class.
        /// </summary>
        /// <param name="sharePointContext">SharePoint context to use for SharePoint operations.</param>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="logger">Logger to use for writing log messages.</param>
        /// <param name="document">The document the work flow is operating on.</param>
        /// <param name="sharePointDocumentService">Service to use when interacting with SharePoint files.</param>
        public BaseDocumentWorkflow(
            ClientContext sharePointContext,
            UnitOfWork unitOfWork,
            ILogger logger,
            Document document,
            IDocumentService sharePointDocumentService)
        {
            m_sharePointContext = sharePointContext;
            UnitOfWork = unitOfWork;
            m_logger = logger;

            m_document = document;
            _sharePointDocumentService = sharePointDocumentService;
        }

        /// <summary>
        /// Publishes a documents revision.
        /// Gets the draft document.
        /// Checks to see if it is null.
        /// The draft is published to Share Point.
        /// The published file is then converted to PDF.
        /// The <see cref="RevisionStatus"/> is then set to Approved.
        /// The published date of the draft document is then set to now.
        /// The <see cref="Revision"/> is then saved.
        /// </summary>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>The revision that has been published.</returns>
        /// <exception cref="NoDraftDocumentException">Thrown if a draft document does not contain a revision.</exception>
        public virtual Revision Publish(CmsUser userPerformingAction)
        {
            var revisionToPublish = m_document.GetUnpublishedRevision();

            if (revisionToPublish == null)
            {
                throw new NoDraftDocumentException("Document does not contain a draft revision.");
            }

            _sharePointDocumentService.DraftPublish(revisionToPublish, userPerformingAction);

            revisionToPublish.SetToApproved(DateTime.Now);

            UnitOfWork.GetRepository<Revision>().Save(revisionToPublish);

            return revisionToPublish;
        }
    }
}
