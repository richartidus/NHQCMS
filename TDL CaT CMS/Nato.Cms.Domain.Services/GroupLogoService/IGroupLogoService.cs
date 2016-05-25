using System.IO;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.GroupLogoService
{
    /// <summary>
    /// Interface that group logo services must implement.
    /// </summary>
    public interface IGroupLogoService
    {
        /// <summary>
        /// Gets the stream of the logo for a group.
        /// </summary>
        /// <param name="group">The group to get the logo stream of.</param>
        /// <returns>Image stream of the logo for the group.</returns>
        Stream GetGroupLogoStream(Group group);
    }
}
