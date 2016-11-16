using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocumentAssociation
{
    /// <summary>
    /// Paper view model for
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
        [Display(Name = "Meeing")]
        public int? MeetingId { get; set; }
    }
}