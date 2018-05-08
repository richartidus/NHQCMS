using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NTDLIP
{
    /// <summary>
    /// Service for interacting with <see cref="DataLink"/> entities.
    /// </summary>
    public class DataLinkService : BaseDbEntityService<DataLink>, IDataLinkService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public DataLinkService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
