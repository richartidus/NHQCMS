using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for services that interact with <see cref="DataLinkImplementationDetail"/> entities.
    /// </summary>
    public interface IDataLinkImplementationService : IBaseDbEntityService<DataLinkImplementationDetail>
    {
        /// <summary>
        /// Deletes the provided <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        /// <param name="model">Domain model to delete.</param>
        void Delete(DataLinkImplementationDetail model);

        /// <summary>
        /// Deletes the a <see cref="DataLinkImplementationDetail"/> by the given Id.
        /// </summary>
        /// <param name="id">The Id of the <see cref="DataLinkImplementationDetail"/> to delete.</param>
        void Delete(int id);
    }
}