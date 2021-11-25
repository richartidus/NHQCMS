using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interacting with <see cref="ConfigurationItem"/> entities.
    /// </summary>
    public class ConfigurationItemEditionService : BaseDbEntityService<ConfigurationItemEdition>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemEditionService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        public ConfigurationItemEditionService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
