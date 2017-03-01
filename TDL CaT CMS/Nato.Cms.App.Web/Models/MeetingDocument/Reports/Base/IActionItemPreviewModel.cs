namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    public interface IActionItemPreviewModel
    {
        string Description { get; }

        string FormattedNumber { get; }

        string Actionees { get; }

        string Deadline { get; }
    }
}
