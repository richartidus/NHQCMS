using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record
{
    /// <summary>
    /// View model for use when updating the status of a <see cref="RecordActionItem"/>.
    /// </summary>
    public class UpdateRecordActionItemStatusViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordActionItem"/> being updated.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the new status for the <see cref="RecordActionItem"/>.
        /// </summary>
        [Required]
        [EnumDataType(typeof(DiscussionStatus))]
        public DiscussionStatus Status { get; set; }
    }
}