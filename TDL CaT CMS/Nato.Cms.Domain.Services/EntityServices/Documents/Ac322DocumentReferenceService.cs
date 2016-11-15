using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Documents
{
    /// <summary>
    /// Service for working with <see cref="Ac322DocumentReference"/>.
    /// </summary>
    public class Ac322DocumentReferenceService : BaseDbEntityService<Ac322DocumentReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReferenceService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public Ac322DocumentReferenceService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            PositionalEntityService = new PositionalEntityService<Ac322DocumentReference>(unitOfWork);
        }

        /// <summary>
        /// Gets the service for manipulating the positions of <see cref="Ac322DocumentReference"/> entities.
        /// </summary>
        public PositionalEntityService<Ac322DocumentReference> PositionalEntityService { get; private set; }
    }
}
