using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model to be used when generating a new AC322 document
    /// </summary>
    public class NewAc322DocumentViewModel : NewDocumentViewModel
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
        /// Id of Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        [Required]
        [DisplayName("Panel")]
        public int? TargetSubstructureId { get; set; }

        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        public SelectList TargetSubstructures { get; set; }

        /// <summary>
        /// The Source group of the document
        /// </summary>
        [Required]
        public int SourceSubstructureId { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        [Required]
        [DisplayName("Document Type")]
        public Ac322DocumentSubType? SubType { get; set; }

        /// <summary>
        /// Id of the Community that owns this document
        /// </summary>
        [Required]
        [DisplayName("Caveat")]
        public int? CommunityId { get; set; }

        /// <summary>
        /// List of communities
        /// </summary>
        public SelectList Communities { get; set; }

        /// <summary>
        /// Id of the action officer
        /// </summary>
        [Required]
        [DisplayName("Action Officer")]
        public int? ActionOfficerId { get; set; }

        /// <summary>
        /// Available action officers
        /// </summary>
        public SelectList ActionOfficers { get; set; }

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
        /// The type of action to be taken with the document
        /// </summary>
        [Required]
        [DisplayName("Action")]
        public Ac322ActionType ActionType { get; set; }

        /// <summary>
        /// Addressee of the document
        /// </summary>
        [DisplayName("SSDL or Addressee")]
        public string Addressee { get; set; }

        /// <summary>
        /// The database ID of the IMS header logo to use on the document.
        /// </summary>
        [Required]
        [DisplayName("Header Logo")]
        public int ImsHeaderLogoId { get; set; }

        /// <summary>
        /// Select list of IMS header logos. Used during AC/322 generation.
        /// </summary>
        public SelectList ImsHeaderLogos { get; set; }

        public NewAc322DocumentViewModel()
        {
        }

    }
}