using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument
{
    /// <summary>
    /// Responsible for writing out the Record of Meeting document.
    /// </summary>
    public class RecordOfMeetingDocumentBodyWriter
    {
        /// <summary>
        /// Writer to use when writing <see cref="ReportSectionHeader"/>s.
        /// </summary>
        private readonly IROMSectionHeaderWriter _recordSectionHeaderWriter;

        /// <summary>
        /// Writer to use when writing <see cref="ReportAgendaItem"/>s.
        /// </summary>
        private readonly IROMAgendaItemWriter _recordAgendaItemWriter;

        /// <summary>
        /// Writer to use when writing <see cref="RecordReference"/>s.
        /// </summary>
        private readonly IROMReferenceWriter _recordReferenceWriter;

        /// <summary>
        /// Writer to use when writing <see cref="RecordAction"/>s.
        /// </summary>
        private readonly IROMActionWriter _recordActionWriter;

        /// <summary>
        /// Writer to use when writing <see cref="RecordActionItem"/>s.
        /// </summary>
        private readonly INatoReportContentWriter<RecordActionItem> _recordActionItemWriter;

        /// <summary>
        /// The <see cref="UnitOfWork"/> to use.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Document that the Record of Meeting will be written to.
        /// </summary>
        private WordprocessingDocumentFacade _wordDocument;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordOfMeetingDocumentBodyWriter"/> class.
        /// </summary>
        /// <param name="setUpParameters">The setup resources.</param>
        /// <param name="unitOfWork">The <see cref="UnitOfWork"/> to use.</param>
        public RecordOfMeetingDocumentBodyWriter(RecordOfMeetingDocumentBodyWriterSetUpParameters setUpParameters, UnitOfWork unitOfWork)
        {
            _recordSectionHeaderWriter = setUpParameters.RecordOfMeetingSectionHeaderWriter;
            _recordAgendaItemWriter = setUpParameters.RecordOfMeetingAgendaItemWriter;
            _recordReferenceWriter = setUpParameters.RecordOfMeetingReferenceWriter;
            _recordActionWriter = setUpParameters.RecordOfMeetingActionWriter;
            _recordActionItemWriter = setUpParameters.RecordActionItemWriter;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Writes to the body of the Record of Meeting document.
        /// </summary>
        /// <param name="wordDocument">Word document to write the Record of Meeting to.</param>
        /// <param name="meeting">The <see cref="Meeting"/> of the Record of Meeting.</param>
        public void WriteDocumentBody(WordprocessingDocumentFacade wordDocument, Meeting meeting)
        {
            _wordDocument = wordDocument;

            // Write each section, ordered by position.
            var sections = _unitOfWork.GetRepository<ReportSectionHeader>().Get(r => r.Report.Meeting.Id == meeting.Id);
            foreach (var section in sections.OrderBy(s => s.Position))
            {
                WriteSectionWithSubContent(section);
            }

            _wordDocument.SetDocumentPageProperties();
            _wordDocument.SetDocumentPageMargins(
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)),
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)));
        }

        /// <summary>
        /// Writes the <see cref="ReportSectionHeader"/> to the document and then iterates through its sub-content.
        /// </summary>
        /// <param name="recordSectionHeader">The <see cref="ReportSectionHeader"/> to write.</param>
        private void WriteSectionWithSubContent(ReportSectionHeader recordSectionHeader)
        {
            // Write the section header.
            var paragraphs = _recordSectionHeaderWriter.WriteParagraph(recordSectionHeader);
            foreach (var paragraph in paragraphs)
            {
                _wordDocument.AppendParagraph(paragraph);
            }

            // Write the section agenda items, ordered by position.
            foreach (var agendaItem in recordSectionHeader.ReportAgendaItems.OrderBy(a => a.Position))
            {
                WriteAgendaItemWithSubContent(agendaItem);
            }
        }

        /// <summary>
        /// Writes the <see cref="ReportAgendaItem"/> to the document along with <see cref="RecordReference"/>s,
        /// <see cref="RecordAction"/>s and <see cref="RecordActionItem"/>s.
        /// </summary>
        /// <param name="recordAgendaItem">The <see cref="ReportAgendaItem"/> to write.</param>
        private void WriteAgendaItemWithSubContent(ReportAgendaItem recordAgendaItem)
        {
            var paragraphs = _recordAgendaItemWriter.WriteParagraph(recordAgendaItem);
            foreach (var paragraph in paragraphs)
            {
                _wordDocument.AppendParagraph(paragraph);
            }

            // Order References, Actions and Meeting Action Items before writing
            if (recordAgendaItem.ReportReferences.Any())
            {
                var actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("References:");
                _wordDocument.AppendParagraph(actionHeadingParagraph);
                WriteReferences(recordAgendaItem.ReportReferences);
            }

            if (recordAgendaItem.ReportActions.Any() || recordAgendaItem.RecordActionItems.Any())
            {
                var actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("Actions:");
                _wordDocument.AppendParagraph(actionHeadingParagraph);
            }

            if (recordAgendaItem.ReportActions.Any())
            {
                WriteActions(recordAgendaItem.ReportActions);
            }

            if (recordAgendaItem.RecordActionItems.Any())
            {
                WriteRecordActionItems(recordAgendaItem.RecordActionItems);
            }
        }

        /// <summary>
        /// Writes the <see cref="RecordReference"/>s to the document.
        /// </summary>
        /// <param name="recordReferences">The <see cref="RecordReference"/>s to write.</param>
        private void WriteReferences(IEnumerable<RecordReference> recordReferences)
        {
            foreach (var reference in recordReferences.OrderBy(r => r.Position))
            {
                var paragraphs = _recordReferenceWriter.WriteParagraph(reference);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }

        /// <summary>
        /// Writes the <see cref="RecordAction"/>s to the document.
        /// </summary>
        /// <param name="recordActions">The <see cref="RecordAction"/>s to write.</param>
        private void WriteActions(IEnumerable<RecordAction> recordActions)
        {
            foreach (var action in recordActions.OrderBy(r => r.Position))
            {
                var paragraphs = _recordActionWriter.WriteParagraph(action);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }

        /// <summary>
        /// Writes the <see cref="RecordActionItem"/>s to the document.
        /// </summary>
        /// <param name="recordActionItems">The <see cref="RecordActionItem"/> to write.</param>
        private void WriteRecordActionItems(IEnumerable<RecordActionItem> recordActionItems)
        {
            foreach (var recordActionItem in recordActionItems)
            {
                var paragraphs = _recordActionItemWriter.WriteParagraph(recordActionItem);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }
    }
}
