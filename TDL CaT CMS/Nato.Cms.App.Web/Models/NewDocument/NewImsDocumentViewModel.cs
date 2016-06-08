using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Base class from which view models used to generate new IMS documents can be inherited from
    /// </summary>
    public class NewImsDocumentViewModel : NewDocumentViewModel
    {
        /// <summary>
        /// Year of the document
        /// </summary>
        [Required]
        public int Year { get; set; }

        /// <summary>
        /// Valid years the user can select from
        /// </summary>
        public SelectList ValidYears { get; set; }

        /// <summary>
        /// Gets the database ID of the selected action officers.
        /// </summary>
        [DisplayName("Action Officers")]
        public IEnumerable<int> ActionOfficerIds => ActionOfficerIdsString.Split(';').Select(int.Parse);

        /// <summary>
        /// Gets or sets the stringified database ID of the selected action officers.
        /// </summary>
        [Required(ErrorMessage = "You must specify an Action Officer.")]
        public string ActionOfficerIdsString { get; set; }

        /// <summary>
        /// Gets or sets a list of available action officers.
        /// </summary>
        public SelectList SelectActionOfficers { get; set; }

        /// <summary>
        /// Date when comment or silence is due
        /// </summary>
        [DisplayName("End of Comment/Silence")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Time when the comment or silence is due
        /// </summary>
        [DisplayName("Time (hh:mm)")]
        [RegularExpression("^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Time not in the format hh:mm")]
        public string Time { get; set; }

        /// <summary>
        /// Where an action sheet is required
        /// </summary>
        [Required]
        [DisplayName("Action Sheet")]
        public bool ActionSheetRequired { get; set; }

        /// <summary>
        /// Whether French translation is required
        /// </summary>
        [Required]
        [DisplayName("French")]
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Addressee of the document
        /// </summary>
        [DisplayName("SSDL or Addressee")]
        public string Addressee { get; set; }

        /// <summary>
        /// The type of action to be taken with the document
        /// </summary>
        [Required]
        [DisplayName("Action")]
        public ImsDocumentActionType ActionType { get; set; }

        /// <summary>
        /// The database ID of the IMS header logo to use on the document.
        /// </summary>
        [DisplayName("Header Logo")]
        public int? ImsHeaderLogoId { get; set; }

        /// <summary>
        /// Select list of IMS header logos. Used during AC/322 generation.
        /// </summary>
        public SelectList ImsHeaderLogos { get; set; }

        /// <summary>
        /// The Source group of the document
        /// </summary>
        public int SourceSubstructureId { get; set; }
    }
}
