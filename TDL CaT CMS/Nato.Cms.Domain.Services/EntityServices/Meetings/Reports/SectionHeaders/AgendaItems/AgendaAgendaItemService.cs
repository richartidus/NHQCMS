using System;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Service for working with <see cref="AgendaAgendaItem"/> entities.
    /// </summary>
    public class AgendaAgendaItemService : PositionalEntityService<AgendaAgendaItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAgendaItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public AgendaAgendaItemService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="AgendaAgendaItem"/> from the data store.
        /// </summary>
        /// <param name="agendaAgendaItem">Item to delete.</param>
        public void Delete(AgendaAgendaItem agendaAgendaItem)
        {
            if (agendaAgendaItem == null)
            {
                throw new ArgumentNullException(nameof(agendaAgendaItem));
            }

            using (var transaction = UnitOfWork.GetRepository<AgendaAgendaItem>().BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the item.
                    ReduceHigherPositions(agendaAgendaItem);
                    UnitOfWork.GetRepository<AgendaAgendaItem>().Delete(agendaAgendaItem.Id);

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
        /// Updates the position of remaining <see cref="AgendaAgendaItem"/> entities after one is deleted.
        /// </summary>
        /// <param name="agendaItemBeingRemoved">The item being deleted.</param>
        private void ReduceHigherPositions(AgendaAgendaItem agendaItemBeingRemoved)
        {
            // Get all agenda items in the same section header which have a higher position than the one passed in.
            var higherAgendaItems = agendaItemBeingRemoved.AgendaSectionHeader.AgendaAgendaItems.Where(agendaItem =>
                agendaItem.Position > agendaItemBeingRemoved.Position);

            // Reduce the position of each higher item by one and save.
            foreach (var higherAgendaItem in higherAgendaItems)
            {
                higherAgendaItem.Position--;
                Save(higherAgendaItem);
            }
        }
    }
}
