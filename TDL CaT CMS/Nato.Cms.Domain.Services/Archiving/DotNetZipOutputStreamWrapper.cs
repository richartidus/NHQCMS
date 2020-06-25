using System.IO;
using Ionic.Zip;

namespace Nato.Cms.Domain.Services.Archiving
{
    /// <summary>
    /// <see cref="ZipOutputStream"/> implementation of <see cref="IZipOutputStream"/>.
    /// </summary>
    public class DotNetZipOutputStreamWrapper : IZipOutputStream
    {
        /// <summary>
        /// The zip output stream that this class wraps.
        /// </summary>
        private readonly ZipOutputStream _zipOutputStream;

        /// <summary>
        /// Initializes a new instance of the <see cref="DotNetZipOutputStreamWrapper"/> class.
        /// </summary>
        /// <param name="outputStream">Stream to write the zip contents to.</param>
        public DotNetZipOutputStreamWrapper(Stream outputStream)
        {
            _zipOutputStream = new ZipOutputStream(outputStream);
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
            var directoryEntry = directory;

            // Ensure there is a slash on the end of the name (otherwise will be treated as a file).
            if (directory[directory.Length - 1] != '/' && directory[directory.Length - 1] != '\\')
            {
                directoryEntry += '/';
            }

            _zipOutputStream.PutNextEntry(directoryEntry);
        }

        /// <summary>
        /// Add a file to the zip file.
        /// </summary>
        /// <param name="stream">File as a stream.</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure.</param>
        public void AddFile(Stream stream, string fileDestination)
        {
            // Check file hasn't already been added to zip.
            if (_zipOutputStream.ContainsEntry(fileDestination) == false)
            {
                // Ensure file stream is at start before writing to the zip stream.
                stream.Position = 0;

                // Add an entry to the zip to mark that a new file is being added.
                _zipOutputStream.PutNextEntry(fileDestination);

                // While there is still stream data to read, write it to the zip stream.
                var buffer = new byte[2048];
                var dataToRead = 0;
                while ((dataToRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    _zipOutputStream.Write(buffer, 0, dataToRead);
                }
            }
        }

        /// <summary>
        /// Implementation of the IDisposable interface.
        /// </summary>
        public void Dispose()
        {
            if (IsDisposed == false)
            {
                _zipOutputStream.Dispose();
                IsDisposed = true;
            }
        }
    }
}
