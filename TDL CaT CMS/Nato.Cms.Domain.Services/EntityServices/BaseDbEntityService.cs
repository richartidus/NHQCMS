using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Base service for <see cref="DataStoreEntityBase"/> entities.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="DataStoreEntityBase"/> that the service is interacting with.</typeparam>
    public abstract class BaseDbEntityService<T> : IBaseDbEntityService<T>
        where T : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDbEntityService{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public BaseDbEntityService(UnitOfWork unitOfWork)
        {
            unitOfWork.EnsureNotNull(nameof(unitOfWork));
            UnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the Unit of work for interaction with the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Gets the repository for the provided type.
        /// </summary>
        protected GenericRepository<T> Repository => UnitOfWork.GetRepository<T>();

        /// <summary>
        /// Retrieve an entity, dependent on whether it is archived or not.
        /// </summary>
        /// <param name="id">Id of the entity to retrieve.</param>
        /// <param name="includeArchived">Boolean value indicating whether the entity can be archived or not.</param>
        /// <returns>Entity retrieved from the database.</returns>
        public virtual T Get(int id, bool includeArchived = false)
        {
            return Repository.Get(id, includeArchived);
        }

        /// <summary>
        /// Returns all entities of type from the database.
        /// </summary>
        /// <returns>IEnumerable of entities.</returns>
        [Obsolete("Use GetAll instead.")]
        public virtual IEnumerable<T> Get()
        {
            return Repository.Get();
        }

        /// <summary>
        /// Gets a queryable of all entities.
        /// </summary>
        /// <param name="includeArchived">Whether to include archived entities.</param>
        /// <returns>Queryable of all items in repository.</returns>
        public IQueryable<T> GetAll(bool includeArchived = false)
        {
            return Repository.UnderlyingDbSet(includeArchived);
        }

        /// <summary>
        /// Gets a queryable of all archived entities.
        /// </summary>
        /// <returns>Queryable of all archived items in repository.</returns>
        public IEnumerable<T> GetAllArchived()
        {
            return Repository.UnderlyingDbSet(true).Where(entity => entity.Archived == true);
        }

        /// <summary>
        /// Get all entities that are set to archived.
        /// </summary>
        /// <returns>All archived entities.</returns>
        [Obsolete("Use GetAllArchived instead.")]
        public IEnumerable<T> GetArchivedEntities()
        {
            return Repository.Get(entity => entity.Archived, true);
        }

        /// <summary>
        /// Saves change to a new or modified entity.
        /// </summary>
        /// <param name="entityToSave">Entity to save.</param>
        public virtual void Save(T entityToSave)
        {
            Validate(entityToSave);
            Repository.Save(entityToSave);
        }

        /// <summary>
        /// Archives the supplied entity.
        /// </summary>
        /// <param name="entityToArchive">The entity to archive.</param>
        /// <param name="archive">True to archive, false to unarchive.</param>
        public virtual void Archive(T entityToArchive, bool archive = true)
        {
            Repository.Archive(entityToArchive, archive);
        }

        /// <summary>
        /// Validate an entity.
        /// </summary>
        /// <param name="entity">Entity to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected virtual void Validate(T entity, Dictionary<string, string> modelErrors)
        {
        }

        /// <summary>
        /// Validate an entity.
        /// </summary>
        /// <param name="entity">Entity to validate.</param>
        private void Validate(T entity)
        {
            var modelErrors = new Dictionary<string, string>();

            // Check whether the entity is null.
            if (entity == null)
            {
                modelErrors.Add(nameof(entity), $"The provided entry cannot be null.");
            }
            else
            {
                // Check any service-specific validation.
                Validate(entity, modelErrors);
            }

            // If any model errors found, throw!
            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }
    }
}
