using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// A <see cref="ReportSectionHeader"/> that has been raised within an <see cref="Record"/>.
    /// </summary>
    public class ReportSectionHeader : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportSectionHeader"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public ReportSectionHeader(int Id = default(int))
            : base(Id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportSectionHeader"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected ReportSectionHeader()
        {
        }

        /// <summary>
        /// Gets or sets the position of the <see cref="ReportSectionHeader"/> within the <see cref="Record"/>.
        /// </summary>
        public int Position
        {
            get
            {
                return _position;
            }

            set
            {
                if (value <= 0)
                {
                    throw new ModelInvalidException(
                        nameof(Position),
                        $"{nameof(Position)} must be a positive non-zero number.");
                }

                _position = value;
            }
        }

        /// <summary>
        /// Gets or sets the name of the <see cref="ReportSectionHeader"/>.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                // Ensure a non-blank value has been provided.
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException($"{nameof(Name)} cannot be empty.", nameof(Name));
                }

                // Trim any white-space from the value.
                value = value.Trim();

                _name = value;
            }
        }

        /// <summary>
        /// Free text is for storing notes for a given section.
        /// </summary>
        public string FreeText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is to be carried into the next Meeting Agenda.
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the item will be added to the next meeting agenda.
        /// </summary>
        public bool AddToNextAgenda { get; set; }

        /// <summary>
        /// The PK of the Report.
        /// </summary>
        [ForeignKey("Report")]
        public int ReportId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Record"/> the <see cref="ReportSectionHeader"/> was raised against.
        /// </summary>
        public virtual Record Report { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="ReportAgendaItem"/>s associated to the <see cref="ReportSectionHeader"/>.
        /// </summary>
        public virtual ICollection<ReportAgendaItem> ReportAgendaItems { get; set; }

        /// <summary>
        /// Gets a value indicating whether all <see cref="ReportAgendaItem"/>s have been discussed.
        /// </summary>
        public bool AllDiscussed => ReportAgendaItems.All(reportAgendaItem => reportAgendaItem.AllDiscussed);
    }
}
