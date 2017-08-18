using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for changing the end date of a <see cref="RevisionVotingPeriodLink"/>.
    /// </summary>
    public class EditVotingRevisionViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="RevisionVotingPeriodLink"/> being edited.
        /// </summary>
        [Required]
        public int RevisionVotingPeriodLinkId { get; set; }

        /// <summary>
        /// Gets or sets the end date of the revision voting period.
        /// </summary>
        [Required]
        [DisplayName("Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTimeOffset End { get; set; }

        /// <summary>
        /// Gets or sets the ID of the group the revision voting period belongs to.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the name of the document being updated.
        /// </summary>
        public string DocumentName { get; set; }
    }
}
