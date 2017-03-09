using System;
using System.IO;

namespace Nato.Cms.Common.WordAutomation.Archiving
{
    /// <summary>
    /// Interface for streams outputing a zip file.
    /// </summary>
    public interface IZipOutputStream : IDisposable
    {
        /// <summary>
        /// Creates a directory in the zip file.
        /// </summary>
        /// <param name="directory">Name of directory to create.</param>
        void CreateDirectory(string directory);

        /// <summary>
        /// Add a file to the zip file.
        /// </summary>
        /// <param name="stream">File as a stream.</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure.</param>
        void AddFile(Stream stream, string fileDestination);
    }
}
