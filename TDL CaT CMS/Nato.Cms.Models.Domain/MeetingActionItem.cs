using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain.MeetingManagement;

namespace Nato.Cms.Models.Domain
{
    public class MeetingActionItem : BoldItem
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
        /// True = The meeting is open.
        /// </summary>
        public bool OpenClosed { get; set; }

        /// <summary>
        /// The status of the Meeting Action Item.
        /// Can Either be:
        ///     Discussed
        ///     NotDiscussed
        ///     Revisited
        /// </summary>
        public string Status { get; set; }

        public bool CarryOver { get; set; }

        /// <summary>
        /// Foreign key for an Action Item.
        /// </summary>
        [ForeignKey("ActionItem")]
        public int ActionItemId { get; set; }

        [ForeignKey("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// Nullable as it is either Agenda Meeting and Record of Meeting
        /// </summary>
        [ForeignKey("ReportAgendaItem")]
        public int? ReportAgendaItemId { get; set; }

        /// <summary>
        /// Nullable as it is either Agenda Meeting and Record of Meeting
        /// </summary>
        [ForeignKey("AgendaItem")]
        public int? AgendaItemId { get; set; }

        // FK's:

        public virtual ActionItem ActionItem { get; set; }

        public virtual Meeting Meeting { get; set; }

        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

        public virtual AgendaItem AgendaItem { get; set; }

        public virtual List<ActionItemNations> ListOfNations { get; set; }
    }
}
