using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    public class ActionItemResponse : DataStoreEntityBase
    {
        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [ForeignKey("MeetingActionItem")]
        public int MeetingActionItemId { get; set; }

        [Required]
        [ForeignKey("Documents")]
        public int DocumentId { get; set; }

        public virtual FileRevision Documents { get; set; }
        public virtual User User { get; set; }
        public virtual MeetingActionItem MeetingActionItem { get; set; }
    }
}
