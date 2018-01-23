using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.MeetingDocumentAssociation
{
    /// <summary>
    /// Paper view model for associating a <see cref="Paper"/> to a <see cref="Meeting"/>.
    /// </summary>
    public class PaperMeetingAssociationViewModel : NewPaperViewModel
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="PaperDocumentType"/>.
        /// </summary>
        public int PaperDocumentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the <see cref="PaperDocumentType"/> being associated.
        /// </summary>
        public string PaperTypeAbbreviation { get; set; }

        /// <summary>
        /// Gets or sets tjhe selected <see cref="DocumentOwnerId"/>.
        /// </summary>
        [DisplayName("Document Owner")]
        public int DocumentOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="DocumentOwner"/> within selected group.
        /// </summary>
        public SelectList DocumentOwnerList { get; set; }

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