using System.Web;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.DocumentService.Models;

namespace Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation.Models
{
    /// <summary>
    /// Document model with additional items for association of a <see cref="ChangeProposal"/>
    /// to a <see cref="Meeting"/>.
    /// </summary>
    public class ChangeProposalDocumentAssociationModel : ChangeProposalModel
    {
        /// <summary>
        /// Gets or sets File that has been uploaded for Association.
        /// </summary>
        public HttpPostedFileBase UploadedFile { get; set; }

        /// <summary>
        /// Gets or sets the selected sequence number.
        /// </summary>
        public int? SelectedSequenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="DocumentOwner"/>.
        /// </summary>
        public DocumentOwner DocumentOwner { get; set; }
    }
}
