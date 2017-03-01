using System.Collections.Generic;
using Nato.Cms.App.Web.Models.MeetingDocument.Reports.Record;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    public interface IActionPreviewModel : IStyleableReportElement
    {
        int Position { get; }

        string Description { get; }

        IActionItemPreviewModel ActionItem { get; }

        bool Retained { get; }

        IEnumerable<RecordActionCommentPreviewViewModel> Comments { get; }
    }
}
