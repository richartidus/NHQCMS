using System;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Service for working with <see cref="AgendaAction"/>.
    /// </summary>
    public class AgendaActionService : BaseDbEntityService<AgendaAction>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public AgendaActionService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            PositionalEntityService = new PositionalEntityService<AgendaAction>(unitOfWork);
        }

        /// <summary>
        /// Gets the service for manipulating the positions of <see cref="AgendaAction"/> entities.
        /// </summary>
        public PositionalEntityService<AgendaAction> PositionalEntityService { get; private set; }

        /// <summary>
        /// Deletes an <see cref="AgendaAction"/> from the data store.
        /// </summary>
        /// <param name="agendaAction">Action to delete.</param>
        public void Delete(AgendaAction agendaAction)
        {
            if (agendaAction == null)
            {
                throw new ArgumentNullException(nameof(agendaAction));
            }

            using (var transaction = UnitOfWork.GetRepository<AgendaAction>().BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the action.
                    ReduceHigherPositions(agendaAction);
                    UnitOfWork.GetRepository<AgendaAction>().Delete(agendaAction.Id);

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Updates the position of remaining <see cref="AgendaAction"/> entities after one is deleted.
        /// </summary>
        /// <param name="actionBeingRemoved">The action being deleted.</param>
        private void ReduceHigherPositions(AgendaAction actionBeingRemoved)
        {
            // Get all agenda actions in the same agenda item which have a higher position than the one passed in.
            var higherActions = actionBeingRemoved.AgendaItem.MeetingActions.Where(agendaAction =>
                agendaAction.Position > actionBeingRemoved.Position);

            // Reduce the position of each higher action by one and save.
            foreach (var higherAction in higherActions)
            {
                higherAction.Position--;
                Save(higherAction);
            }
        }
    }
}
