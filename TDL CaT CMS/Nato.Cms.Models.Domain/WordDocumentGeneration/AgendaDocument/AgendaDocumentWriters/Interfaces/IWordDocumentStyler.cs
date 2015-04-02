using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces
{
    interface IWordDocumentStyler
    {
        void AppendStylesToWordDocument(WordprocessingDocumentFacade wordDocument);
    }
}
