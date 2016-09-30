using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Represents shared properties between all Action Items.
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
        /// Gets or sets the number of this item within the <see cref="Report"/> of <see cref="GetMeetingRaisedAt"/>.
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Gets the formatted <see cref="Number"/> to display for this item.
        /// </summary>
        /// <remarks>
        /// An Action Item is formatted in the following way:
        ///     xx/yy where:
        ///     xx is the <see cref="GetMeetingRaisedAt"/> number where the item was originally raised.
        ///     yy is <see cref="Number"/>.
        /// </remarks>
        public string FormattedNumber => $"{GetMeetingRaisedAt().Number:D2}/{Number:D2}";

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
                if (_includeAllActionees == false
                    && value)
                {
                    // If currently false and changing to true, remove the explicitly included actionees since they
                    // will now be included via this property.
                    RemoveAllExplicitlyIncludedActionees();
                }

                _includeAllActionees = value;
            }
        }

        /// <summary>
        /// Gets or sets a list of actionees (<see cref="DocumentOwner"/>) which have self-exempted from this item.
        /// </summary>
        public virtual ICollection<DocumentOwner> SelfExemptedActionees { get; set; }
            = new List<DocumentOwner>();

        /// <summary>
        /// Gets actionees (<see cref="DocumentOwner"/>) that are included explicitly (not via
        /// <see cref="IncludeAllActionees"/>).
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

                return ExplicitlyIncludedActioneesStorage;
            }
        }

        /// <summary>
        /// Gets or sets a list of actionees (<see cref="DocumentOwner"/>) which have been explicitly included to this item.
        /// </summary>
        /// <remarks>Only used for model-mapping, use <see cref="ExplicitlyIncludedActionees"/> instead.</remarks>
        public virtual ICollection<DocumentOwner> ExplicitlyIncludedActioneesStorage { get; protected set; }
            = new List<DocumentOwner>();

        /// <summary>
        /// Gets or sets the responses received by this item.
        /// </summary>
        public virtual ICollection<ActionItemResponse> ActionItemResponses { get; set; }

        /// <summary>
        /// Gets a value indicating whether the action item can have responses added to it.
        /// </summary>
        public abstract bool AcceptingResponses { get; }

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
        public Meeting GetMeetingRaisedAt()
        {
            var meetingRaisedAt = Meeting;

            if (CarriedOverFrom != null)
            {
                meetingRaisedAt = CarriedOverFrom.GetMeetingRaisedAt();
            }

            return meetingRaisedAt;
        }

        /// <summary>
        /// Gets or sets the <see cref="BaseActionItem"/> that this item carried over.
        /// </summary>
        public virtual BaseActionItem CarriedOverFrom { get; set; }

        /// <summary>
        /// Gets a value indicating whether this instance of the item is the initial raising of the item.
        /// </summary>
        /// <remarks>
        /// Used to determine if this is the initial raising of the item (i.e. this is a newly raised item) or if the
        /// item is a copy of an item from an earlier item.
        /// </remarks>
        public bool IsInitialRaising => Meeting.Id == GetMeetingRaisedAt().Id;

        /// <summary>
        /// Retrieve all of the <see cref="ActionItemResponse"/> items, included those raised at previous meetings,
        /// for an <see cref="BaseActionItem"/>.
        /// </summary>
        /// <returns>Action Item Responses for the provided <see cref="BaseActionItem"/>.</returns>
        public Dictionary<Meeting, List<ActionItemResponse>> GetAllResponses()
        {
            var actionItemResponsesSummary = default(Dictionary<Meeting, List<ActionItemResponse>>);

            // If the action item was carried over, go get the previous responses.
            if (CarriedOverFrom != null)
            {
                actionItemResponsesSummary = CarriedOverFrom.GetAllResponses();
            }
            else
            {
                // We've reached the bottom, create the dictionary.
                actionItemResponsesSummary = new Dictionary<Meeting, List<ActionItemResponse>>();
            }

            // Do we have any response for this meeting?
            if (ActionItemResponses != null && ActionItemResponses.Any())
            {
                if (actionItemResponsesSummary.Keys.Contains(Meeting))
                {
                    actionItemResponsesSummary[Meeting].AddRange(ActionItemResponses);
                }
                else
                {
                    actionItemResponsesSummary.Add(Meeting, ActionItemResponses.ToList());
                }
            }

            return actionItemResponsesSummary;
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
        /// If actionee is currently in <see cref="SelfExemptedActionees"/> they will be removed.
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
        /// Removes an actionee from <see cref="ExplicitlyIncludedActionees"/>.
        /// </summary>
        /// <param name="actionee">The actionee to remove.</param>
        public void RemoveExplicitlyIncludedActionee(DocumentOwner actionee)
        {
            ExplicitlyIncludedActioneesStorage.Remove(actionee);
        }

        /// <summary>
        /// Removes all actionees in <see cref="ExplicitlyIncludedActionees"/>.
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
