using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

[assembly: InternalsVisibleTo("Nato.Cms.Models.Domain.Tests")]
namespace Nato.Cms.Models.Domain
{
    
    /// <summary>
    /// Base class that standard database object can interact with
    /// </summary>    
    public abstract class DataStoreEntityBase<TIdentifier>:IDataStoreEntity<TIdentifier>
    {

        /// <summary>
        /// Unique identifier for an entity in the datastore
        /// </summary>
        public TIdentifier Id
        {
            get;
            private set;          
        }

        /// <summary>
        /// Was the entity retrieved from the datastore
        /// </summary>
        /// <returns>Whether entity was instantiated from a datastore</returns>
        /// <remarks>Considered to be from the data store if the id is not set to default value</remarks>
        public bool IsFromDataStore()
        {
            return !Id.Equals(default(TIdentifier));
        }

        protected DataStoreEntityBase(TIdentifier id = default(TIdentifier))
        {
            Id = id;
        }       
    }
}
