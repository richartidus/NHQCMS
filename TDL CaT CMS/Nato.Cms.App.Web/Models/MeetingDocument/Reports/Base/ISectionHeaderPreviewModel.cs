using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Interface for models representing a section header in a report.
    /// </summary>
    public interface ISectionHeaderPreviewModel : IStyleableReportElement
    {
        int Id { get; }

        /// <summary>
        /// Gets the position of the header.
        /// </summary>
        int Position { get; }

        /// <summary>
        /// Gets the name of the header.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets details of agenda items associated with the header.
        /// </summary>
        IEnumerable<IAgendaItemPreviewModel> AgendaItems { get; }
    }
}
