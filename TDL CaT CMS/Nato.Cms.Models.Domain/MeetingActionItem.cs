using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    public class MeetingActionItem : DataStoreEntityBase
    {
        protected MeetingActionItem()
        {

        }

        public MeetingActionItem(int Id = default(int))
            : base(Id)
        {

        }

        /// <summary>
        /// When the Action Item should be completed by.
        /// </summary>
        public DateTime Deadline { get; set; }

        /// <summary>
        /// The description of the Action Item.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Marks the procedure as Silenced.
        /// </summary>
        public bool SilenceProcedure { get; set; }

        /// <summary>
        /// All the nations and SC's
        /// </summary>
        public bool All { get; set; }

        /// <summary>
        /// Foreign key for an Action Item.
        /// </summary>
        [ForeignKey("ActionItem")]
        public int ActionItemId { get; set; }

        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// The Report Agenda Item that the Meeting Action Item belongs to.
        /// </summary>
        [ForeignKey("ReportAgendaItem")]
        public int ReportAgendaItemId { get; set; }

        /// <summary>
        /// Object relational link to an Action Item.
        /// </summary>
        public virtual ActionItem ActionItem { get; set; }

        /// <summary>
        /// Object relational link to meeting.
        /// </summary>
        public virtual Meeting Meeting { get; set; }

        /// <summary>
        /// Object relational link to a meeting.
        /// </summary>
        public virtual Report ReportAgendaItem { get; set; }
    }
}
