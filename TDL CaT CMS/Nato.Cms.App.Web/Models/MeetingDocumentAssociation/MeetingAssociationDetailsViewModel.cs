using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocumentAssociation
{
    /// <summary>
    /// Represents the details for the association of a <see cref="Document"/> to a <see cref="Meeting"/>.
    /// </summary>
    public class MeetingAssociationDetailsViewModel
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
        /// Gets or sets a value indicating whether the sequence number for the <see cref="Document.DocumentNumber"/>
        /// should be automatically generated.
        /// </summary>
        [DisplayName("Sequence Number Type")]
        public bool AutoGenerateSequenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the selected sequence number, if the <see cref="AutoGenerateSequenceNumber"/>
        /// has been provided true.
        /// </summary>
        [Range(1, 999)]
        [DisplayName("Sequence Number")]
        public int? SelectedSequenceNumber { get; set; }
    }
}