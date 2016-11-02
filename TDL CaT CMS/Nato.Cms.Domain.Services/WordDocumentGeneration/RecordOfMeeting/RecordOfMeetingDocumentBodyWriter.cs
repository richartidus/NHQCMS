using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeeting
{
    /// <summary>
    /// Responsible for writing out the Record of Meeting document.
    /// </summary>
    public class RecordOfMeetingDocumentBodyWriter
    {
        /// <summary>
        /// Writer to use when writing <see cref="RecordSectionHeader"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<RecordSectionHeader> _recordSectionHeaderWriter;

        /// <summary>
        /// Writer to use when writing <see cref="RecordAgendaItem"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<RecordAgendaItem> _recordAgendaItemWriter;

        /// <summary>
        /// Writer to use when writing <see cref="RecordReference"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<RecordReference> _recordReferenceWriter;

        /// <summary>
        /// Writer to use when writing <see cref="RecordAction"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<RecordAction> _recordActionWriter;

        /// <summary>
        /// Writer to use when writing <see cref="RecordActionItem"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<RecordActionItem> _recordActionItemWriter;

        /// <summary>
        /// Document that the Record of Meeting will be written to.
        /// </summary>
        private WordprocessingDocumentFacade _wordDocument;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordOfMeetingDocumentBodyWriter"/> class.
        /// </summary>
        /// <param name="setUpParameters">The setup resources.</param>
        public RecordOfMeetingDocumentBodyWriter(RecordOfMeetingDocumentBodyWriterSetUpParameters setUpParameters)
        {
            _recordSectionHeaderWriter = setUpParameters.RecordOfMeetingSectionHeaderWriter;
            _recordAgendaItemWriter = setUpParameters.RecordOfMeetingAgendaItemWriter;
            _recordReferenceWriter = setUpParameters.RecordOfMeetingReferenceWriter;
            _recordActionWriter = setUpParameters.RecordOfMeetingActionWriter;
            _recordActionItemWriter = setUpParameters.RecordOfMeetingActionItemWriter;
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
            foreach (var recordSectionHeader in meeting.RecordOfMeeting.RecordSectionHeaders.OrderBy(s => s.Position))
            {
                WriteSectionHeaderWithSubContent(recordSectionHeader);
            }

            _wordDocument.SetDocumentPageProperties();
        }

        /// <summary>
        /// Writes the <see cref="RecordSectionHeader"/> to the document and then iterates through its sub-content.
        /// </summary>
        /// <param name="recordSectionHeader">The <see cref="RecordSectionHeader"/> to write.</param>
        private void WriteSectionHeaderWithSubContent(RecordSectionHeader recordSectionHeader)
        {
            // Write the section header.
            var paragraphs = _recordSectionHeaderWriter.WriteParagraph(recordSectionHeader);
            foreach (var paragraph in paragraphs)
            {
                _wordDocument.AppendParagraph(paragraph);
            }

            // Write the section agenda items, ordered by position.
            foreach (var recordAgendaItem in recordSectionHeader.RecordAgendaItems.OrderBy(a => a.Position))
            {
                WriteAgendaItemWithSubContent(recordAgendaItem);
            }
        }

        /// <summary>
        /// Writes the <see cref="RecordAgendaItem"/> to the document along with <see cref="RecordReference"/>s,
        /// <see cref="RecordAction"/>s and <see cref="RecordActionItem"/>s.
        /// </summary>
        /// <param name="recordAgendaItem">The <see cref="RecordAgendaItem"/> to write.</param>
        private void WriteAgendaItemWithSubContent(RecordAgendaItem recordAgendaItem)
        {
            // Write the agenda item.
            var paragraphs = _recordAgendaItemWriter.WriteParagraph(recordAgendaItem);
            foreach (var paragraph in paragraphs)
            {
                _wordDocument.AppendParagraph(paragraph);
            }

            // Write the references if available.
            if (recordAgendaItem.RecordReferences.Any())
            {
                _wordDocument.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle("References:", StandardDocumentStyleInformation.ReferenceTitleStyleId));

                WriteReferences(recordAgendaItem.RecordReferences);
            }

            // Write the action/action items if available.
            if (recordAgendaItem.RecordActions.Any() || recordAgendaItem.RecordActionItems.Any())
            {
                _wordDocument.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle("Actions:", StandardDocumentStyleInformation.ActionTitleStyleId));

                if (recordAgendaItem.RecordActions.Any())
                {
                    WriteActions(recordAgendaItem.RecordActions);
                }

                if (recordAgendaItem.RecordActionItems.Any())
                {
                    WriteActionItems(recordAgendaItem.RecordActionItems);
                }
            }
        }

        /// <summary>
        /// Writes the <see cref="RecordReference"/>s to the document.
        /// </summary>
        /// <param name="recordReferences">The <see cref="RecordReference"/>s to write.</param>
        private void WriteReferences(IEnumerable<RecordReference> recordReferences)
        {
            foreach (var reference in recordReferences.OrderBy(recordReference => recordReference.Position))
            {
                // Write the reference.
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
            foreach (var action in recordActions.OrderBy(recordAction => recordAction.Position))
            {
                // Write the action.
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
        private void WriteActionItems(IEnumerable<RecordActionItem> recordActionItems)
        {
            foreach (var recordActionItem in recordActionItems)
            {
                // Write the action item.
                var paragraphs = _recordActionItemWriter.WriteParagraph(recordActionItem);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }
    }
}
