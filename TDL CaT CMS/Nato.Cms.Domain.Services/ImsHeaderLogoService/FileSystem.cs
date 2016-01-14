using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.ImsHeaderLogoService
{
    /// <summary>
    /// File System that uses the System.IO
    /// </summary>
    public class FileSystem : IFileSystem
    {
        /// <summary>
        /// Delete method for removing a physical file from the file system
        /// </summary>
        /// <param name="location">location of the file to remove on the disk</param>
        public void Delete(string location)
        {
            File.Delete(location);
        }
    }
}
