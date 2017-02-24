using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.UpdateModal
{
    /// <summary>
    /// View model for updating an <see cref="AgendaSectionHeader"/>.
    /// </summary>
    public class UpdateAgendaSectionHeaderViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaSectionHeaderViewModel"/> class.
        /// </summary>
        /// <param name="agendaSectionHeader">Header being updated.</param>
        public UpdateAgendaSectionHeaderViewModel(AgendaSectionHeader agendaSectionHeader)
        {
            if (agendaSectionHeader == null)
            {
                throw new ArgumentNullException(nameof(agendaSectionHeader));
            }

            Id = agendaSectionHeader.Id;
            Name = agendaSectionHeader.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaSectionHeaderViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public UpdateAgendaSectionHeaderViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="AgendaSectionHeader"/> being edited.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name for the header.
        /// </summary>
        [Required]
        public string Name { get; set; }
    }
}
