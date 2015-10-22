using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces
{
    /// <summary>
    /// Objects that implement this interface write content for a word processing document report for the TDL CaT 
    /// </summary>
    /// <typeparam name="T">The Agenda Subcontent type that the writer handles</typeparam>
    public interface INatoReportContentWriter<T>
    {

        /// <summary>
        /// Writes a paragraph for the agenda content
        /// </summary>
        /// <param name="agendaContent"></param>
        /// <returns></returns>
        List<Paragraph> WriteParagraph(T agendaContent);
    }
}
