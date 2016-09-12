using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Service for working with <see cref="ReportAgendaItem"/> entities.
    /// </summary>
    public class ReportAgendaItemService : BaseDbEntityService<ReportAgendaItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportAgendaItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public ReportAgendaItemService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
