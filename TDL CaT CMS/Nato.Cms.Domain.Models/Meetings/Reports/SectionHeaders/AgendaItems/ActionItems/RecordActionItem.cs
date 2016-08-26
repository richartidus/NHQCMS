using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// A <see cref="BaseActionItem"/> that has been raised within an <see cref="Report"/>.
    /// </summary>
    public class RecordActionItem : BaseActionItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItem"/> class.
        /// </summary>
        /// <param name="id">Database ID for the item.</param>
        public RecordActionItem(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected RecordActionItem()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ReportAgendaItem"/> the item was raised against.
        /// </summary>
        public virtual ReportAgendaItem ReportAgendaItem { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether all actionees are included.
        /// </summary>
        /// <remarks>
        /// Override base property to include additional validation logic that only applies to
        /// <see cref="RecordActionItem"/>.
        /// </remarks>
        public override bool IncludeAllActionees
        {
            get
            {
                return base.IncludeAllActionees;
            }

            set
            {
                if (base.IncludeAllActionees == false
                    && value)
                {
                    // If currently false and changing to true, remove the explicitly included actionees since they
                    // will now be included via this property.
                    RemoveAllExplicitlyIncludedActionees();
                }

                base.IncludeAllActionees = value;
            }
        }

        /// <summary>
        /// Gets or sets the status of the item.
        /// </summary>
        public RecordActionItemStatus Status { get; set; }
            = RecordActionItemStatus.NotDiscussed;

        /// <summary>
        /// Gets or sets the <see cref="RecordActionItemState"/> of the item.
        /// </summary>
        public RecordActionItemState State { get; set; }
            = RecordActionItemState.Open;

        /// <summary>
        /// Gets or sets the responses received by this item.
        /// </summary>
        public virtual ICollection<ActionItemResponse> ActionItemResponses { get; set; }

        /// <summary>
        /// Gets the <see cref="Meeting"/> the item was raised at.
        /// </summary>
        public override Meeting Meeting =>
            ReportAgendaItem.Report_Section_Header.Report.Meeting;

        /// <summary>
        /// Gets a value indicating whether the action item can have responses added to it.
        /// </summary>
        /// <remarks>
        /// - This only checks if the item itself can accept responses. It does not check if the user performing the
        ///   action has permission to respond.
        /// - An action item is accepting responses if:
        ///     1) <see cref="State"/> is open.
        ///     2) <see cref="BaseActionItem.Deadline"/> has not passed.
        ///     3) Associated <see cref="Meeting"/> is open.
        /// </remarks>
        public bool AcceptingResponses =>
            State == RecordActionItemState.Open
            && Deadline >= DateTimeOffset.UtcNow
            && Meeting.Status == MeetingStatus.Open;

        /// <summary>
        /// Gets a value indicating whether item has been discussed.
        /// </summary>
        public bool Discussed => Status == RecordActionItemStatus.Discussed;

        /// <summary>
        /// Self-exempts the passed actionee (<see cref="DocumentOwner"/>) from the item.
        /// </summary>
        /// <param name="actionee">Actionee that is self-exempting.</param>
        /// <remarks>
        /// If actionee is currently in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/> they will be removed.
        /// </remarks>
        public void SelfExemptActionee(DocumentOwner actionee)
        {
            if (actionee == null)
            {
                throw new ArgumentNullException(nameof(actionee));
            }

            // Check if actionee is currently included. Remove if they are.
            if (IncludeAllActionees == false && ExplicitlyIncludedActionees.Contains(actionee))
            {
                RemoveExplicitlyIncludedActionee(actionee);
            }

            // Only exempt if not already exempt.
            if (SelfExemptedActionees.Contains(actionee) == false)
            {
                SelfExemptedActionees.Add(actionee);
            }
        }

        /// <summary>
        /// Includes the passed actionee (<see cref="DocumentOwner"/>) in the item.
        /// </summary>
        /// <param name="actionee">Actionee to include.</param>
        /// <remarks>
        /// If actionee is currently in <see cref="BaseActionItem.SelfExemptedActionees"/> they will be removed.
        /// </remarks>
        public void ExplictlyIncludeActionee(DocumentOwner actionee)
        {
            if (actionee == null)
            {
                throw new ArgumentNullException(nameof(actionee));
            }

            // Only include if not already explicitly included.
            if (ExplicitlyIncludedActionees.Contains(actionee) == false)
            {
                ExplicitlyIncludedActioneesStorage.Add(actionee);
            }
        }

        /// <summary>
        /// Removes an actionee from <see cref="BaseActionItem.ExplicitlyIncludedActionees"/>.
        /// </summary>
        /// <param name="actionee">The actionee to remove.</param>
        public void RemoveExplicitlyIncludedActionee(DocumentOwner actionee)
        {
            ExplicitlyIncludedActioneesStorage.Remove(actionee);
        }

        /// <summary>
        /// Removes all actionees in <see cref="BaseActionItem.ExplicitlyIncludedActionees"/>.
        /// </summary>
        private void RemoveAllExplicitlyIncludedActionees()
        {
            foreach (var explicitlyIncludedActionee in ExplicitlyIncludedActionees.ToList())
            {
                RemoveExplicitlyIncludedActionee(explicitlyIncludedActionee);
            }
        }
    }
}
