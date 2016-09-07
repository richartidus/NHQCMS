using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Domain.Models.MeetingManagement;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models
{
    public class RecordActionItemResponse : BoldItem
    {
        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [ForeignKey("Revision")]
        public int RevisionId { get; set; }

        public virtual Revision Revision { get; set; }

        public virtual User User { get; set; }

        public virtual RecordActionItem RecordActionItem { get; set; }
    }
}
