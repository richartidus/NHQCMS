using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Interface for models that are used to build a preview of a meeting report.
    /// </summary>
    public interface IReportPreviewModel
    {
        /// <summary>
        /// Gets the ID of the meeting the report is for.
        /// </summary>
        int MeetingId { get; }

        /// <summary>
        /// Gets the name of the group the report is for.
        /// </summary>
        string GroupName { get; }

        /// <summary>
        /// Gets the strings to use as the heading of the report.
        /// </summary>
        IEnumerable<string> HeadingLines { get; }

        /// <summary>
        /// Gets headers associated with the report.
        /// </summary>
        IEnumerable<ISectionHeaderPreviewModel> SectionHeaders { get; }
    }
}
