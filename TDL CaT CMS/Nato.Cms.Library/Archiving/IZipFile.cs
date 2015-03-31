using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace Nato.Cms.Library.Archiving
{
    /// <summary>
    /// Interface representing a Zip file
    /// </summary>
    public interface IZipFile : IDisposable
    {
        /// <summary>
        /// Creates a directory in the zip file 
        /// </summary>
        /// <param name="">Name of directory to create</param>
        void CreateDirectory(string directory);

        /// <summary>
        /// Add a file to the zip file
        /// </summary>
        /// <param name="fileLocation">Location of the file to add</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure</param>
        void AddFile(string fileLocation, string fileDestination);

        /// <summary>
        /// Add a file to the zip file
        /// </summary>
        /// <param name="stream">File as a stream</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure</param>
        void AddFile(Stream stream, string fileDestination);

        /// <summary>
        /// Saves the file at the specified location 
        /// </summary>
        /// <param name="zipFileDestination">Location to save the file</param>
        void Save(string zipFileDestination);

        /// <summary>
        /// Saves the file to disk
        /// </summary>
        /// <exception cref="NoZipLocationSpecified">Thrown if no file name has been specified before calling save</exception>
        void Save();

        /// <summary>
        /// Saves the file to the supplied stream
        /// </summary>
        /// <param name="outputSteam">Stream to save the file to</param>
        void Save(Stream outputSteam);
    }
}
