using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems
{
    /// <summary>
    /// Service for working with <see cref="AgendaItem"/> entities.
    /// </summary>
    public class AgendaAgendaItemService : BaseDbEntityService<AgendaItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaAgendaItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public AgendaAgendaItemService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
