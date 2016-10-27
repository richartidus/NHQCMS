using System;
using System.IO;
using Ionic.Zip;

namespace Nato.Cms.Common.WordAutomation.Archiving
{
    /// <summary>
    /// Facade for the DotNetZip file so that it can implement the Borwell IZipFile interface.
    /// </summary>
    public class DotNetZipWrapper : IZipFile, IDisposable
    {
        /// <summary>
        /// The DotNetZip zip file that this class wraps
        /// </summary>
        private readonly ZipFile _zipFile;

        /// <summary>
        /// Initializes a new instance of the <see cref="DotNetZipWrapper"/> class.
        /// </summary>
        public DotNetZipWrapper()
        {
            _zipFile = new ZipFile();
            IsDisposed = false;
        }

        /// <summary>
        /// Gets a value indicating whether the object has been disposed.
        /// </summary>
        public bool IsDisposed { get; private set; }

        /// <summary>
        /// Creates a directory in the zip file.
        /// </summary>
        /// <param name="directory">Name of directory to create.</param>
        public void CreateDirectory(string directory)
        {
            _zipFile.AddDirectoryByName(directory);
        }

        /// <summary>
        /// Add a file to the zip file.
        /// </summary>
        /// <param name="fileLocation">Location of the file to add.</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure.</param>
        public void AddFile(string fileLocation, string fileDestination)
        {
            _zipFile.AddFile(fileLocation, fileDestination);
        }

        /// <summary>
        /// Add a file to the zip file.
        /// </summary>
        /// <param name="stream">File as a stream.</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure.</param>
        public void AddFile(Stream stream, string fileDestination)
        {
            try
            {
                stream.Position = 0;
                _zipFile.AddEntry(fileDestination, stream);
            }
            catch (ArgumentException)
            {
                // If we get here, then the item has already been added. No need to add again.
                // This does not need to be dealt with any further
            }
        }

        /// <summary>
        /// Add a file from content to the zip file.
        /// </summary>
        /// <param name="content">The content to add.</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure.</param>
        public void AddFileFromContent(string content, string fileDestination)
        {
            _zipFile.AddEntry(fileDestination, content);
        }

        /// <summary>
        /// Saves the file at the specified location.
        /// </summary>
        /// <param name="zipFileDestination">Location to save the file.</param>
        public void Save(string zipFileDestination)
        {
            _zipFile.Save(zipFileDestination);
        }

        /// <summary>
        /// Saves the file to disk.
        /// </summary>
        /// <exception cref="NoZipLocationSpecified">Thrown if no file name has been specified before calling save.</exception>
        public void Save()
        {
            if (_zipFile.Name == string.Empty || _zipFile.Name == null)
            {
                _zipFile.Save();
            }
        }

        /// <summary>
        /// Saves the file to the supplied stream.
        /// </summary>
        /// <param name="outputSteam">Stream to save the file to.</param>
        public void Save(Stream outputStream)
        {
            _zipFile.Save(outputStream);
        }

        /// <summary>
        /// Implementation of the IDisposable interface.
        /// </summary>
        public void Dispose()
        {
            if (IsDisposed == false)
            {
                _zipFile.Dispose();
                IsDisposed = true;
            }
        }
    }
}
