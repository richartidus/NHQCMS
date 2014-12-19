using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Generic Interface that domain objects that are persisted in a datastore will implement
    /// </summary>
    /// <typeparam name="TIdentifier">Type of the unique identifier</typeparam>
    public interface IDataStoreEntity<TIdentifier>:IDataStoreEntity
    {
        /// <summary>
        /// Unique identifer used to distingish between objects in the datastore
        /// </summary>
        TIdentifier Id { get; }

        /// <summary>
        /// Whether the current entity has been archived (soft deleted)
        /// </summary>
        bool Archived { get; set; }
    }
}
