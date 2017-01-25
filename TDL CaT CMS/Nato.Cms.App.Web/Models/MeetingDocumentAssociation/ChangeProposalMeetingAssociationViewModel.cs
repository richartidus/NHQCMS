using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocumentAssociation
{
    /// <summary>
    /// Change Proposal view model for associating a <see cref="ChangeProposal"/> to a <see cref="Meeting"/>.
    /// </summary>
    public class ChangeProposalMeetingAssociationViewModel : NewChangeProposalViewModel
    {
        /// <summary>
        /// Gets or sets the file that the user will upload for association to a <see cref="Meeting"/>.
        /// </summary>
        [Required]
        [DataType(DataType.Upload)]
        [DisplayName("Document File")]
        public HttpPostedFileBase UploadedFile { get; set; }

        /// <summary>
        /// Gets or sets the details of the <see cref="Paper"/> association to a <see cref="Meeting"/>.
        /// </summary>
        public MeetingAssociationDetailsViewModel AssociationDetails { get; set; } = new MeetingAssociationDetailsViewModel();
    }
}