using System;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a paper within the CMS.
    /// </summary>
    public class Paper : CapabilityTeamDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Paper"/> class.
        /// </summary>
        /// <param name="documentNumberBase">The number base of the document.</param>
        /// <param name="originator">Originator of paper.</param>
        /// <param name="type">Type of paper.</param>
        /// <param name="id">Database id of paper.</param>
        public Paper(
            string documentNumberBase,
            DocumentOwner originator,
            PaperDocumentType type,
            int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Paper"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for EF lazy loading.</remarks>
        protected Paper()
            : base()
        {
        }

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        public override PaperType PaperType
        {
            get
            {
                var paperType = default(PaperType);

                switch (Type.Name)
                {
                    case "Working Paper":
                        paperType = PaperType.WorkingPaper;
                        break;
                    case "Information Paper":
                        paperType = PaperType.InformationPaper;
                        break;
                    case "General Document":
                        paperType = PaperType.GeneralDocument;
                        break;
                    case "Presentation":
                        paperType = PaperType.Presentation;
                        break;
                    default:
                        throw new NotImplementedException($"{typeof(DocumentType)} with name '{Type.Name}' not implemented.");
                }

                return paperType;
            }
        }

        /// <summary>
        /// Gets the permission required to view a papers metadata.
        /// </summary>
        public override Permission ViewPublishedMetadataPermission
        {
            get { return Permission.DocumentsViewMetadata; }
        }

        /// <summary>
        /// Gets the permission required to raise a new revision.
        /// </summary>
        public override Permission NewRevisionPermission
        {
            get { return Permission.DocumentsRaiseNewRevision; }
        }

        /// <summary>
        /// Gets the permission required to check out/in a draft revision.
        /// </summary>
        public override Permission CheckOutInDraftPermission
        {
            get { return Permission.DocumentsCheckOutInDraft; }
        }

        /// <summary>
        /// Gets the permission required to view draft revisions.
        /// </summary>
        public override Permission ViewDraftPermission
        {
            get { return Permission.DocumentsViewDraftDocuments; }
        }

        /// <summary>
        /// Gets the permission required to view published documents.
        /// </summary>
        public override Permission ViewPublishedRevisionPermission
        {
            get { return Permission.DocumentsViewPublishedDocuments; }
        }

        /// <summary>
        /// Gets the permission required to request a draft to be published.
        /// </summary>
        public override Permission RequestPublishPermission
        {
            get { return Permission.DocumentsRequestPublish; }
        }

        /// <summary>
        /// Gets the permission required to publish or reject draft documents.
        /// </summary>
        public override Permission PublishRejectPermission
        {
            get { return Permission.DocumentsPublishReject; }
        }

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public override bool CanStartCollaborationOnDocument(User user)
        {
            return SubmittedTo().IsActive(user)
                && user.GetParticipatingEntity().Equals(Originator);
        }

        /// <summary>
        /// Conducts additional checks on whether a paper can be revised.
        /// </summary>
        /// <param name="meetingToBeRaisedAt">Meeting to be raised at.</param>
        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            if (GetRevision(0) != null)
            {
                if (!NewRevisionMeetingSameAsRevisionZero(meetingToBeRaisedAt))
                {
                    throw new CannotReviseDocumentException("Can only revise a document during the same meeting");
                }
            }
        }

        /// <summary>
        /// Returns the document number for a specific revision.
        /// </summary>
        /// <param name="revisionNumber">Revision number.</param>
        /// <returns>Document number.</returns>
        protected override string GetDocumentNumberForRevision(int revisionNumber)
        {
            string documentNumber;

            if (PaperType == PaperType.GeneralDocument)
            {
                documentNumber = GetDocumentTypeDocumentNumberForRevision(revisionNumber);
            }
            else
            {
                documentNumber = GetNumberedTypeDocumentNumberForRevision(revisionNumber);
            }

            return documentNumber;
        }

        /// <summary>
        /// Gets the <see cref="GetDocumentNumberForRevision"/> for a document with a <see cref="Document.Type"/> of document.
        /// </summary>
        /// <param name="revisionNumber">Revision number.</param>
        /// <returns>Document number.</returns>
        /// <remarks>
        /// Document type documents do not have a document number, so only use title.
        /// </remarks>
        private string GetDocumentTypeDocumentNumberForRevision(int revisionNumber)
        {
            string documentNumber;

            if (revisionNumber > 0)
            {
                documentNumber = $"R{revisionNumber}-{Title}";
            }
            else
            {
                documentNumber = Title;
            }

            return documentNumber;
        }

        /// <summary>
        /// Gets the <see cref="GetDocumentNumberForRevision"/> for a document with a <see cref="Document.Type"/> that has a document number.
        /// </summary>
        /// <param name="revisionNumber">Revision number.</param>
        /// <returns>Document number.</returns>
        private string GetNumberedTypeDocumentNumberForRevision(int revisionNumber)
        {
            string documentNumber;

            if (revisionNumber > 0)
            {
                documentNumber = $"{DocumentNumberBase}-R{revisionNumber}-{Title}";
            }
            else
            {
                documentNumber = $"{DocumentNumberBase}-{Title}";
            }

            return documentNumber;
        }

        /// <summary>
        /// Determines if this document was raised at the specified meeting.
        /// </summary>
        /// <param name="meetingToBeRaisedAt">Meeting to check.</param>
        /// <returns>Result of query.</returns>
        private bool NewRevisionMeetingSameAsRevisionZero(Meeting meetingToBeRaisedAt)
        {
            return meetingToBeRaisedAt.Equals(GetRevision(0).Meeting);
        }
    }
}
