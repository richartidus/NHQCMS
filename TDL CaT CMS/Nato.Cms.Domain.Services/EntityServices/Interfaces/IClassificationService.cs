using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for <see cref="ClassificationService"/>.
    /// </summary>
    public interface IClassificationService : IBaseDbEntityService<Classification>
    {
        /// <summary>
        /// Gets the public <see cref="Classification"/>.
        /// </summary>
        /// <returns>The public <see cref="Classification"/>.</returns>
        Classification GetPublicClassification();
    }
}
