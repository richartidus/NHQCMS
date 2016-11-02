using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// A <see cref="ReportAgendaItem"/> that has been raised within an <see cref="RecordSectionHeader"/>.
    /// </summary>
    public class ReportAgendaItem : DataStoreEntityBase
    {
        /// <summary>
        /// <see cref="BaseReference.Position"/>/<see cref="BaseAction.Position"/> to use for the first
        /// <see cref="RecordReference"/>/<see cref="RecordAction"/> added to <see cref="ReportAgendaItem"/>.
        /// </summary>
        private const int StartingActionReferencePosition = 1;

        /// <summary>
        /// Member variable for <see cref="Position"/>.
        /// </summary>
        private int _position;

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportAgendaItem"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public ReportAgendaItem(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportAgendaItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected ReportAgendaItem()
        {
        }

        /// <summary>
        /// Gets or sets the position of the <see cref="ReportAgendaItem"/> within the <see cref="RecordSectionHeader"/>.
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
        /// Gets or sets the name of the <see cref="ReportAgendaItem"/>.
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
        /// This indicates that the item in question is not to be carried into the next Meeting Agenda, though
        /// the item will still appear on the view in the Report (but shown as striked through).
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// If this is checked, the item will be added to the next meeting agenda.
        /// </summary>
        public bool AddToNextAgenda { get; set; }

        /// <summary>
        /// The FK relating to a Section Header.
        /// </summary>
        [ForeignKey("Report_Section_Header")]
        public int ReportSectionHeaderId { get; set; }

        [ForeignKey("AgendaItem")]
        public int? AgendaItemId { get; set; }

        /// <summary>
        /// When converting from an Agenda to a Meeting, this is populated to keep track.
        /// </summary>
        public AgendaAgendaItem AgendaItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordSectionHeader"/> the <see cref="ReportAgendaItem"/> was raised against.
        /// </summary>
        public virtual RecordSectionHeader Report_Section_Header { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordReference"/>s associated to the <see cref="ReportAgendaItem"/>.
        /// </summary>
        public virtual ICollection<RecordReference> ReportReferences { get; set; }
            = new List<RecordReference>();

        /// <summary>
        /// Gets or sets the <see cref="RecordAction"/>s associated to the <see cref="ReportAgendaItem"/>.
        /// </summary>
        public virtual ICollection<RecordAction> ReportActions { get; set; }
            = new List<RecordAction>();

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItem"/>s associated to the <see cref="ReportAgendaItem"/>.
        /// </summary>
        public virtual ICollection<RecordActionItem> RecordActionItems { get; set; }
            = new List<RecordActionItem>();

        /// <summary>
        /// Gets a value indicating whether all <see cref="RecordAction"/>s and <see cref="RecordActionItem"/>s have
        /// been discussed.
        /// </summary>
        public bool AllDiscussed =>
            (ReportActions.Any(reportAction => reportAction.Discussed == false) ||
             RecordActionItems.Any(recordActionItem => recordActionItem.Discussed == false)) == false;

        /// <summary>
        /// Gets the next <see cref="BaseAction.Position"/> for a new action being added to
        /// <see cref="ReportActions"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="RecordAction"/> within this item.</returns>
        public int GetNextActionPosition()
        {
            var nextActionPosition = StartingActionReferencePosition;

            if (ReportActions.Any())
            {
                nextActionPosition = ReportActions.Max(agendaAction => agendaAction.Position) + 1;
            }

            return nextActionPosition;
        }

        /// <summary>
        /// Gets the next <see cref="BaseReference.Position"/> for a new reference being added to
        /// <see cref="ReportReferences"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="RecordReference"/> within this item.</returns>
        public int GetNextReferencePosition()
        {
            var nextReferencePosition = StartingActionReferencePosition;

            if (ReportReferences.Any())
            {
                nextReferencePosition = ReportReferences.Max(agendaReference => agendaReference.Position) + 1;
            }

            return nextReferencePosition;
        }
    }
}
