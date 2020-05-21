using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a document produced by the NATO Head quarters staff
    /// </summary>
    public abstract class ImsDocument : Document
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocument"/> class.
        /// </summary>
        protected ImsDocument()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocument"/> class.
        /// </summary>
        /// <param name="originatingUser">User that created the document.</param>
        /// <param name="documentNumberBase">Immutable part of the document number.</param>
        /// <param name="originator">Originator of the document.</param>
        /// <param name="type">Type of document.</param>
        /// <param name="group">Group of the document.</param>
        /// <param name="id">Id of the document.</param>
        protected ImsDocument(
            Group group,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int),
            ImsDocument parentDocument = null)
            : base(documentNumberBase, originator, group, type, id)
        {
            OriginatingUser = originatingUser;
            ParentDocument = parentDocument;
        }

        /// <summary>
        /// Gets or sets the <see cref="ICollection{Nhqc3sGlobalRole}"/> navigation property.
        /// </summary>
        public virtual ICollection<Nhqc3sGlobalRole> GlobalRoles { get; set; }

        /// <summary>
        /// Gets or sets the parent document, for which this document is a supplement.
        /// </summary>
        public virtual ImsDocument ParentDocument { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether French translation is required
        /// </summary>
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Gets or sets the action officers.
        /// </summary>
        public virtual ICollection<User> ActionOfficers { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Action officers for this document have been notified of the Silence Procedure or For Comments reaching it's end date.
        /// </summary>
        public bool ActionOfficersNotified { get; set; }

        /// <summary>
        /// Gets or sets the date and time when comment or silence is due
        /// </summary>
        public DateTimeOffset? EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether an action sheet is required
        /// </summary>
        public bool ActionSheetRequired { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the silence has been broken on the document.
        /// </summary>
        public bool SilenceBroken { get; set; }

        /// <summary>
        /// Gets or sets the remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DocumentActionComment"/>s of the document.
        /// </summary>
        public virtual ICollection<DocumentActionComment> DocumentComments { get; set; }

        /// <summary>
        /// Gets or sets the action type for the document.
        /// </summary>
        public ImsDocumentActionType ActionType { get; set; }

        /// <summary>
        /// Gets or sets the user that creating the document.
        /// </summary>
        public virtual User OriginatingUser { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ImsDocumentReference"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<ImsDocumentReference> References { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ImsDocumentAnnex"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<ImsDocumentAnnex> Annexes { get; set; }

        /// <summary>
        /// Gets or sets <see cref="ImsDocumentEnclosure"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<ImsDocumentEnclosure> Enclosures { get; set; }

        /// <summary>
        /// Gets or sets addressee of the document.
        /// </summary>
        public string Addressee { get; set; }

        /// <summary>
        /// Factory method that creates a new revision of the document
        /// </summary>
        /// <param name="classification">Classification of the revision</param>
        /// <param name="releasability">Releasability of the revision</param>
        /// <returns>New revision</returns>
        public Revision NewRevision(Classification classification, Releasability releasability)
        {
            var newRevisionNumber = Revisions.Any() ? Revisions.Count() : 0;
            var newRevision = new Revision(newRevisionNumber, classification, releasability, this);
            Revisions.Add(newRevision);

            return newRevision;
        }

        /// <summary>
        /// Returns the <see cref="Document"/> number of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> number of a given <see cref="Revision"/>.</returns>
        protected override string GenerateRevisionDocumentNumber(int revisionNumber)
        {
            return DocumentNumberBase;
        }

        /// <summary>
        /// Returns the <see cref="Document"/> name of a given <see cref="Revision"/>.
        /// </summary>
        /// <param name="revisionNumber"><see cref="Revision"/> number to use.</param>
        /// <returns><see cref="Document"/> name of a given <see cref="Revision"/>.</returns>
        protected override string GenerateRevisionDocumentName(int revisionNumber)
        {
            return GenerateRevisionDocumentNumber(revisionNumber);
        }

        /// <summary>
        /// Whether the user can edit the draft of this document
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public override bool UserCanWorkWithDrafts(User user)
        {
            return user.IsNato();
        }

        /// <summary>
        /// Check that the document is revisable.
        /// </summary>
        /// <exception cref="CannotReviseDocumentException">
        /// Thrown when method is called, as IMS documents are not revisable.
        /// </exception>
        public override void CheckIsRevisable()
        {
            throw new CannotReviseDocumentException("IMS documents cannot be revised.");
        }

        /// <summary>
        /// Returns <see cref="ActionType"/> and <see cref="EndOfCommentOrSilence"/> formatted for display in a
        /// document.
        /// </summary>
        /// <returns>Correctly formatted string (or empty string if null).</returns>
        /// <remarks>
        /// Example format:
        /// Silence Procedure ends:
        /// 24 Jul 2013 12:00
        /// </remarks>
        public virtual string FormattedAction()
        {
            var formattedAction = string.Empty;

            // Get the correct header for the action type.
            var actionType = string.Empty;
            switch (ActionType)
            {
                case ImsDocumentActionType.CommentPeriod:
                    actionType = "Comments period";
                    break;
                case ImsDocumentActionType.UnderSilence:
                    actionType = "Silence Procedure";
                    break;
            }

            // Build the string.
            if (ActionType != ImsDocumentActionType.None)
            {
                formattedAction = $"{actionType} ends:\n" +
                                  $"{EndOfCommentOrSilence.Value.ToString("dd MMM yyyy HH:mm")}";
            }

            return formattedAction;
        }

        /// <summary>
        /// Generates a formatted action officers string.
        /// </summary>
        /// <returns>Formatted action officers string.</returns>
        public string FormattedActionOfficers()
        {
            var returnValue = new StringBuilder();

            var lastIndex = ActionOfficers.Count - 1;
            for (var currentIndex = 0; currentIndex <= lastIndex; currentIndex++)
            {
                var actionOfficer = ActionOfficers.ElementAt(currentIndex);

                if (currentIndex == lastIndex)
                {
                    // This is the last action officer, don't append a new line.
                    returnValue.Append(FormattedActionOfficer(actionOfficer));
                }
                else
                {
                    returnValue.AppendLine(FormattedActionOfficer(actionOfficer));
                }
            }

            return returnValue.ToString();
        }

        /// <summary>
        /// Generates a formatted action officer.
        /// </summary>
        /// <param name="actionOfficer">Action officer to format.</param>
        /// <returns>Formatted action officer string.</returns>
        protected virtual string FormattedActionOfficer(User actionOfficer)
        {
            // As Office Symbol is optional, only populate name if set.
            var officeSymbolName = string.Empty;
            if (actionOfficer.OfficeSymbol != null)
            {
                officeSymbolName = $"{actionOfficer.OfficeSymbol.Name} ";
            }

            // Title/Rank Surname, OfficeSymbol (last 4 of phone number)
            return string.Format(
                "{0} {1}, {2}({3})",
                actionOfficer.NatoRankTitle.Name,
                actionOfficer.LastName,
                officeSymbolName,
                actionOfficer.Phone.Substring(Math.Max(0, actionOfficer.Phone.Length - 4)));
        }

        #region Permissions

        /// <summary>
        /// The permission required to view metadata of the document.
        /// </summary>
        public override Permission ViewPublishedMetadataPermission
        {
            get { return Permission.ViewPublishedDgwmDocumentMetadata; }
        }

        /// <summary>
        /// The permission required to create a new revision.
        /// </summary>
        public override Permission NewRevisionPermission
        {
            get { return Permission.NewDgwmDocumentRevision; }
        }

        /// <summary>
        /// The permission required to check out/in a draft revision.
        /// </summary>
        public override Permission CheckOutInDraftPermission
        {
            get { return Permission.CheckOutInDgwmDraft; }
        }

        /// <summary>
        /// The permission required to view draft documents.
        /// </summary>
        public override Permission ViewDraftPermission
        {
            get { return Permission.ViewDgwmDraft; }
        }

        /// <summary>
        /// The permission required to view published revisions.
        /// </summary>
        public override Permission ViewPublishedRevisionPermission
        {
            get { return Permission.ViewPublishedDgwmDocumentRevision; }
        }

        /// <summary>
        /// The permission required to request that a draft be published.
        /// </summary>
        public override Permission RequestPublishPermission
        {
            get { throw new NotSupportedException("DGWM Documents don't support this permission"); }
        }

        /// <summary>
        /// The permission required to publish or reject a draft revision.
        /// </summary>
        /// <remarks>Any user who can edit an IMS draft can also click the Publish button, so use Check Out/In permission.</remarks>
        public override Permission PublishRejectPermission
        {
            get { return Permission.CheckOutInDgwmDraft; }
        }

        #endregion
    }
}
