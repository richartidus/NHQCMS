using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.FileStates
{
    /// <summary>
    /// Interface for services that work with missing files between the CMS and SharePoint.
    /// </summary>
    public interface IMissingFileService
    {
        /// <summary>
        /// Finds missing files for <see cref="Revision"/>s that belong to a <see cref="Group"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> to find missing files in.</param>
        /// <returns>Model containing results of the missing file search.</returns>
        MissingFileStates GetMissingFileStates(Group group);
    }
}
