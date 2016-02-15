using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;
using System;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument
{
    /// <summary>
    /// Responsible for writing out the Record of Meeting document body
    /// </summary>
    public class RecordOfMeetingDocumentBodyWriter
    {
        private readonly IROMSectionHeaderWriter m_sectionHeaderWriter;
        private readonly IROMAgendaItemWriter m_agendaItemWriter;
        private readonly IROMReferenceWriter m_referenceWriter;
        private readonly IROMActionWriter m_actionWriter;
        private readonly IROMMeetingActionItemWriter m_meetingActionItemWriter;
        private readonly Meeting m_meeting;
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Document that the agenda will be written to.
        /// </summary>
        private WordprocessingDocumentFacade m_wordDocument;

        public RecordOfMeetingDocumentBodyWriter(RecordOfMeetingDocumentBodyWriterSetUpParameters setUpParameters, UnitOfWork unitOfWork)
        {
            m_sectionHeaderWriter     = setUpParameters.RecordOfMeetingSectionHeaderWriter;
            m_agendaItemWriter        = setUpParameters.RecordOfMeetingAgendaItemWriter;
            m_referenceWriter         = setUpParameters.RecordOfMeetingReferenceWriter;
            m_actionWriter            = setUpParameters.RecordOfMeetingActionWriter;
            m_meetingActionItemWriter = setUpParameters.RecordOfMeetingMeetingActionItemWriter;
            m_meeting                 = setUpParameters.Meeting;
            m_unitOfWork              = unitOfWork;
        }

        /// <summary>
        /// Writes to the body of the Record of Meeting document
        /// </summary>
        /// <param name="wordDocument">Word document to write the Record of Meeting to</param>
        public void WriteDocumentBody(WordprocessingDocumentFacade wordDocument)
        {
            m_wordDocument = wordDocument;
            var sections =
                m_unitOfWork.GetRepository<ReportSectionHeader>().Get(r => r.Report.Meeting.Id == m_meeting.Id);

            // Order Sections before writing
            foreach (var section in sections.OrderBy(s => s.Position))
            {
                WriteSectionWithSubContent(section);
            }

            m_wordDocument.SetDocumentPageProperties();
            m_wordDocument.SetDocumentPageMargins(Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)), Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)));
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
                m_wordDocument.AppendParagraph(paragraph);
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
                m_wordDocument.AppendParagraph(paragraph);
            }

            // Order References, Actions and Meeting Action Items before writing

            if (agendaItem.ReportReferences.Any())
            {
                var actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("References:");
                m_wordDocument.AppendParagraph(actionHeadingParagraph);
                WriteReferences(agendaItem);
            }


            var meetingActionItems =
                m_unitOfWork.GetRepository<MeetingActionItem>().Get(m => m.ReportAgendaItem.Id == agendaItem.Id);

            if (meetingActionItems.Any() || agendaItem.ReportActions.Any())
            {
                var actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("Actions:");
                m_wordDocument.AppendParagraph(actionHeadingParagraph);
            }

            if (agendaItem.ReportActions.Any())
            {
                WriteActions(agendaItem);
            }

            if (meetingActionItems.Any())
            {
                WriteMeetingActionItem(meetingActionItems);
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
                    m_wordDocument.AppendParagraph(paragraph);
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
                    m_wordDocument.AppendParagraph(paragraph);
                }
            }
        }

        /// <summary>
        /// Writes any Meeting Action Items to the document
        /// </summary>
        /// <param name="meetingActionItems"></param>
        private void WriteMeetingActionItem(IEnumerable<MeetingActionItem> meetingActionItems)
        {
            foreach (var meetingActionItem in meetingActionItems)
            {
                var paragraphs = m_meetingActionItemWriter.WriteParagraph(meetingActionItem);
                foreach (var paragraph in paragraphs)
                {
                    m_wordDocument.AppendParagraph(paragraph);
                }
            }
        }
    }
}
