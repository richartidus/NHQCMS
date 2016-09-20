using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interacting with <see cref="NatoAgency"/> entities.
    /// </summary>
    public class NatoAgencyService : BaseDbEntityService<NatoAgency>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public NatoAgencyService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
