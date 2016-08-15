using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Base service for <see cref="DataStoreEntityBase"/> entities.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="DataStoreEntityBase"/> that the service is interacting with.</typeparam>
    public abstract class BaseDbEntityService<T>
        where T : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDbEntityService{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public BaseDbEntityService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            UnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the Unit of work for interaction with the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Archives the supplied entity.
        /// </summary>
        /// <param name="entityToArchive">The entity to archive.</param>
        /// <param name="archive">True to archive, false to unarchive.</param>
        public void Archive(T entityToArchive, bool archive = true)
        {
            UnitOfWork.GetRepository<T>().Archive(entityToArchive, archive);
        }
    }
}
