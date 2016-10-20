using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces
{
    public interface ISectionHeaderWriter : INatoReportContentWriter<SectionHeader>
    {
    }
}
