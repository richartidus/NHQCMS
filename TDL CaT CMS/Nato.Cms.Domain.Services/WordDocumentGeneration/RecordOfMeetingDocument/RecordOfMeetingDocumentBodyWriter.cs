using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument
{
    /// <summary>
    /// Responsible for writing out the Record of Meeting document.
    /// </summary>
    public class RecordOfMeetingDocumentBodyWriter
    {
        private readonly IROMActionWriter m_actionWriter;

        private readonly IROMAgendaItemWriter m_agendaItemWriter;

        private readonly IROMReferenceWriter m_referenceWriter;

        private readonly IROMSectionHeaderWriter m_sectionHeaderWriter;

        /// <summary>
        /// Writer to use when writing <see cref="RecordActionItem"/>.
        /// </summary>
        private readonly IRecordActionItemWriter _recordActionItemWriter;

        /// <summary>
        /// The <see cref="UnitOfWork"/> to use.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Document that the agenda will be written to.
        /// </summary>
        private WordprocessingDocumentFacade _wordDocument;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordOfMeetingDocumentBodyWriter"/> class.
        /// </summary>
        /// <param name="setUpParameters">The setup resources.</param>
        /// <param name="unitOfWork">The <see cref="UnitOfWork"/> to use.</param>
        public RecordOfMeetingDocumentBodyWriter(RecordOfMeetingDocumentBodyWriterSetUpParameters setUpParameters, UnitOfWork unitOfWork)
        {
            m_sectionHeaderWriter = setUpParameters.RecordOfMeetingSectionHeaderWriter;
            m_agendaItemWriter = setUpParameters.RecordOfMeetingAgendaItemWriter;
            m_referenceWriter = setUpParameters.RecordOfMeetingReferenceWriter;
            m_actionWriter = setUpParameters.RecordOfMeetingActionWriter;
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
            var paragraphs = m_sectionHeaderWriter.WriteParagraph(recordSectionHeader);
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
        /// Writes the <see cref="ReportAgendaItem"/> to the document along with <see cref="ReportReference"/>s,
        /// <see cref="ReportAction"/>s and <see cref="RecordActionItem"/>s.
        /// </summary>
        /// <param name="recordAgendaItem">The <see cref="ReportAgendaItem"/> to write.</param>
        private void WriteAgendaItemWithSubContent(ReportAgendaItem recordAgendaItem)
        {
            var paragraphs = m_agendaItemWriter.WriteParagraph(recordAgendaItem);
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
        /// Writes the <see cref="ReportReference"/>s to the document.
        /// </summary>
        /// <param name="recordReferences">The <see cref="ReportReference"/>s to write.</param>
        private void WriteReferences(IEnumerable<ReportReference> recordReferences)
        {
            foreach (var reference in recordReferences.OrderBy(r => r.Order))
            {
                var paragraphs = m_referenceWriter.WriteParagraph(reference);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }

        /// <summary>
        /// Writes the <see cref="ReportAction"/>s to the document.
        /// </summary>
        /// <param name="recordActions">The <see cref="ReportAction"/>s to write.</param>
        private void WriteActions(IEnumerable<ReportAction> recordActions)
        {
            foreach (var action in recordActions.OrderBy(r => r.Order))
            {
                var paragraphs = m_actionWriter.WriteParagraph(action);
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
