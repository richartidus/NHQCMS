using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// This Model extends the AgendaItem Model as functionality is added to the model in the Report.
    /// </summary>
    public class ReportAgendaItem : DataStoreEntityBase
    {
        /// <summary>
        /// <see cref="BaseActionItem.Number"/> to use for the first <see cref="RecordActionItem"/> added to
        /// <see cref="RecordActionItems"/>.
        /// </summary>
        private const int StartingRecordActionItemNumber = 1;

        /// <summary>
        /// Member variable for <see cref="Name"/>
        /// </summary>
        private string m_Name = string.Empty;

        protected ReportAgendaItem()
        {
        }

        public ReportAgendaItem(int Id = default(int))
            : base(Id)
        {
        }

        /// <summary>
        /// This indicates that the item in question is not to be carried into the next Meeting Agenda, though
        /// the item will still appear on the view in the Report (but shown as striked through).
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// The name of the Section Header(s) as visible in the drop down menu on the view.
        /// Throws:
        ///         ArgumentNullException on null values of m_Name.
        ///         ArgumentException on empty string values of m_Name.
        /// </summary>
        public string Name
        {
            get
            {
                // Fetch the private member and return it.
                return m_Name;
            }

            set
            {
                if (value == null)
                {
                    // Make sure that we are actually being passed a value.
                    throw new ArgumentNullException("Section Header null");
                }

                if (string.IsNullOrWhiteSpace(value))
                {
                    // Check If the string is being accessed without first being set.
                    throw new ArgumentException("Section Header Blank");
                }

                value = value.Trim(); // Get rid of the white space from the start and end of the input data.

                m_Name = value; // If all is good, return the value.
            }
        }

        /// <summary>
        /// The reiterative position of a Section Header when displayed on the view.
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Free text is for storing notes for a given section.
        /// </summary>
        public string FreeText { get; set; }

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
        /// An Agenda Item has many Section Headers.
        /// </summary>
        public virtual ReportSectionHeader Report_Section_Header { get; set; }

        /// <summary>
        /// An Agenda Item can have many Report References.
        /// </summary>
        public virtual ICollection<ReportReference> ReportReferences { get; set; }

        /// <summary>
        /// An Agenda Item can have many Report Actions.
        /// </summary>
        public virtual ICollection<ReportAction> ReportActions { get; set; }

        /// <summary>
        /// When converting from an Agenda to a Meeting, this is populated to keep track.
        /// </summary>
        public AgendaItem AgendaItem { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="RecordActionItem"/> that belong to this agenda item.
        /// </summary>
        public virtual ICollection<RecordActionItem> RecordActionItems { get; set; }

        /// <summary>
        /// Gets a value indicating whether all <see cref="ReportAction"/>s and <see cref="RecordActionItem"/>s have
        /// been discussed.
        /// </summary>
        public bool AllDiscussed =>
            (ReportActions.Any(reportAction => reportAction.Discussed == false) ||
             RecordActionItems.Any(recordActionItem => recordActionItem.Discussed == false)) == false;

        /// <summary>
        /// Gets the next <see cref="BaseActionItem.Number"/> for a new item being added to
        /// <see cref="RecordActionItem"/>.
        /// </summary>
        /// <param name="meetingRaisingAt">The <see cref="Meeting"/> the item is being raised at.</param>
        /// <returns>Number to use for a new <see cref="RecordActionItem"/>.</returns>
        public int GetNextRecordActionItemNumber(Meeting meetingRaisingAt)
        {
            var nextActionItemNumber = StartingRecordActionItemNumber;
            var itemsRaisedAtSameMeeting = RecordActionItems
                .Where(recordActionItem => recordActionItem.MeetingRaisedAt.Id == meetingRaisingAt.Id)
                .ToList();

            if (itemsRaisedAtSameMeeting.Any())
            {
                nextActionItemNumber = itemsRaisedAtSameMeeting.Max(recordActionItem => recordActionItem.Number) + 1;
            }

            return nextActionItemNumber;
        }
    }
}
