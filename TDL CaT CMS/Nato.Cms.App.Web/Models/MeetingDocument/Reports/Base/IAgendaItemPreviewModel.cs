using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.MeetingDocument.Reports.Base
{
    /// <summary>
    /// Interface for models representing a <see cref="BaseAgendaItem"/> in a report.
    /// </summary>
    public interface IAgendaItemPreviewModel : IStyleableReportElement
    {
        /// <summary>
        /// Gets the position of the item.
        /// </summary>
        int Position { get; }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the details of any <see cref="BaseReference"/>s associated with the item.
        /// </summary>
        IEnumerable<IReferencePreviewModel> References { get; }

        /// <summary>
        /// Gets the details of any <see cref="BaseAction"/>s associated with the item.
        /// </summary>
        IEnumerable<IActionPreviewModel> Actions { get; }

        /// <summary>
        /// Gets the Id of the agenda item
        /// </summary>
        int Id { get; }
    }
}
