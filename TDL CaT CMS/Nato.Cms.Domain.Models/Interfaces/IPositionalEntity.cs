namespace Nato.Cms.Domain.Models.Interfaces
{
    /// <summary>
    /// Interface for entities that can be positioned within a scope (parent object).
    /// </summary>
    public interface IPositionalEntity : IDataStoreEntity
    {
        /// <summary>
        /// Gets or sets the position of the entity within <see cref="PositionContext"/>.
        /// </summary>
        int Position { get; set; }

        /// <summary>
        /// Gets the context (parent object) that the positional entity belongs to.
        /// </summary>
        IDataStoreEntity PositionContext { get; }
    }
}
