using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument
{
    /// <summary>
    /// Writers for a Record of Meeting.
    /// </summary>
    public class RecordOfMeetingDocumentBodyWriterSetUpParameters
    {
        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="ReportSectionHeader"/>s.
        /// </summary>
        public INatoReportContentWriter<ReportSectionHeader> RecordOfMeetingSectionHeaderWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="ReportAgendaItem"/>s.
        /// </summary>
        public INatoReportContentWriter<ReportAgendaItem> RecordOfMeetingAgendaItemWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordReference"/>s.
        /// </summary>
        public INatoReportContentWriter<RecordReference> RecordOfMeetingReferenceWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordAction"/>s.
        /// </summary>
        public INatoReportContentWriter<RecordAction> RecordOfMeetingActionWriter { get; set; }

        /// <summary>
        /// Gets or sets the writer to use for writing <see cref="RecordActionItem"/>s.
        /// </summary>
        public INatoReportContentWriter<RecordActionItem> RecordOfMeetingActionItemWriter { get; set; }
    }
}
