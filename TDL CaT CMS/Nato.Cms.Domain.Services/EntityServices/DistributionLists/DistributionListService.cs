using Nato.Cms.Domain.Models.DistributionLists;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.DistributionLists
{
    /// <summary>
    /// Service for working with <see cref="DistributionList"/> entities.
    /// </summary>
    public class DistributionListService : BaseDbEntityService<DistributionList>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public DistributionListService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
