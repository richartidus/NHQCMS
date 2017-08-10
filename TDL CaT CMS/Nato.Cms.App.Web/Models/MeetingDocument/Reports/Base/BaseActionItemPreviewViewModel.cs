using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Base view model for <see cref="BaseActionItem"/>s shown in a meeting report previews.
    /// </summary>
    /// <typeparam name="TActionItem">Type of action item the view model represents.</typeparam>
    public abstract class BaseActionItemPreviewViewModel<TActionItem> : IActionItemPreviewModel
        where TActionItem : BaseActionItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionItemPreviewViewModel{T}"/> class.
        /// </summary>
        /// <param name="actionItem"><see cref="BaseActionItem"/> to represent.</param>
        protected BaseActionItemPreviewViewModel(TActionItem actionItem)
        {
            FormattedNumber = actionItem.FormattedNumber;
            InitialDescription = actionItem.Description;
            ActualDescription = actionItem.Description;
            InitialActionees = GetFormattedActionees(actionItem);
            ActualActionees = GetFormattedActionees(actionItem);
            SelfExemptActionees = GetFormattedSelfExemptActionees(actionItem);
            InitialDeadline = actionItem.Deadline.ToString("dd-MMM-yyyy");
            ActualDeadline = actionItem.Deadline.ToString("dd-MMM-yyyy");
            InitialRaising = actionItem.IsInitialRaising;
        }

        /// <summary>
        /// Gets the formatted number for the item.
        /// </summary>
        public string FormattedNumber { get; }

        /// <summary>
        /// Gets or sets the intial description for the item.
        /// </summary>
        public string InitialDescription { get; protected set; }

        /// <summary>
        /// Gets the actual description for the item.
        /// </summary>
        public string ActualDescription { get; }

        /// <summary>
        /// Gets or sets the initial actionees for the item.
        /// </summary>
        public string InitialActionees { get; protected set; }

        /// <summary>
        /// Gets the actual actionees for the item.
        /// </summary>
        public string ActualActionees { get; }

        /// <summary>
        /// Gets or sets the self exempt actionees for the item.
        /// </summary>
        public string SelfExemptActionees { get; protected set; }

        /// <summary>
        /// Gets or sets the initial deadline for the item.
        /// </summary>
        public string InitialDeadline { get; protected set; }

        /// <summary>
        /// Gets the actual deadline for the item.
        /// </summary>
        public string ActualDeadline { get; }

        /// <summary>
        /// Gets a value indicating whether the item is the initial raising of the item.
        /// </summary>
        public bool InitialRaising { get; }

        /// <summary>
        /// Gets actionees formatted for display in a <see cref="Record"/> preview.
        /// </summary>
        /// <param name="actionItem">Item to format actionees of.</param>
        /// <returns>Formatted actionee string to display in view.</returns>
        protected static string GetFormattedActionees(BaseActionItem actionItem)
        {
            var formattedActionees = "Nations and SCs";
            if (actionItem.IncludeAllActionees == false)
            {
                formattedActionees = string.Join(
                    ", ",
                    actionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Abbreviation).ToArray());
            }

            return formattedActionees;
        }

        /// <summary>
        /// Gets self exempted actionees formatted for display in a <see cref="Record"/> preview.
        /// </summary>
        /// <param name="actionItem">Item to format actionees of.</param>
        /// <returns>Formatted self exempt actionee string to display in view.</returns>
        protected static string GetFormattedSelfExemptActionees(BaseActionItem actionItem)
        {
            // Calculate Self Exempt actionees.
            var selfExemptActionees = "No Self-Exempt";
            if (actionItem.SelfExemptedActionees.Any() && actionItem.SelfExemptedActionees != null)
            {
                selfExemptActionees = string.Join(", ", actionItem.SelfExemptedActionees.Select(actionee => actionee.Abbreviation).ToArray());
            }

            return selfExemptActionees;
        }
    }
}