namespace Nato.Cms.Domain.Models.Interfaces
{
    /// <summary>
    /// Interface for entities that can be positioned within a scope (parent object).
    /// </summary>
    public interface IScopedPositionalEntity : IPositionalEntity
    {
        /// <summary>
        /// Gets the scope (parent object) that the positional entity belongs to.
        /// </summary>
        IDataStoreEntity PositionScope { get; }
    }
}
