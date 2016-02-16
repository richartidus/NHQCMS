using System.IO;
using Nato.Cms.Models.Domain;
using File = System.IO.File;

namespace Nato.Cms.Domain.Services.GroupLogoService
{
    /// <summary>
    /// Service for working with logos for a group.
    /// </summary>
    public class GroupLogoFileSystemService : IGroupLogoService
    {
        /// <summary>
        /// The path to the group logo images on the file system.
        /// </summary>
        private readonly string m_groupLogoPath;

        /// <summary>
        /// Creates a new service for working with group logos.
        /// </summary>
        /// <param name="groupLogoPath">Path to the group logo images on the file system.</param>
        public GroupLogoFileSystemService(string groupLogoPath)
        {
            m_groupLogoPath = groupLogoPath;
        }

        /// <summary>
        /// Gets the stream of a group logo.
        /// </summary>
        /// <param name="group">The group to get the logo stream of.</param>
        /// <returns>Image stream of the logo for the passed group.</returns>
        public Stream GetGroupLogoStream(Group group)
        {
            var imageFileLocation = GetLogoImageFilePath(group.GroupLogoLocation);
            return File.Open(imageFileLocation, FileMode.Open);
        }

        /// <summary>
        /// Gets the full path to a logo image.
        /// </summary>
        /// <param name="logoImageFileName">The file name of the logo image.</param>
        /// <returns>The full path for the logo image file name.</returns>
        private string GetLogoImageFilePath(string logoImageFileName)
        {
            return Path.Combine(m_groupLogoPath, logoImageFileName);
        }
    }
}
