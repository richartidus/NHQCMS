using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces
{
    internal interface IMeetingActionWriter : INatoReportContentWriter<AgendaAction>
    {
        // MeetingAction
    }
}
