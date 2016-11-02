using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Service for working with <see cref="RecordAgendaItem"/> entities.
    /// </summary>
    public class ReportAgendaItemService : BaseDbEntityService<RecordAgendaItem>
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
