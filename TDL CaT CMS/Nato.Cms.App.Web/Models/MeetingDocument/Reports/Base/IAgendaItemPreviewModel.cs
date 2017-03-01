using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    public interface IAgendaItemPreviewModel : IStyleableReportElement
    {
        int Position { get; }

        string Name { get; }

        IEnumerable<IReferencePreviewModel> References { get; }

        IEnumerable<IActionPreviewModel> Actions { get; }
    }
}
