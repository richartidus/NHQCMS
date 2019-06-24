using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Validation;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.App.Web.Validators;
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
        public MultipleChoiceSelectListModel ActionOfficers { get; set; } = new MultipleChoiceSelectListModel();

        /// <summary>
        /// Date when comment or silence is due
        /// </summary>
        [RequiredIf("ActionType", ImsDocumentActionType.None, IsInverted = true, ErrorMessage = "You must specify an end date for the Comment Period / Silence Procedure.")]
        [EndOfCommentOrSilence]
        [DisplayName("End of Comment/Silence")]
        [DataType(DataType.Date)]
        public DateTimeOffset? EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Time when the comment or silence is due
        /// </summary>
        [RequiredIf("ActionType", ImsDocumentActionType.None, IsInverted = true, ErrorMessage = "You must specify an end time for the Comment Period / Silence Procedure.")]
        [DisplayName("Time (hh:mm)")]
        [EndOfCommentOrSilenceTime]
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
