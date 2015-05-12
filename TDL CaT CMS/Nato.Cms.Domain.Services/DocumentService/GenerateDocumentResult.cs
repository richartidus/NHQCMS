using System.IO;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Contains the results of a generate document action
    /// </summary>
    public class GenerateDocumentResult
    {
        /// <summary>
        /// The document domain model create
        /// </summary>
        public Models.Domain.File File { get; private set; }
        
        /// <summary>
        /// Document in bytes
        /// </summary>
        public Stream DocumentStream { get; private set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="file">Document created</param>
        /// <param name="documentStream"> document bytes</param>
        public GenerateDocumentResult(Models.Domain.File file, Stream documentStream)
        {
            File = file;
            DocumentStream = documentStream;
        }
        
    }
}
