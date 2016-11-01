using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// A <see cref="RecordAction"/> that has been raised within an <see cref="Report"/>.
    /// </summary>
    public class RecordAction : BaseAction
    {
        /// <summary>
        /// Member variable for <see cref="Comments"/>.
        /// </summary>
        private string _comments;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAction"/> class.
        /// </summary>
        /// <param name="id">Database ID for the action.</param>
        public RecordAction(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordAction"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordAction()
        {
        }

        /// <summary>
        /// Gets or sets any comments raised against the action during a meeting.
        /// </summary>
        /// <remarks>Null if no comments have been provided.</remarks>
        public string Comments
        {
            get
            {
                return _comments;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    // Set value to null if white space (since no comment was specified).
                    value = null;
                }
                else
                {
                    // A value was provided, trim any trailing white space.
                    value = value.Trim();
                }

                _comments = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the action was raised at.
        /// </summary>
        public override Meeting Meeting => ReportAgendaItem.Report_Section_Header.Report.Meeting;

        /// <summary>
        /// Gets or sets the status of the action.
        /// </summary>
        public DiscussionStatus Status { get; set; }
            = DiscussionStatus.NotDiscussed;

        /// <summary>
        /// Gets or sets the <see cref="AgendaItemElementState"/> of the action.
        /// </summary>
        public AgendaItemElementState State { get; set; }
            = AgendaItemElementState.Open;

        /// <summary>
        /// Gets or sets the <see cref="ReportAgendaItem"/> the action was raised against.
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItem"/> the action was raised against.
        /// </summary>
        public virtual RecordActionItem RecordActionItem { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItem"/>s associated to the action.
        /// </summary>
        public virtual ICollection<RecordActionItem> RecordActionItems { get; set; }
            = new List<RecordActionItem>();

        /// <summary>
        /// Gets a value indicating whether item has been discussed.
        /// </summary>
        public bool Discussed => Status == DiscussionStatus.Discussed;
    }
}
