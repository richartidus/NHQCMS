using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices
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
