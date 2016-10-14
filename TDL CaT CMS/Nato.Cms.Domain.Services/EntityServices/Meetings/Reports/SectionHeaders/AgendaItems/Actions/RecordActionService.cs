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
        }

        /// <summary>
        /// Swaps the <see cref="BaseAction.Position"/> values of two <see cref="RecordAction"/> entities.
        /// </summary>
        /// <param name="actionA">First <see cref="RecordAction"/> to swap.</param>
        /// <param name="actionB">Second <see cref="RecordAction"/> to swap.</param>
        public void SwapPositions(RecordAction actionA, RecordAction actionB)
        {
            if (actionA == null)
            {
                throw new ArgumentNullException(nameof(actionA));
            }

            if (actionB == null)
            {
                throw new ArgumentNullException(nameof(actionB));
            }

            // Ensure actions are part of the same agenda item.
            if (actionA.ReportAgendaItem.Id != actionB.ReportAgendaItem.Id)
            {
                throw new DifferentAgendaItemException<BaseAction>(actionA, actionB);
            }

            // Store the action A position since it will be overwritten with the position of action B.
            var initialPositionActionA = actionA.Position;

            // Swap the positions.
            actionA.Position = actionB.Position;
            actionB.Position = initialPositionActionA;

            // Save the changes to the data store.
            Save(actionA);
            Save(actionB);
        }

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
