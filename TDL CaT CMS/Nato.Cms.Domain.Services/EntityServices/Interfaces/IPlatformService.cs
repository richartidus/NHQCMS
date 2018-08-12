using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for services that interact with <see cref="Platform"/> entities.
    /// </summary>
    public interface IPlatformService : IBaseDbEntityService<Platform>
    {
        /// <summary>
        /// Deletes the provided <see cref="Platform"/>.
        /// </summary>
        /// <param name="model">The domain model to delete.</param>
        void Delete(Platform model);

        /// <summary>
        /// Deletes a <see cref="Platform"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Platform"/> to delete.</param>
        void Delete(int id);
    }
}