using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for comment sheets.
    /// </summary>
    public class CommentSheetViewModel : DocumentViewModel
    {
        /// <summary>
        /// The meeting the comment sheet was raised at.
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:D2}")]
        public int MeetingNumber { get; set; }

        /// <summary>
        /// The name of the entity that created the comment sheet.
        /// </summary>
        public string Originator { get; set; }

        /// <summary>
        /// The latest revision (including drafts) of the comment sheet.
        /// </summary>
        public CapabilityTeamDocumentRevision LatestRevision { get; set; }

        /// <summary>
        /// The latest published revision of the comment sheet.
        /// </summary>
        public CapabilityTeamDocumentRevision LatestPublishedRevison { get; set; }

        /// <summary>
        /// The date the latest revision of the comment sheet was approved.
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? AcceptedDate { get; set; }

        /// <summary>
        /// The database ID of the file of the comment sheet (if one exists).
        /// </summary>
        public int? FileId { get; set; }

        /// <summary>
        /// The Change Proposal the Comment Sheet is for.
        /// </summary>
        [DisplayName("Associated Change Proposal(s)")]
        public IEnumerable<ChangeProposal> AssociatedChangeProposals { get; set; }
    }
}