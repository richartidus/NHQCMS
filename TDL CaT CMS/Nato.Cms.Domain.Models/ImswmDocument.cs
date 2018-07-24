using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents an IMSWM document
    /// </summary>
    public class ImswmDocument : ImsDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImswmDocument"/> class.
        /// </summary>
        /// <param name="originatingUser">User that created the document</param>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        public ImswmDocument(
            Group targetSubstructure,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int))
            : base(targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImswmDocument"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework purposes.</remarks>
        protected ImswmDocument()
        {
        }

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        public override PaperType PaperType => PaperType.IMSWM;

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public override bool CanStartCollaborationOnDocument(User user)
        {
            return OriginatingUser.Id == user.Id;
        }

        /// <summary>
        /// Returns <see cref="ImsDocument.ActionType"/> and <see cref="ImsDocument.EndOfCommentOrSilence"/> formatted for display in a
        /// document.
        /// </summary>
        /// <returns>Correctly formatted string (or empty string if null).</returns>
        /// <remarks>
        /// Example format:
        /// SILENCE PROCEDURE
        /// EXPIRES AT 1200 HRS,
        /// TUE 24 JUL 13
        /// </remarks>
        public override string FormattedAction()
        {
            var formattedAction = string.Empty;

            // Get the correct header for the action type.
            var actionType = string.Empty;
            switch (ActionType)
            {
                case ImsDocumentActionType.CommentPeriod:
                    actionType = "Comment Procedure";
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
    }
}
