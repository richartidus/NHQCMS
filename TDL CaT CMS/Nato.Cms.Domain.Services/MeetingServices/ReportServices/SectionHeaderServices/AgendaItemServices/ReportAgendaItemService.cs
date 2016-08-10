using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;

namespace Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices
{
    /// <summary>
    /// Service for working with <see cref="ReportAgendaItem"/> entities.
    /// </summary>
    public class ReportAgendaItemService : IReportAgendaItemService
    {
        /// <summary>
        /// Repository to access <see cref="ReportAgendaItem"/> entities.
        /// </summary>
        private readonly GenericRepository<ReportAgendaItem> _reportAgendaItemRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportAgendaItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public ReportAgendaItemService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _reportAgendaItemRepository = unitOfWork.GetRepository<ReportAgendaItem>();
        }

        /// <summary>
        /// Gets an active (unarchived) <see cref="ReportAgendaItem"/> from the repository.
        /// </summary>
        /// <param name="id">Data store ID of the entity to retrieve.</param>
        /// <returns>Retrieved entity.</returns>
        public ReportAgendaItem GetActiveReportAgendaItem(int id)
        {
            var reportAgendaItem = _reportAgendaItemRepository.Get(id);

            if (reportAgendaItem.Archived)
            {
                throw new EntityArchivedException(reportAgendaItem);
            }

            return reportAgendaItem;
        }
    }
}
