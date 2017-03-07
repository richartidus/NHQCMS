using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.DeleteModal
{
    /// <summary>
    /// View model for deleting an <see cref="AgendaActionItem"/>.
    /// </summary>
    public class DeleteAgendaActionItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaActionItemViewModel"/> class.
        /// </summary>
        /// <param name="agendaActionItem">Item the user is attempting to delete.</param>
        public DeleteAgendaActionItemViewModel(AgendaActionItem agendaActionItem)
        {
            Id = agendaActionItem.Id;
            FormattedNumber = agendaActionItem.FormattedNumber;
            Description = agendaActionItem.Description;
            Deadline = agendaActionItem.Deadline;
            SilenceProcedure = agendaActionItem.SilenceProcedure;
            AgendaAgendaItemId = agendaActionItem.AgendaAgendaItem.Id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaActionItemViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteAgendaActionItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaActionItem"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the formatted number for the item.
        /// </summary>
        /// <remarks>See <see cref="BaseActionItem.FormattedNumber"/> for format.</remarks>
        [DisplayName("Number")]
        public string FormattedNumber { get; private set; }

        /// <summary>
        /// Gets the description of the action for the item.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets the date and time the item must be completed by.
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm:ss}Z")]
        public DateTimeOffset Deadline { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the item is a silence procedure.
        /// </summary>
        [DisplayName("Silence Procedure")]
        public bool SilenceProcedure { get; private set; }

        /// <summary>
        /// Gets the ID of the <see cref="AgendaAgendaItem"/> the item belongs to.
        /// </summary>
        public int AgendaAgendaItemId { get; }
    }
}
