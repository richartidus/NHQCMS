using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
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
        public void UpdateStatus(RecordActionItem recordActionItem, DiscussionStatus newStatus)
        {
            if (recordActionItem == null)
            {
                throw new ArgumentNullException(nameof(recordActionItem));
            }

            recordActionItem.Status = newStatus;
            Save(recordActionItem);
        }

        /// <summary>
        /// Validates an <see cref="RecordActionItem"/> before saving to the data store.
        /// </summary>
        /// <param name="entity">Model being validated</param>
        /// <param name="modelErrors">Dictionary to add model errors to.</param>
        protected override void Validate(RecordActionItem entity, Dictionary<string, string> modelErrors)
        {
            // Ensure that at least one actionee is included, either via IncludeAllActionees or an explicit inclusion.
            if (entity.IncludeAllActionees == false
                && entity.ExplicitlyIncludedActionees.Any() == false)
            {
                modelErrors.Add(string.Empty, "At least one actionee must be included.");
            }
        }
    }
}
