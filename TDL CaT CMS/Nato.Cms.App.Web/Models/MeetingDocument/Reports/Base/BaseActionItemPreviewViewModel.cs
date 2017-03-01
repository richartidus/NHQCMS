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
            Description = actionItem.Description;
            Actionees = GetFormattedActionees(actionItem);
            Deadline = actionItem.Deadline.ToString("dd-MMM-yyyy");
            InitialRaising = actionItem.IsInitialRaising;
        }

        /// <summary>
        /// Gets the formatted number for the item.
        /// </summary>
        public string FormattedNumber { get; }

        /// <summary>
        /// Gets the description for the item.
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// Gets the actionees for the item.
        /// </summary>
        public string Actionees { get; }

        /// <summary>
        /// Gets the deadline for the item.
        /// </summary>
        public string Deadline { get; }

        /// <summary>
        /// Gets a value indicating whether the item is the initial raising of the item.
        /// </summary>
        public bool InitialRaising { get; }

        /// <summary>
        /// Gets actionees formatted for display in a <see cref="Record"/> preview.
        /// </summary>
        /// <param name="recordActionItem">Item to format actionees of.</param>
        /// <returns>Formatted actionee string to display in view.</returns>
        private static string GetFormattedActionees(TActionItem recordActionItem)
        {
            var formattedActionees = "Nations and SCs";
            if (recordActionItem.IncludeAllActionees == false)
            {
                formattedActionees = string.Join(
                    ", ",
                    recordActionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Abbreviation).ToArray());
            }

            return formattedActionees;
        }
    }
}