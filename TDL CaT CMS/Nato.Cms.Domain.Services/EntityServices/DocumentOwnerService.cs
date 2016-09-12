using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for working with <see cref="DocumentOwner"/> entities.
    /// </summary>
    public class DocumentOwnerService : BaseDbEntityService<DocumentOwner>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwnerService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        public DocumentOwnerService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
