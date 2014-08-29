using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Generic Interface for basic repository
    /// </summary>
    public interface IBasicRepository<TEntity> : IBasicRepository where TEntity : IDataStoreEntity
    {
        /// <summary>
        /// Inserts the entity into the repository
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        void Save(TEntity entity);

        /// <summary>
        /// Returns all entities in the data store
        /// </summary>
        /// <returns>List of entities</returns>
        IEnumerable<TEntity> Get();
    }
}
