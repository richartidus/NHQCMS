using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain.MeetingManagement;

namespace Nato.Cms.Models.Domain
{
    public class ActionItemResponse : BoldItem
    {
        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [ForeignKey("MeetingActionItem")]
        public int MeetingActionItemId { get; set; }

        [Required]
        [ForeignKey("Revision")]
        public int RevisionId { get; set; }

        public virtual CapabilityTeamDocumentRevision Revision { get; set; }
        public virtual User User { get; set; }
        public virtual MeetingActionItem MeetingActionItem { get; set; }
    }
}
