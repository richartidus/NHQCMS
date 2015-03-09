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
    public abstract class DataStoreEntityBase<TIdentifier> : IDataStoreEntity<TIdentifier>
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
        /// Whether the current entity has been archived (soft deleted)
        /// </summary>
        public bool Archived { get; set; }

        /// <summary>
        /// Was the entity retrieved from the datastore
        /// </summary>
        /// <returns>Whether entity was instantiated from a datastore</returns>
        /// <remarks>Considered to be from the data store if the id is not set to default value</remarks>
        public bool IsFromDataStore()
        {
            return !Id.Equals(default(TIdentifier));
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="id">Id of the item in the database</param>
        protected DataStoreEntityBase(TIdentifier id = default(TIdentifier))
        {
            Id = id;
        }

        /// <summary>
        /// Equality check for database entity object
        /// </summary>
        /// <param name="obj">Object to carry equality check on</param>
        /// <returns>Result of equality check</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is DataStoreEntityBase<TIdentifier>))
            {
                return false;
            }
            if (ReferenceEquals(this, obj))
            {
                return true;
            }
            if (GetType() == obj.GetType())
            {
                var dbEntity = obj as DataStoreEntityBase<TIdentifier>;
                if (Id.Equals(default(TIdentifier)) || dbEntity.Id.Equals(default(TIdentifier)))
                    //if both have default ids then neither on in the database
                {
                    return false;
                }

                return Id.Equals(dbEntity.Id);

            }

            return false;
           
        }

    }
}
