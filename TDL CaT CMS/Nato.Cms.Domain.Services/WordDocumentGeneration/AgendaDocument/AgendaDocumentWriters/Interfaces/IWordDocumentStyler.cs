using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces
{
    public interface IWordDocumentStyler
    {
        void AppendStylesToWordDocument(WordprocessingDocumentFacade wordDocument);
    }
}
