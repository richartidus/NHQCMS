using System;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Service for working with <see cref="RecordActionItem"/>.
    /// </summary>
    public class RecordActionItemService : BaseDbEntityService<RecordActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordActionItemService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Updates the <see cref="RecordActionItem.Status"/> property of an item.
        /// </summary>
        /// <param name="recordActionItem">The item to update.</param>
        /// <param name="newStatus">The new status for the item.</param>
        public void UpdateStatus(RecordActionItem recordActionItem, RecordActionItemStatus newStatus)
        {
            if (recordActionItem == null)
            {
                throw new ArgumentNullException(nameof(recordActionItem));
            }

            recordActionItem.Status = newStatus;
            Save(recordActionItem);
        }
    }
}
