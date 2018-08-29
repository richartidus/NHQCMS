using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="Branch"/> entities.
    /// </summary>
    public class BranchService : BaseDbEntityService<Branch>, IBranchService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BranchService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public BranchService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
