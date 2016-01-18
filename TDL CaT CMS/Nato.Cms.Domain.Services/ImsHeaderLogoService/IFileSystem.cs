using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoService
{
    /// <summary>
    /// The IMS Header Logo service requires a Delete method for removing headers from the file system
    /// </summary>
    public interface IFileSystem
    {
        /// <summary>
        /// Given a location, delete the file from the file system
        /// </summary>
        /// <param name="location">The file path location of the file</param>
        void Delete(string location);
    }
}
