using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NTDLIP
{
    /// <summary>
    /// Service for interacting with <see cref="DataLinkImplementationPriority"/> entities.
    /// </summary>
    public class PriorityService : BaseDbEntityService<DataLinkImplementationPriority>, IPriorityService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PriorityService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public PriorityService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}

