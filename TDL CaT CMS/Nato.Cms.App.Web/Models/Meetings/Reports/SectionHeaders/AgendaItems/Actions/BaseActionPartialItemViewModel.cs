using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// View model for an individual <see cref="BaseAction"/> within a panel partial.
    /// </summary>
    public class BaseActionPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="action">Action the view model will represent.</param>
        /// <param name="relatedToActionItem">Whether the <see cref="BaseAction"/> is related to a <see cref="BaseActionItem"/>.</param>
        public BaseActionPartialItemViewModel(BaseAction action, bool relatedToActionItem)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            Id = action.Id;
            Position = action.Position;
            Description = action.Description;
            RelatedToActionItem = relatedToActionItem;
            if (action.InheritMeetingsSecurity == false)
            {
                UseMeetingsSecurityClassification = true;
            }
        }

        /// <summary>
        /// Gets the database ID of the action.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the action with the parent agenda item.
        /// </summary>
        public int Position { get; private set; }

        /// <summary>
        /// Gets a description of the action.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="BaseAction"/> is related to a <see cref="BaseActionItem"/>.
        /// </summary>
        public bool RelatedToActionItem { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the action is inheriting the meetings classification and releasability or using explicitly set values.
        /// </summary>
        public bool UseMeetingsSecurityClassification { get; set; }
    }
}
