using System;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model to be used when generating a new AC322 document
    /// </summary>
    public class NewAc322DocumentviewModel:NewDocumentViewModel
    {
        /// <summary>
        /// Year of the document
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Valid years the user can select from
        /// </summary>
        public SelectList ValidYears { get; set; }

        /// <summary>
        /// Id of Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        public int? TargetSubstructureId { get; set; }

        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is being submitted to
        /// </summary>
        public SelectList TargetSubstructures { get; set; }

        /// <summary>
        /// Subtype of the document
        /// </summary>
        public Ac322DocumentSubType? SubType { get; set; }

        /// <summary>
        /// List of subtypes that can be selected
        /// </summary>
        public SelectList DocumentSubtypes { get; set; }

        /// <summary>
        /// Id of the Community that owns this document
        /// </summary>
        public int? CommunityId { get; set; }

        /// <summary>
        /// List of communities
        /// </summary>
        public SelectList Communities { get; set; }

        /// <summary>
        /// Id of the action officer
        /// </summary>
        public int? ActionOfficerId { get; set; }

        /// <summary>
        /// Date when comment or silence is due
        /// </summary>
        public DateTime EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Time when the comment or silence is due
        /// </summary>
        public string Time { get; set; }

        /// <summary>
        /// Where an action sheet is required
        /// </summary>
        public bool ActionSheetRequired { get; set; }

        /// <summary>
        /// Whether French translation is required
        /// </summary>
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Addressee of the document
        /// </summary>
        public string Addressee { get; set; }

    }
}