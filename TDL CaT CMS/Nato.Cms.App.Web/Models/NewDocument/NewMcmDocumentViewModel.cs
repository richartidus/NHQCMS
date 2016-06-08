using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model for creating new MCM documents.
    /// </summary>
    public class NewMcmDocumentViewModel : NewDocumentViewModel
    {
        /// <summary>
        /// Gets the database ID of the selected action officers.
        /// </summary>
        [DisplayName("Action Officers")]
        public IEnumerable<int> ActionOfficerIds => ActionOfficerIdsString.Split(';').Select(id => int.Parse(id));

        /// <summary>
        /// Gets or sets the stringified database ID of the selected action officers.
        /// </summary>
        [Required(ErrorMessage = "You must specify an Action Officer.")]
        public string ActionOfficerIdsString { get; set; }

        /// <summary>
        /// Gets or sets a list of available action officers.
        /// </summary>
        public SelectList Users { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether French translation is required.
        /// </summary>
        [Required]
        [DisplayName("French")]
        public bool? FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Gets a list of options for the <see cref="FrenchTranslationRequired"/> property.
        /// </summary>
        public SelectList FrenchTranslationRequiredSelectList => new SelectList(
            new[]
            {
                new SelectListItem { Text = "Required", Value = true.ToString() },
                new SelectListItem { Text = "Not Required", Value = false.ToString() }
            },
            "Value",
            "Text");

        /// <summary>
        /// Gets or sets remarks made by the originator.
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the sequence number to generate the document with.
        /// </summary>
        [Required]
        [DisplayName("Sequence Number")]
        [Range(
            McmDocument.SequenceNumberMinimum,
            McmDocument.SequenceNumberMaximum)] // Prevent negatives and numbers greater than 4 digits.
        public int? SequenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the TTE number of the document.
        /// </summary>
        [DisplayName("TTE Number")]
        [Range(
            McmDocument.TteNumberMinimum,
            McmDocument.TteNumberMaximum)] // Prevent negatives and numbers greater than 6 digits.
        public int? TteNumber { get; set; }

        /// <summary>
        /// Gets or sets a list of valid years the user can select from.
        /// </summary>
        public SelectList ValidYears { get; set; }

        /// <summary>
        /// Gets or sets the year of the document.
        /// </summary>
        [Required]
        public int Year { get; set; }
    }
}
