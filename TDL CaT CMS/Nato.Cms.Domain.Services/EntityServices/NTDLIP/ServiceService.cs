using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NTDLIP
{
    /// <summary>
    /// Service for interacting with <see cref="Service"/> entities.
    /// </summary>
    public class ServiceService : BaseDbEntityService<Service>, IServiceService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ServiceService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}