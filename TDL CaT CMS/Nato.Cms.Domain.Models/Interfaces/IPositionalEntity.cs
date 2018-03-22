namespace Nato.Cms.Domain.Models.Interfaces
{
    /// <summary>
    /// Interface for entities that can be positioned.
    /// </summary>
    public interface IPositionalEntity : IDataStoreEntity
    {
        /// <summary>
        /// Gets or sets the position of the entity.
        /// </summary>
        int Position { get; set; }
    }
}
