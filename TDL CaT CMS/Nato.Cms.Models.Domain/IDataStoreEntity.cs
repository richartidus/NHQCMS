using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Interface for domain objects that are persisted in a datastore will implement
    /// </summary>
    public interface IDataStoreEntity
    {
        /// <summary>
        /// Unique identifer used to distingish between objects in the datastore
        /// </summary>
        int Id { get; }

        /// <summary>
        /// Whether the current entity has been archived (soft deleted)
        /// </summary>
        bool Archived { get; set; }
                
        /// <summary>
        /// Whether the object was retrieved from the datastore
        /// </summary>
        bool IsFromDataStore();
    }
}
