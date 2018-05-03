using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NTDLIP
{
    /// <summary>
    /// Service for interacting with <see cref="Platform"/> entities.
    /// </summary>
    public class PlatformService : BaseDbEntityService<Platform>, IPlatformService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public PlatformService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
