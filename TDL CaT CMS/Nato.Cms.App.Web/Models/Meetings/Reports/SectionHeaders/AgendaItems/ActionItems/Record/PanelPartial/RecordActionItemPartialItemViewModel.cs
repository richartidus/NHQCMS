using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.PanelPartial
{
    /// <summary>
    /// View model for an individual <see cref="RecordActionItem"/> within a
    /// <see cref="RecordActionItemPartialViewModel"/>.
    /// </summary>
    public class RecordActionItemPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="recordActionItem">Item the view model will represent.</param>
        public RecordActionItemPartialItemViewModel(RecordActionItem recordActionItem)
        {
            if (recordActionItem == null)
            {
                throw new ArgumentNullException(nameof(recordActionItem));
            }

            Id = recordActionItem.Id;
            FormattedNumber = recordActionItem.FormattedNumber;
            Description = recordActionItem.Description;
            Deadline = recordActionItem.Deadline;
            SilentProcedure = recordActionItem.SilentProcedure;
            Status = recordActionItem.Status;
            State = recordActionItem.State;
        }

        /// <summary>
        /// Gets the database ID of the item.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the formatted number for the item.
        /// </summary>
        /// <remarks>See <see cref="BaseActionItem.FormattedNumber"/> for format.</remarks>
        [DisplayName("Number")]
        public string FormattedNumber { get; private set; }

        /// <summary>
        /// Gets a description of the action to be taken for the item.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets the deadline for the item.
        /// </summary>
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm:ss}Z")]
        public DateTimeOffset Deadline { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the item is under a silent procedure.
        /// </summary>
        [DisplayName("Silent Procedure")]
        public bool SilentProcedure { get; private set; }

        /// <summary>
        /// Gets the current status of the item.
        /// </summary>
        public DiscussionStatus Status { get; private set; }

        /// <summary>
        /// Gets the current state of the item.
        /// </summary>
        public AgendaItemElementState State { get; private set; }
    }
}
