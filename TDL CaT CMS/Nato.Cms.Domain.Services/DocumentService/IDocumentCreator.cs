using System;
using System.IO;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public interface IDocumentCreator : IDisposable
    {
        /// <summary>
        /// Generates the file name that should be used for this document.
        /// </summary>
        /// <returns></returns>
        string GenerateFileName();

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        Stream GenerateDocumentStream();
    }
}