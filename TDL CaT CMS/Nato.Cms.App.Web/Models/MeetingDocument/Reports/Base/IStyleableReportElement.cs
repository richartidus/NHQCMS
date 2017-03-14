namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Interface for styleable elements within an <see cref="Agenda"/> or a <see cref="Record"/>.
    /// </summary>
    public interface IStyleableReportElement
    {
        /// <summary>
        /// Gets the styles to apply to the element.
        /// </summary>
        ReportStyle Styles { get; }
    }
}
