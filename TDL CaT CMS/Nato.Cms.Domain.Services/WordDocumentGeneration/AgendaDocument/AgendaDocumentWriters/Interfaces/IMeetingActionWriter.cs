using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces
{
    internal interface IMeetingActionWriter : INatoReportContentWriter<AgendaAction>
    {
        // MeetingAction
    }
}
