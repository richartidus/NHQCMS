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
    }
}
