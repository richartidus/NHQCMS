namespace Nato.Cms.Domain.Models.Interfaces
{
    /// <summary>
    /// Interface for entities that can be positioned.
    /// </summary>
    public interface IScopedPositionalEntity : IDataStoreEntity
    {
        /// <summary>
        /// Gets or sets the position of the entity within <see cref="PositionScope"/>.
        /// </summary>
        int Position { get; set; }

        /// <summary>
        /// Gets the scope (parent object) that the positional entity belongs to.
        /// </summary>
        IDataStoreEntity PositionScope { get; }
    }
}
