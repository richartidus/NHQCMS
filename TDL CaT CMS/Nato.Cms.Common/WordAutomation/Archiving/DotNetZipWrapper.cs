using System;
using System.IO;
using Ionic.Zip;

namespace Nato.Cms.Common.WordAutomation.Archiving
{
    /// <summary>
    /// Facade for the DotNetZip file so that it can implement the Borwell IZipFile interface.
    /// </summary>
    public class DotNetZipWrapper : IZipOutputStream
    {
        /// <summary>
        /// The DotNetZip zip file that this class wraps
        /// </summary>
        private readonly ZipOutputStream _zipFile;

        /// <summary>
        /// Initializes a new instance of the <see cref="DotNetZipWrapper"/> class.
        /// </summary>
        public DotNetZipWrapper(Stream outputStream)
        {
            _zipFile = new ZipOutputStream(outputStream);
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
            // Ensure there is a slash on the end of the name (otherwise will be treated as a file).
            if (directory[directory.Length - 1] != '/' && directory[directory.Length - 1] != '\\')
            {
                directory += '/';
            }

            _zipFile.PutNextEntry(directory);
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

                _zipFile.PutNextEntry(fileDestination);
                var buffer = new byte[2048];
                var dataToRead = 0;
                while ((dataToRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    _zipFile.Write(buffer, 0, dataToRead);
                }
            }
            catch (ArgumentException)
            {
                // If we get here, then the item has already been added. No need to add again.
                // This does not need to be dealt with any further
            }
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
