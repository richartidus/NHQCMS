using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents an Action Item raised at a <see cref="Meeting"/>.
    /// </summary>
    public class ActionItem : DataStoreEntityBase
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
        /// Initializes a new instance of the <see cref="ActionItem"/> class.
        /// </summary>
        /// <param name="id">Database ID for the Action Item.</param>
        public ActionItem(int id = default(int))
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected ActionItem()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Report"/> this action item belongs to.
        /// </summary>
        /// <remarks>Used for column annotations only.</remarks>
        public int ReportId { get; protected set; }

        /// <summary>
        /// Gets or sets the <see cref="Report"/> the item was raised against.
        /// </summary>
        public virtual Report Report { get; set; }

        /// <summary>
        /// Gets or sets the number of this item within the <see cref="Report"/>.
        /// </summary>
        public uint Number { get; set; }

        /// <summary>
        /// Gets the formatted <see cref="Number"/> to display for this item.
        /// </summary>
        /// <remarks>
        /// An Action Item is formatted in the following way:
        ///     xx/yy where:
        ///     xx is the <see cref="Meeting.Number"/> the item was raised at.
        ///     yy is the <see cref="Number"/>.
        /// </remarks>
        public string FormattedNumber => $"{Report.Meeting.Number:D2}/{Number:D2}";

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
        /// Gets or sets the list of all actionees associated with the item.
        /// </summary>
        public virtual ICollection<ActionItemActionees> Actionees { get; set; }

        /// <summary>
        /// Gets <see cref="Actionees"/> that are included.
        /// </summary>
        public IEnumerable<DocumentOwner> IncludedActionees
        {
            get
            {
                return Actionees
                    .Where(actionee => actionee.InclusionType == ActioneeInclusionType.Included)
                    .Select(actionee => actionee.Actionee);
            }
        }

        /// <summary>
        /// Gets <see cref="Actionees"/> that are exempt.
        /// </summary>
        public IEnumerable<DocumentOwner> ExemptActionees
        {
            get
            {
                return Actionees
                    .Where(actionee => actionee.InclusionType == ActioneeInclusionType.Exempt)
                    .Select(actionee => actionee.Actionee);
            }
        }
    }
}
