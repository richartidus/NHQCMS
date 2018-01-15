using System.Collections.Generic;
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
        /// Gets or sets the Id of the <see cref="PaperDocumentType"/>.
        /// </summary>
        public int PaperDocumentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the <see cref="PaperDocumentType"/> being associated.
        /// </summary>
        public string PaperTypeAbbreviation { get; set; }
        
        /// <summary>
        /// Returns the list of users within selected group.
        /// </summary>
        public SelectList GroupUsers { get; set; }
        
        /// <summary>
        /// User the document is assigned to.
        /// </summary>
        public User Owner { get; set; }
        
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