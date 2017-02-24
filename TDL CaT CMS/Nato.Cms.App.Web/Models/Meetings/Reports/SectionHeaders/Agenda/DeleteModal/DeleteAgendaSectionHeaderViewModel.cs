using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.DeleteModal
{
    /// <summary>
    /// View model for deleting an <see cref="AgendaSectionHeader"/>.
    /// </summary>
    public class DeleteAgendaSectionHeaderViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaSectionHeaderViewModel"/> class.
        /// </summary>
        /// <param name="agendaSectionHeader">Header the user is attempting to delete.</param>
        public DeleteAgendaSectionHeaderViewModel(AgendaSectionHeader agendaSectionHeader)
        {
            if (agendaSectionHeader == null)
            {
                throw new ArgumentNullException(nameof(agendaSectionHeader));
            }

            Id = agendaSectionHeader.Id;
            Name = agendaSectionHeader.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteAgendaSectionHeaderViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteAgendaSectionHeaderViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaSectionHeader"/> being deleted.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the name of the header.
        /// </summary>
        public string Name { get; private set; }
    }
}
