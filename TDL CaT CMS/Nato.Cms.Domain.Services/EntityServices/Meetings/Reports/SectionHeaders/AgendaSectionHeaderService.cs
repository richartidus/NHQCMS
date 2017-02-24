using System;
using System.Linq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Service for working with <see cref="AgendaSectionHeader"/> entities.
    /// </summary>
    public class AgendaSectionHeaderService : PositionalEntityService<AgendaSectionHeader>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaSectionHeaderService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public AgendaSectionHeaderService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="AgendaSectionHeader"/> from the data store.
        /// </summary>
        /// <param name="agendaSectionHeader">Item to delete.</param>
        public void Delete(AgendaSectionHeader agendaSectionHeader)
        {
            if (agendaSectionHeader == null)
            {
                throw new ArgumentNullException(nameof(agendaSectionHeader));
            }

            using (var transaction = UnitOfWork.GetRepository<AgendaSectionHeader>().BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the header.
                    ReduceHigherPositions(agendaSectionHeader);
                    UnitOfWork.GetRepository<AgendaSectionHeader>().Delete(agendaSectionHeader.Id);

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
        /// Updates the position of remaining <see cref="AgendaSectionHeader"/> entities after one is deleted.
        /// </summary>
        /// <param name="sectionHeaderBeingRemoved">The header being deleted.</param>
        private void ReduceHigherPositions(AgendaSectionHeader sectionHeaderBeingRemoved)
        {
            // Get all section headers in the same agenda which have a higher position than the one passed in.
            var higherSectionHeaders = sectionHeaderBeingRemoved.Agenda.AgendaSectionHeaders.Where(sectionHeader =>
                sectionHeader.Position > sectionHeaderBeingRemoved.Position);

            // Reduce the position of each higher header by one and save.
            foreach (var higherSectionHeader in higherSectionHeaders)
            {
                higherSectionHeader.Position--;
                Save(higherSectionHeader);
            }
        }
    }
}
