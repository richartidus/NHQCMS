using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Generic Interface for basic repository
    /// </summary>
    public interface IBasicRepository<TEntity>:IBasicRepository where TEntity:IDataStoreEntity
    {
        /// <summary>
        /// Inserts the entity into the repository
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        void Save(TEntity entity);
    }

    /// <summary>
    /// Base interface for repository
    /// </summary>
    public interface IBasicRepository : IDisposable
    { }
}
