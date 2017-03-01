namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    public interface IReferencePreviewModel : IStyleableReportElement
    {
        int Position { get; }

        string RevisionDocumentNumber { get; }

        int RevisionId { get; }
    }
}
