using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocumentAssociation
{
    /// <summary>
    /// Paper view model for associating a <see cref="Paper"/> to a <see cref="Meeting"/>.
    /// </summary>
    public class PaperMeetingAssociationViewModel : NewPaperViewModel
    {
        /// <summary>
        /// Gets or sets a select list of the available <see cref="Meeting"/>s to associate the document with.
        /// </summary>
        public SelectList Meetings { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="Meeting"/>.
        /// </summary>
        [Required]
        [Display(Name = "Meeting")]
        public int? MeetingId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="PaperDocumentType"/>.
        /// </summary>
        public int PaperDocumentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the file that the user will upload for association to a <see cref="Meeting"/>.
        /// </summary>
        [Required]
        [DataType(DataType.Upload)]
        [DisplayName("Document File")]
        public HttpPostedFileBase UploadedFile { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the sequence number for the <see cref="Document.DocumentNumber"/>
        /// should be automatically generated.
        /// </summary>
        [Display(Name = "Sequence Number Type")]
        public bool AutoGenerateSequenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the selected sequence number, if the <see cref="AutoGenerateSequenceNumber"/>
        /// has been provided true.
        /// </summary>
        [Range(1, 999)]
        [Display(Name = "Sequence Number")]
        public int SelectedSequenceNumber { get; set; }
    }
}