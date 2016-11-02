using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Writers for an Agenda.
    /// </summary>
    public class AgendaDocumentBodyWriterSetUpParameters
    {
        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="AgendaSectionHeader"/>s.
        /// </summary>
        public IDocumentContentWriter<AgendaSectionHeader> AgendaSectionHeaderWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="AgendaAgendaItem"/>s.
        /// </summary>
        public IDocumentContentWriter<AgendaAgendaItem> AgendaAgendaItemWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="AgendaReference"/>s.
        /// </summary>
        public IDocumentContentWriter<AgendaReference> AgendaReferenceWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="AgendaAction"/>s.
        /// </summary>
        public IDocumentContentWriter<AgendaAction> AgendaActionWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="AgendaActionItem"/>s.
        /// </summary>
        public IDocumentContentWriter<AgendaActionItem> AgendaActionItemWriter { get; set; }
    }
}
