using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Represents an Action Item raised at a <see cref="Meeting"/>.
    /// </summary>
    public abstract class BaseActionItem : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for <see cref="Action"/>.
        /// </summary>
        private string _action;

        /// <summary>
        /// Member variable for <see cref="Deadline"/>.
        /// </summary>
        private DateTimeOffset _deadline;

        /// <summary>
        /// Member variable for <see cref="IncludeAllActionees"/>.
        /// </summary>
        private bool _includeAllActionees;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionItem"/> class.
        /// </summary>
        /// <param name="id">Database ID for the Action Item.</param>
        protected BaseActionItem(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected BaseActionItem()
        {
        }

        /// <summary>
        /// Gets or sets the number of this item within the <see cref="Report"/> of the <see cref="Meeting"/> the item
        /// was raised at.
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Gets the formatted <see cref="Number"/> to display for this item.
        /// </summary>
        /// <remarks>
        /// An Action Item is formatted in the following way:
        ///     xx/yy where:
        ///     xx is the <see cref="MeetingRaisedAt"/> number where the item was originally raised.
        ///     yy is <see cref="Number"/>.
        /// </remarks>
        public string FormattedNumber => $"{MeetingRaisedAt.Number:D2}/{Number:D2}";

        /// <summary>
        /// Gets or sets the description of the action to be taken.
        /// </summary>
        public string Action
        {
            get
            {
                return _action;
            }

            set
            {
                // Ensure a non-blank value has been provided.
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException($"{nameof(Action)} cannot be empty.", nameof(Action));
                }

                // Trim any white-space and store the value.
                _action = value.Trim();
            }
        }

        /// <summary>
        /// Gets or sets the deadline that the action must be completed by.
        /// </summary>
        public DateTimeOffset Deadline
        {
            get
            {
                return _deadline;
            }

            set
            {
                // Ensure a default value has not been provided (ensure a date has actually been set).
                if (value == default(DateTimeOffset))
                {
                    throw new ArgumentException(
                        $"{nameof(Deadline)} cannot be a default {nameof(DateTimeOffset)}.",
                        nameof(Deadline));
                }

                _deadline = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this item is under a silence procedure.
        /// </summary>
        public bool SilentProcedure { get; set; }

        /// <summary>
        /// Gets or sets the status of the item.
        /// </summary>
        public ActionItemStatus Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether all actionees are included.
        /// </summary>
        public bool IncludeAllActionees
        {
            get
            {
                return _includeAllActionees;
            }

            set
            {
                if (value)
                {
                    // If setting to true, remove the explicitly included actionees since they will now be included via
                    // this property.
                    RemoveAllExplicitlyIncludedActionees();
                }

                _includeAllActionees = value;
            }
        }

        /// <summary>
        /// Gets or sets the list of all actionees associated with the item.
        /// </summary>
        public virtual ICollection<ActionItemActionee> Actionees { get; set; }
            = new List<ActionItemActionee>();

        /// <summary>
        /// Gets <see cref="Actionees"/> that are included explicitly (not via <see cref="IncludeAllActionees"/>).
        /// </summary>
        public IEnumerable<DocumentOwner> ExplicitlyIncludedActionees
        {
            get
            {
                if (IncludeAllActionees)
                {
                    // If all actionees are included there are no explicit inclusions and this property should not be
                    // used, so throw.
                    throw new IncludesAllActioneesException(
                        $"Cannot use {nameof(ExplicitlyIncludedActionees)} when {nameof(IncludeAllActionees)} is true.");
                }

                return Actionees
                    .Where(actionee => actionee.InclusionType == ActioneeInclusionType.ExplictlyIncluded)
                    .Select(actionee => actionee.Actionee);
            }
        }

        /// <summary>
        /// Gets <see cref="Actionees"/> that have self-exempted themselves from the item.
        /// </summary>
        public IEnumerable<DocumentOwner> SelfExemptedActionees
        {
            get
            {
                return Actionees
                    .Where(actionee => actionee.InclusionType == ActioneeInclusionType.SelfExempt)
                    .Select(actionee => actionee.Actionee);
            }
        }

        /// <summary>
        /// Gets the <see cref="Meeting"/> this instance of the item belongs to.
        /// </summary>
        /// <remarks>
        /// Abstract since child classes navigate back to the <see cref="Meeting"/> in different ways.
        /// </remarks>
        public abstract Meeting Meeting { get; }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> the item was originally raised at.
        /// </summary>
        public virtual Meeting MeetingRaisedAt { get; set; }

        /// <summary>
        /// Gets a value indicating whether this instance of the item is the initial raising of the item.
        /// </summary>
        /// <remarks>
        /// Used to determine if this is the initial raising of the item (i.e. this is a newly raised item) or if the
        /// item is a copy of an item from an earlier item.
        /// </remarks>
        public bool IsInitialRaising => Meeting.Id == MeetingRaisedAt.Id;

        /// <summary>
        /// Gets a value indicating whether the action item can have responses added to it.
        /// </summary>
        /// <remarks>
        /// - This only checks if the item itself can accept responses. It does not check if the user performing the
        ///   action has permission to respond.
        /// - An action item is accepting responses if:
        ///     1) <see cref="Status"/> is open.
        ///     2) <see cref="Deadline"/> has not passed.
        ///     3) Associated <see cref="Meeting"/> is open.
        /// </remarks>
        public bool AcceptingResponses =>
            Status == ActionItemStatus.Open
            && Deadline >= DateTimeOffset.UtcNow
            && Meeting.Status == MeetingStatus.Open;

        /// <summary>
        /// Includes the passed actionee (<see cref="DocumentOwner"/>) in the item.
        /// </summary>
        /// <param name="actionee">Actionee to include.</param>
        /// <remarks>If actionee is currently in <see cref="SelfExemptedActionees"/> they will be removed.</remarks>
        public void ExplictlyIncludeActionee(DocumentOwner actionee)
        {
            if (actionee == null)
            {
                throw new ArgumentNullException(nameof(actionee));
            }

            // Check if actionee is currently self-exempt. Remove from actionees if they have.
            if (SelfExemptedActionees.Contains(actionee))
            {
                RemoveActionee(actionee);
            }

            // Only include if not already explicitly included.
            if (ExplicitlyIncludedActionees.Contains(actionee) == false)
            {
                Actionees.Add(new ActionItemActionee(this, actionee, ActioneeInclusionType.ExplictlyIncluded));
            }
        }

        /// <summary>
        /// Self-exempts the passed actionee (<see cref="DocumentOwner"/>) from the item.
        /// </summary>
        /// <param name="actionee">Actionee that is self-exempting.</param>
        /// <remarks>
        /// If actionee is currently in <see cref="ExplicitlyIncludedActionees"/> they will be removed.
        /// </remarks>
        public void SelfExemptActionee(DocumentOwner actionee)
        {
            if (actionee == null)
            {
                throw new ArgumentNullException(nameof(actionee));
            }

            // Check if actionee is currently included. Remove if they are.
            if (ExplicitlyIncludedActionees.Contains(actionee))
            {
                RemoveActionee(actionee);
            }

            // Only exempt if not already exempt.
            if (SelfExemptedActionees.Contains(actionee) == false)
            {
                Actionees.Add(new ActionItemActionee(this, actionee, ActioneeInclusionType.SelfExempt));
            }
        }

        /// <summary>
        /// Removes an actionee from <see cref="Actionees"/>.
        /// </summary>
        /// <param name="actionee">The actionee to remove.</param>
        private void RemoveActionee(DocumentOwner actionee)
        {
            var actionItemActioneeToRemove = Actionees.Single(actionItemActionee =>
                actionItemActionee.Actionee.Id == actionee.Id);
            Actionees.Remove(actionItemActioneeToRemove);
        }

        /// <summary>
        /// Removes all <see cref="ExplicitlyIncludedActionees"/> from <see cref="Actionees"/>.
        /// </summary>
        private void RemoveAllExplicitlyIncludedActionees()
        {
            foreach (var explicitlyIncludedActionee in ExplicitlyIncludedActionees.ToList())
            {
                RemoveActionee(explicitlyIncludedActionee);
            }
        }
    }
}
