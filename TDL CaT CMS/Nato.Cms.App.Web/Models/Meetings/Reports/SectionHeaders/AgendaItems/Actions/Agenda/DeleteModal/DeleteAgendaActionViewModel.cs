using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.DeleteModal
{
    /// <summary>
    /// View model for deleting an <see cref="AgendaAction"/>.
    /// </summary>
    public class DeleteAgendaActionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaActionViewModel"/> class.
        /// </summary>
        /// <param name="agendaAction">Action the user is attempting to delete.</param>
        public DeleteAgendaActionViewModel(AgendaAction agendaAction)
        {
            if (agendaAction == null)
            {
                throw new ArgumentNullException(nameof(agendaAction));
            }

            Id = agendaAction.Id;
            Description = agendaAction.Description;
            AgendaAgendaItemId = agendaAction.AgendaAgendaItem.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaActionViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteAgendaActionViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaAction"/> being deleted.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the description of the action.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets the ID of the <see cref="AgendaAgendaItem"/> the action belongs to.
        /// </summary>
        public int AgendaAgendaItemId { get; }
    }
}
