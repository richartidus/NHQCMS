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
        /// Whether the object was retrieved from the datastore
        /// </summary>
        bool IsFromDataStore();
    }
}
