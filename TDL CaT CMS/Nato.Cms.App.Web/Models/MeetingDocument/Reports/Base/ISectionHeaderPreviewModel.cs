using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    public interface ISectionHeaderPreviewModel : IStyleableReportElement
    {
        int Position { get; }

        string Name { get; }

        IEnumerable<IAgendaItemPreviewModel> AgendaItems { get; }
    }
}
