using System.Collections.Generic;
using System.IO;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService
{
    /// <summary>
    /// Interface for interaction with the file system for a <see cref="ImsHeaderLogo"/>.
    /// </summary>
    public interface IImsHeaderLogoFileService
    {
        /// <summary>
        /// Gets the stream of an IMS header logo image.
        /// </summary>
        /// <param name="headerLogo">The IMS header logo to get stream of.</param>
        /// <returns>Image stream of the passed IMS header logo.</returns>
        Stream GetImsHeaderLogoStream(ImsHeaderLogo headerLogo);

        /// <summary>
        /// Creates and stores a new IMS header logo.
        /// </summary>
        /// <param name="fileName">The name of the file to save.</param>
        /// <param name="imageFile">Stream containing the image to use for the logo.</param>
        void CreateImsHeaderLogo(string fileName, Stream imageFile);

        /// <summary>
        /// Updates an existing IMS header log.
        /// </summary>
        /// <param name="fileName">The name of the file to update.</param>
        /// <param name="imageFile">Stream containing the image to use for the logo.</param>
        void UpdateImsHeaderLogo(string fileName, Stream imageFile);

        /// <summary>
        /// Removes the IMS header logo from the database and file system
        /// </summary>
        /// <param name="imsHeaderLogo">The <see cref="ImsHeaderLogo"/> to delete</param>
        /// <param name="fileSystem">Wraper for the System.IO</param>
        void DeleteImsHeaderLogo(ImsHeaderLogo imsHeaderLogo, IFileSystem fileSystem);
    }
}
