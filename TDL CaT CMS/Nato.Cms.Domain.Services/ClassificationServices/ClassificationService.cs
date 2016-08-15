using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.ClassificationServices
{
    /// <summary>
    /// Service for working with <see cref="Classification"/> entities.
    /// </summary>
    public class ClassificationService : BaseDbEntityService<Classification>
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work, for interaction with the database.</param>
        public ClassificationService(UnitOfWork unitOfWork)
            : base (unitOfWork)
        {
        }
    }
}
