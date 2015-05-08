using System;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Exceptions;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for handling document revisions in the CMS and SharePoint.
    /// </summary>
    public class DocumentRevisioner
    {
        /// <summary>
        /// The document to work against.
        /// </summary>
        private Document m_document;

        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Creates a new instance of DocumentRevisioner for the passed document.
        /// </summary>
        /// <param name="document">The document to work against.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public DocumentRevisioner(Document document, UnitOfWork unitOfWork)
        {
            m_document = document;
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Creates a new revision of a document at the document groups current meeting.
        /// </summary>
        /// <exception cref="CannotReviseDocumentException">Thrown if the document cannot be revised.</exception>
        public void NewRevisionAtCurrentMeeting(Classification classification, Releasability releasability)
        {
            var currentMeeting = GetCurrentMeeting();
            CanReviseAtMeeting(currentMeeting);

            var documentRepository = m_unitOfWork.GetRepository<Document>();
            using (var transaction = documentRepository.BeginTransaction())
            {
                try
                {
                    var newRevision = m_document.NewRevision(currentMeeting, classification, releasability);
                    documentRepository.Save(m_document);

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Checks if the document can be revised at the passed meeting.
        /// </summary>
        /// <exception cref="CannotReviseDocumentException">Thrown if the document cannot be revised.</exception>
        private void CanReviseAtMeeting(Meeting meetingRaisedAt)
        {
            m_document.CheckIsRevisable(meetingRaisedAt);
        }

        /// <summary>
        /// Gets the current meeting for the document's group.
        /// </summary>
        /// <returns>The current meeting for the documents group.</returns>
        /// <exception cref="CannotReviseDocumentException">Thrown if the group does not exist.</exception>
        private Meeting GetCurrentMeeting()
        {
            var documentGroup = m_document.SubmittedTo();

            try
            {
                var currentMeeting = m_unitOfWork.GetRepository<Meeting>()
                    .GetCurrentMeetingForGroup(documentGroup);
                return currentMeeting;
            }
            catch (EntityNotFoundException)
            {
                //Re-throw as a CannotRevise exception to make catching easier to handle in calling method.
                throw new CannotReviseDocumentException(string.Format(
                    "{0} does not contain a current meeting to revise the document against.",
                    documentGroup.Name));
            }
        }
    }
}
