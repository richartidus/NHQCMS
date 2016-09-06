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
    /// Responsible for writing out the Record of Meeting document body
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

            var sections = _unitOfWork.GetRepository<ReportSectionHeader>().Get(r => r.Report.Meeting.Id == meeting.Id);

            // Order Sections before writing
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
        /// Writes the Section to the document and then iterates through its sub-content
        /// </summary>
        /// <param name="section">Section to write content for</param>
        private void WriteSectionWithSubContent(ReportSectionHeader section)
        {
            var paragraphs = m_sectionHeaderWriter.WriteParagraph(section);
            foreach (var paragraph in paragraphs)
            {
                _wordDocument.AppendParagraph(paragraph);
            }

            // Order Agenda Items before writing
            foreach (var agendaItem in section.ReportAgendaItems.OrderBy(a => a.Position))
            {
                WriteAgendaItemWithSubContent(agendaItem);
            }
        }

        /// <summary>
        /// Writes the Agenda Item to the document body along with References, Actions and Meeting Action Items
        /// </summary>
        /// <param name="agendaItem">Agenda Item that belongs to the <see cref="ReportReference"/></param>
        private void WriteAgendaItemWithSubContent(ReportAgendaItem agendaItem)
        {
            var paragraphs = m_agendaItemWriter.WriteParagraph(agendaItem);
            foreach (var paragraph in paragraphs)
            {
                _wordDocument.AppendParagraph(paragraph);
            }

            // Order References, Actions and Meeting Action Items before writing
            if (agendaItem.ReportReferences.Any())
            {
                var actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("References:");
                _wordDocument.AppendParagraph(actionHeadingParagraph);
                WriteReferences(agendaItem);
            }

            var recordActionItems =
                _unitOfWork.GetRepository<RecordActionItem>().Get(m => m.ReportAgendaItem.Id == agendaItem.Id);

            if (recordActionItems.Any() || agendaItem.ReportActions.Any())
            {
                var actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("Actions:");
                _wordDocument.AppendParagraph(actionHeadingParagraph);
            }

            if (agendaItem.ReportActions.Any())
            {
                WriteActions(agendaItem);
            }

            if (recordActionItems.Any())
            {
                WriteRecordActionItems(recordActionItems);
            }
        }

        /// <summary>
        /// Writes any References to the document
        /// </summary>
        private void WriteReferences(ReportAgendaItem agendaItem)
        {
            foreach (var reference in agendaItem.ReportReferences.OrderBy(r => r.Order))
            {
                var paragraphs = m_referenceWriter.WriteParagraph(reference);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }

        /// <summary>
        /// Writes any Agenda Items to the document
        /// </summary>
        private void WriteActions(ReportAgendaItem agendaItem)
        {
            foreach (var action in agendaItem.ReportActions.OrderBy(r => r.Order))
            {
                var paragraphs = m_actionWriter.WriteParagraph(action);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }

        /// <summary>
        /// Writes any Meeting Action Items to the document
        /// </summary>
        /// <param name="recordActionItems">Items to write to the document.</param>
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
