using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Interface for basic repository tests
    /// </summary>
    public interface IBasicRepository<TEntity,TIdentifier>:IDisposable where TEntity:IDataStoreEntity<TIdentifier>
    {
        /// <summary>
        /// Inserts the entity into the repository
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        void Save(TEntity entity);
    }
}
