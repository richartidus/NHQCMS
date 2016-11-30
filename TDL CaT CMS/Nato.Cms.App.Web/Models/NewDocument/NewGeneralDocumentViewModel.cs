using System;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model for creating a new General Document.
    /// </summary>
    public class NewGeneralDocumentViewModel : NewCapabilityTeamDocumentViewModel
    {
        /// <summary>
        /// Gets or sets the date that the document was created.
        /// </summary>
        [Required]
        [Display(Name = "Date of Document")]
        public DateTimeOffset DateOfDocument { get; set; }
    }
}