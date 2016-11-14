using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Service for working with <see cref="RecordAction"/>.
    /// </summary>
    public class RecordActionService : BaseDbEntityService<RecordAction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordActionService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            PositionalEntityService = new PositionalEntityService<RecordAction>(unitOfWork);
        }

        /// <summary>
        /// Gets the service for manipulating the positions of <see cref="RecordAction"/> entities.
        /// </summary>
        public PositionalEntityService<RecordAction> PositionalEntityService { get; private set; }

        /// <summary>
        /// Updates the <see cref="RecordAction.Status"/> property of an action.
        /// </summary>
        /// <param name="recordAction">The action to update.</param>
        /// <param name="newStatus">The new status for the item.</param>
        public void UpdateStatus(RecordAction recordAction, DiscussionStatus newStatus)
        {
            if (recordAction == null)
            {
                throw new ArgumentNullException(nameof(recordAction));
            }

            recordAction.Status = newStatus;
            Save(recordAction);
        }
    }
}
