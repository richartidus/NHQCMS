using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NTDLIP
{
    /// <summary>
    /// Service for interacting with <see cref="PlatformRole"/> entities.
    /// </summary>
    public class PlatformRoleService : BaseDbEntityService<PlatformRole>, IPlatformRoleService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformRoleService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public PlatformRoleService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}