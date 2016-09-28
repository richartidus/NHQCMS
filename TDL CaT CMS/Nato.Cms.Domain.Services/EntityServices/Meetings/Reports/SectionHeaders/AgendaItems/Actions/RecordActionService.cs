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
    }
}
