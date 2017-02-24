using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports
{
    /// <summary>
    /// Service for working with <see cref="Agenda"/>.
    /// </summary>
    public class AgendaService : BaseDbEntityService<Agenda>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public AgendaService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
