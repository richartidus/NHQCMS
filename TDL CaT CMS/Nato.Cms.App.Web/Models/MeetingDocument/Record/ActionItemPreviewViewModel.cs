using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Record
{
    /// <summary>
    /// View model for <see cref="RecordActionItem"/>s shown in a <see cref="Record"/> preview.
    /// </summary>
    public class ActionItemPreviewViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemPreviewViewModel"/> class.
        /// </summary>
        /// <param name="recordActionItem"><see cref="RecordActionItem"/> to represent.</param>
        public ActionItemPreviewViewModel(RecordActionItem recordActionItem)
        {
            FormattedNumber = recordActionItem.FormattedNumber;
            Description = recordActionItem.Description;
            Actionees = GetFormattedActionees(recordActionItem);
            Deadline = recordActionItem.Deadline.ToString("dd-MMM-yyyy");
            Open = recordActionItem.State == AgendaItemElementState.Open;
            InitialRaising = recordActionItem.IsInitialRaising;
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
        /// Gets a value indicating whether the item is open.
        /// </summary>
        public bool Open { get; }

        /// <summary>
        /// Gets a value indicating whether the item is the initial raising of the item.
        /// </summary>
        public bool InitialRaising { get; }

        /// <summary>
        /// Gets actionees formatted for display in a <see cref="Record"/> preview.
        /// </summary>
        /// <param name="recordActionItem">Item to format actionees of.</param>
        /// <returns>Formatted actionee string to display in view.</returns>
        private static string GetFormattedActionees(RecordActionItem recordActionItem)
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