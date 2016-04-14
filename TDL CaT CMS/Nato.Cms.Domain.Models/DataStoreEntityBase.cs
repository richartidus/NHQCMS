using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Nato.Cms.Models.Domain.Tests")]

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Base class that standard database object can interact with
    /// </summary>
    public abstract class DataStoreEntityBase : IDataStoreEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataStoreEntityBase"/> class.
        /// </summary>
        /// <param name="id">Id of the item in the database</param>
        protected DataStoreEntityBase(int id = default(int))
        {
            Id = id;
        }

        /// <summary>
        /// Gets the unique identifier for an entity in the datastore
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current entity has been archived
        /// (soft deleted)
        /// </summary>
        public bool Archived { get; set; }

        /// <summary>
        /// Was the entity retrieved from the datastore
        /// </summary>
        /// <returns>Whether entity was instantiated from a datastore</returns>
        /// <remarks>Considered to be from the data store if the id is not set to default value</remarks>
        public bool IsFromDataStore()
        {
            return !Id.Equals(default(int));
        }

        /// <summary>
        /// Equality check for database entity object
        /// </summary>
        /// <param name="obj">Object to carry equality check on</param>
        /// <returns>Result of equality check</returns>
        public override bool Equals(object obj)
        {
            if (!(obj is DataStoreEntityBase))
            {
                return false;
            }

            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (GetType() == obj.GetType())
            {
                var databaseEntity = obj as DataStoreEntityBase;
                if (Id.Equals(default(int)) || databaseEntity.Id.Equals(default(int)))
                {
                    // if both have default ids then neither on in the database
                    return false;
                }

                return Id.Equals(databaseEntity.Id);
            }

            return false;
        }

        /// <summary>
        /// Gets the hash representation of the object.
        /// </summary>
        /// <returns>Hash code for the object.</returns>
        /// <remarks>
        /// Data store objects are considered equal if they have the same ID,
        /// so only the ID is used in the hash.
        /// </remarks>
        public override int GetHashCode()
        {
            return Id;
        }
    }
}
