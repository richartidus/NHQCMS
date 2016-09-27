using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    internal class StandardAgendaReferenceWriter : IAgendaReferenceWriter
    {
        public List<Paragraph> WriteParagraph(AgendaReferences reference)
        {
            List<Paragraph> referenceParagraphs = new List<Paragraph>();
            Paragraph referenceParagraph = default(Paragraph);
            if (reference.ItemWasAddedAtMeeting(reference.AgendaItem.Section_Header.Agenda.Meeting.Id))
            {
                referenceParagraph =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        reference.Revision.Document.Title,
                        AgendaDocumentStyleInformation.NewAgendaReferenceStyleId);
            }
            else
            {
                referenceParagraph =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        reference.Revision.Document.Title,
                        AgendaDocumentStyleInformation.AgendaReferenceStyleId);
            }

            referenceParagraphs.Add(referenceParagraph);
            return referenceParagraphs;
        }
    }
}
