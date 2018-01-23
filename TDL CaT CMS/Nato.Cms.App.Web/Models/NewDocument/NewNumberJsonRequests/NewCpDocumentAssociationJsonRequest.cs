using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests
{
    /// <summary>
    /// Rerepresents a JSON request for a new <see cref="ChangeProposal"/> document to be associated
    /// to a <see cref="Meeting"/>.
    /// </summary>
    public class NewCpDocumentAssociationJsonRequest : NewChangeProposalJsonDocumentNumberRequest
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Meeting"/>.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to retrieve the full number.
        /// </summary>
        public bool GetFullNumber { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DocumentOwner"/>.
        /// </summary>
        public int DocumentOwnerId { get; set; }
    }
}