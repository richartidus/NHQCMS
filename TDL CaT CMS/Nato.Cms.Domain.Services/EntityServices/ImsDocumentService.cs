using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="ImsDocument"/> entities.
    /// </summary>
    public class ImsDocumentService : BaseDbEntityService<ImsDocument>, IImsDocumentService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public ImsDocumentService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
