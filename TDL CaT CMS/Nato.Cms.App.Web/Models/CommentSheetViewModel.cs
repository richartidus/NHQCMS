using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for comment sheets.
    /// </summary>
    public class CommentSheetViewModel : DocumentViewModel
    {
        /// <summary>
        /// Gets or sets the meeting the comment sheet was raised at.
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:D2}")]
        public int MeetingNumber { get; set; }

        /// <summary>
        /// Gets or sets the name of the entity that created the comment sheet.
        /// </summary>
        public string Originator { get; set; }

        /// <summary>
        /// Gets or sets the latest revision (including drafts) of the comment sheet.
        /// </summary>
        public RevisionViewModel LatestRevision { get; set; }

        /// <summary>
        /// Gets or sets the latest published revision of the comment sheet.
        /// </summary>
        public RevisionViewModel LatestPublishedRevison { get; set; }

        /// <summary>
        /// Gets or sets the date the latest revision of the comment sheet was approved.
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? AcceptedDate { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the file of the comment sheet (if one exists).
        /// </summary>
        public int? FileId { get; set; }

        /// <summary>
        /// Gets or sets the Change Proposal the Comment Sheet is for.
        /// </summary>
        [DisplayName("Associated Change Proposal(s)")]
        public IEnumerable<ChangeProposal> AssociatedChangeProposals { get; set; }
    }
}
