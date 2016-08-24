using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="Releasability"/> entities.
    /// </summary>
    public class ReleasabilityService : BaseDbEntityService<Releasability>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ReleasabilityService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

    }
}
