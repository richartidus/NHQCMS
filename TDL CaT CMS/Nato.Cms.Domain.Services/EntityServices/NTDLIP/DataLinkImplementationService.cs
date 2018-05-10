using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.NTDLIP
{
    /// <summary>
    /// Service for interacting with <see cref="DataLinkImplementationDetail"/> entities.
    /// </summary>
    public class DataLinkImplementationService : BaseDbEntityService<DataLinkImplementationDetail>, IDataLinkImplementationService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkImplementationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public DataLinkImplementationService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
