using System.IO;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentConversion
{
    /// <summary>
    /// Interface for converts that take a document, extract the content (removing headers, sections etc.) and convert
    /// the content to a <see cref="Stream"/> compatible with <see cref="AltChunk"/>.
    /// </summary>
    internal interface IDocumentContentAltChunkConverter
    {
        /// <summary>
        /// Take a <see cref="Stream"/>, extracts document content and converts the content to an
        /// <see cref="AltChunk"/> compatible <see cref="Stream"/>.
        /// </summary>
        /// <param name="stream">Source document to extract content from.</param>
        /// <returns>Document content expressed as an <see cref="AltChunk"/> compatible stream.</returns>
        Stream ConvertToAltChunkStream(Stream stream);
    }
}
