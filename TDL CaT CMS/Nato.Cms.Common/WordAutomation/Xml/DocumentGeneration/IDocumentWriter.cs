using System.IO;

namespace Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration
{
    /// <summary>
    /// Implementators of this interface can 
    /// </summary>
    public interface IDocumentWriter
    {

        /// <summary>
        /// Writes a document and saves to the location on disk
        /// </summary>
        /// <param name="saveLocation"></param>
        void WriteDocument(string saveLocation);

        /// <summary>
        /// Write the document to the memory stream
        /// </summary>
        /// <param name="stream">Writes the created document to the stream</param>
        void WriteDocument(Stream stream);

    }
}
