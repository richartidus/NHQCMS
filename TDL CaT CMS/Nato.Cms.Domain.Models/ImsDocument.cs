using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a document produced by the NATO Head quarters staff
    /// </summary>
    public abstract class ImsDocument : Document
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected ImsDocument()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originatingUser">User that created the document</param>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        protected ImsDocument(
            Group targetSubstructure,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {
            TargetSubstructure = targetSubstructure;
            OriginatingUser = originatingUser;
        }

        /// <summary>
        /// Whether French translation is required
        /// </summary>
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Gets or sets the action officers.
        /// </summary>
        public virtual ICollection<User> ActionOfficers { get; set; }

        /// <summary>
        /// Date and time when comment or silence is due
        /// </summary>
        public DateTime? EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Where an action sheet is required
        /// </summary>
        public bool ActionSheetRequired { get; set; }

        /// <summary>
        /// Remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// The whether the document requires actioning
        /// </summary>
        public ImsDocumentActionType ActionType { get; set; }

        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is has been submitted to
        /// </summary>
        public virtual Group TargetSubstructure { get; private set; }

        /// <summary>
        /// User that creating the document
        /// </summary>
        public virtual User OriginatingUser { get; private set; }

        /// <summary>
        /// Addressee of the document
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
        /// Gets the document number for a given revision from the class inheriting this
        /// </summary>
        /// <param name="revisionNumber">Revision number to get revision for</param>
        /// <returns></returns>
        protected override string GetDocumentNumberForRevision(int revisionNumber)
        {
            return DocumentNumberBase;
        }

        /// <summary>
        /// Whether the user can edit the draft of this document
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public override bool UserCanWorkWithDrafts(User user)
        {
            return user.Id == OriginatingUser.Id;
        }

        /// <summary>
        /// Group document was submitted to
        /// </summary>
        /// <returns></returns>
        public override Group SubmittedTo()
        {
            return TargetSubstructure;
        }

        /// <summary>
        /// Returns <see cref="ActionType"/> and <see cref="EndOfCommentOrSilence"/> formatted for display in a
        /// document.
        /// </summary>
        /// <returns>Correctly formatted string (or empty string if null).</returns>
        /// <remarks>
        /// Example format:
        /// SILENCE PROCEDURE
        /// EXPIRES AT 1200 HRS,
        /// TUE 24 JUL 13
        /// </remarks>
        public string FormattedAction()
        {
            var formattedAction = string.Empty;

            // Get the correct header for the action type.
            var actionType = string.Empty;
            switch (ActionType)
            {
                case ImsDocumentActionType.ForComments:
                    actionType = "For Comments";
                    break;
                case ImsDocumentActionType.UnderSilence:
                    actionType = "Silence Procedure";
                    break;
            }

            // Build the string.
            if (ActionType != ImsDocumentActionType.None)
            {
                formattedAction = $"{actionType}\n" +
                                  $"Expires at {EndOfCommentOrSilence.Value.ToString("HHmm")} HRS,\n" +
                                  $"{EndOfCommentOrSilence.Value.ToString("ddd dd MMM yy")}";
            }

            // Upper case whole string before returning.
            return formattedAction.ToUpper();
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
        public override Permission PublishRejectPermission
        {
            get { throw new NotSupportedException("DGWM Documents don't support this permission"); }
        }

        #endregion
    }
}
