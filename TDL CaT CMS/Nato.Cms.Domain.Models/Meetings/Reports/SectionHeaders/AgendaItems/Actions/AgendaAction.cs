using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.MeetingManagement;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    public class AgendaAction
        : BoldItem,
            IAgendaModel
    {
        protected AgendaAction()
        {
        }

        /// <summary>
        /// The Id is within the base class, though normally private, it can be set on construction.
        /// </summary>
        /// <param name="Id">The Id which should be set if we want to update an existing item within the database.</param>
        public AgendaAction(int Id = default(int))
            : base(Id)
        {
        }

        /// <summary>
        /// Long description of the action as shown on the view.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// The order in which the action should appear relative to the other Action items.
        /// </summary>
        public int Position { get; set; }

        #region object links

        /// <summary>
        /// Foreign key - Action belongs to an Agenda Item.
        /// </summary>
        public virtual AgendaItem Agenda_Item { get; set; }

        /// <summary>
        /// Allows us to access the Section Headers Foreign Key.
        /// </summary>
        [ForeignKey("Agenda_Item")]
        public int Agenda_Item_Id { get; set; }

        #endregion
    }
}
