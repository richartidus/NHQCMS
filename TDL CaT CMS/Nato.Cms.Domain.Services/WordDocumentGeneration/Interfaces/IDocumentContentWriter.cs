using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces
{
    /// <summary>
    /// Objects that implement this interface write content for a processing document.
    /// </summary>
    /// <typeparam name="T">The subcontent type that the writer handles.</typeparam>
    public interface IDocumentContentWriter<T>
    {
        /// <summary>
        /// Writes a paragraph for the <see cref="T"/> item.
        /// </summary>
        /// <param name="agendaContent">The <see cref="T"/> item to use.</param>
        /// <returns>The populated paragraph.</returns>
        List<Paragraph> WriteParagraph(T agendaContent);
    }
}
