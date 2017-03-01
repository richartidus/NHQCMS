using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    public interface IReportPreviewModel
    {
        int MeetingId { get; }

        string GroupName { get; }

        IEnumerable<string> HeadingLines { get; }

        IEnumerable<ISectionHeaderPreviewModel> SectionHeaders { get; }
    }
}
