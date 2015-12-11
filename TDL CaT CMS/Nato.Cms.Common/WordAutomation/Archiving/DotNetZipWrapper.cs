using System;
using System.IO;
using Ionic.Zip;

namespace Nato.Cms.Common.WordAutomation.Archiving
{
    /// <summary>
    /// Facade for the DotNetZip file so that it can implement the Borwell IZipFile interface
    /// </summary>
    public class DotNetZipWrapper : IZipFile, IDisposable
    {

        /// <summary>
        /// The DotNetZip zip file that this class wraps
        /// </summary>
        private ZipFile m_ZipFile = default(ZipFile);


        /// <summary>
        /// Property indicating if the object has been disposed
        /// </summary>
        public bool IsDisposed
        {
            get;
            private set;
        }

        /// <summary>
        /// Default constructor for the zip file
        /// </summary>
        public DotNetZipWrapper()
        {
            m_ZipFile = new ZipFile();
            this.initaliseObject();
        }

        /// <summary>
        /// Construct the zip file with a name
        /// </summary>
        /// <param name="name"></param>
        public DotNetZipWrapper(string name)
        {
            m_ZipFile = new ZipFile(name);
            this.initaliseObject();
        }

        /// <summary>
        /// Sets up class for use
        /// </summary>
        private void initaliseObject()
        {
            this.IsDisposed = false;
        }

        /// <summary>
        /// Creates a directory in the zip file 
        /// </summary>
        /// <param name="">Name of directory to create</param>
        public void CreateDirectory(string directory)
        {
            this.m_ZipFile.AddDirectoryByName(directory);
        }

        /// <summary>
        /// Add a file to the zip file
        /// </summary>
        /// <param name="fileLocation">Location of the file to add</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure</param>
        public void AddFile(string fileLocation, string fileDestination)
        {
            m_ZipFile.AddFile(fileLocation, fileDestination);
        }

        /// <summary>
        /// Add a file to the zip file
        /// </summary>
        /// <param name="stream">File as a stream</param>
        /// <param name="fileDestination">Destination of where to place the file in the directory structure</param>
        public void AddFile(Stream stream, string fileDestination)
        {
                       
            try
            {
                stream.Position = 0;
                m_ZipFile.AddEntry(fileDestination, stream);

            }
            catch (ArgumentException)
            {
                // If we get here, then the item has already been added. No need to add again.
                // This does not need to be dealt with any further
            }
        }

        /// <summary>
        /// Saves the file at the specified location 
        /// </summary>
        /// <param name="zipFileDestination">Location to save the file</param>
        public void Save(string zipFileDestination)
        {
            m_ZipFile.Save(zipFileDestination);
        }

        /// <summary>
        /// Saves the file to disk
        /// </summary>
        /// <exception cref="NoZipLocationSpecified">Thrown if no file name has been specified before calling save</exception>
        public void Save()
        {
            if (m_ZipFile.Name == string.Empty || m_ZipFile.Name == null)
            {
                m_ZipFile.Save();
            }
        }

        /// <summary>
        /// Saves the file to the supplied stream
        /// </summary>
        /// <param name="outputSteam">Stream to save the file to</param>
        public void Save(Stream outputStream)
        {
            m_ZipFile.Save(outputStream);
        }

        /// <summary>
        /// Implementation of the IDisposable interface
        /// </summary>
        public void Dispose()
        {
            //if not disposed dispose and set bool
            if (!this.IsDisposed)
            {
                m_ZipFile.Dispose();
                this.IsDisposed = true;
            }
        }
    }
}
