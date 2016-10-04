using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record
{
    /// <summary>
    /// View model for use when updating the status of a <see cref="RecordAction"/>.
    /// </summary>
    public class UpdateRecordActionStatusViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the <see cref="RecordAction"/> being updated.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the new status for the <see cref="RecordAction"/>.
        /// </summary>
        [Required]
        [EnumDataType(typeof(DiscussionStatus))]
        public DiscussionStatus Status { get; set; }
    }
}