using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DocumentFormat.OpenXml.Wordprocessing;
using NatoBusinessObjects.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces
{
    /// <summary>
    /// Objects that implement this interface write content for a word processing document report for the TDL CaT 
    /// </summary>
    /// <typeparam name="T">The Agenda Subcontent type that the writer handles</typeparam>
    interface INatoReportContentWriter<T> where T : INatoBusinessObject
    {

        /// <summary>
        /// Writes a paragraph for the agenda content
        /// </summary>
        /// <param name="agendaContent"></param>
        /// <returns></returns>
        List<Paragraph> WriteParagraph(T agendaContent);
    }
}
