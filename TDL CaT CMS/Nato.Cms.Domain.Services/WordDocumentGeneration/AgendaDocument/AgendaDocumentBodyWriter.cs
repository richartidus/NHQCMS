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

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Responsible for writing out the Agenda document.
    /// </summary>
    internal class AgendaDocumentBodyWriter
    {
        /// <summary>
        /// Writer to use when writing <see cref="AgendaSectionHeader"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<AgendaSectionHeader> _agendaSectionHeaderWriter;

        /// <summary>
        /// Writer to use when writing <see cref="AgendaAgendaItem"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<AgendaAgendaItem> _agendaAgendaItemWriter;

        /// <summary>
        /// Writer to use when writing <see cref="AgendaReference"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<AgendaReference> _agendaReferenceWriter;

        /// <summary>
        /// Writer to use when writing <see cref="AgendaAction"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<AgendaAction> _agendaActionWriter;

        /// <summary>
        /// Writer to use when writing <see cref="AgendaActionItem"/>s.
        /// </summary>
        private readonly IDocumentContentWriter<AgendaActionItem> _agendaActionItemWriter;

        /// <summary>
        /// Document that the Agenda will be written to.
        /// </summary>
        private WordprocessingDocumentFacade _wordDocument;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaDocumentBodyWriter"/> class.
        /// </summary>
        /// <param name="setUpParameters">The setup resources.</param>
        public AgendaDocumentBodyWriter(AgendaDocumentBodyWriterSetUpParameters setUpParameters)
        {
            _agendaSectionHeaderWriter = setUpParameters.AgendaSectionHeaderWriter;
            _agendaAgendaItemWriter = setUpParameters.AgendaAgendaItemWriter;
            _agendaReferenceWriter = setUpParameters.AgendaReferenceWriter;
            _agendaActionWriter = setUpParameters.AgendaActionWriter;
            _agendaActionItemWriter = setUpParameters.AgendaActionItemWriter;
        }

        /// <summary>
        /// Writes to the body of the Agenda document.
        /// </summary>
        /// <param name="wordDocument">Word document to write the Agenda to.</param>
        /// <param name="meeting">The <see cref="Meeting"/> of the Agenda.</param>
        public void WriteDocumentBody(WordprocessingDocumentFacade wordDocument, Meeting meeting)
        {
            _wordDocument = wordDocument;

            // Write each section, ordered by position.
            foreach (var agendaSectionHeader in meeting.Agenda.AgendaSectionHeaders.OrderBy(s => s.Position))
            {
                WriteSectionHeaderWithSubContent(agendaSectionHeader);
            }

            _wordDocument.SetDocumentPageProperties();
        }

        /// <summary>
        /// Writes the <see cref="AgendaSectionHeader"/> to the document and then iterates through its sub-content.
        /// </summary>
        /// <param name="agendaSectionHeader">The <see cref="AgendaSectionHeader"/> to write.</param>
        private void WriteSectionHeaderWithSubContent(AgendaSectionHeader agendaSectionHeader)
        {
            // Write the section header.
            var paragraphs = _agendaSectionHeaderWriter.WriteParagraph(agendaSectionHeader);
            foreach (var paragraph in paragraphs)
            {
                _wordDocument.AppendParagraph(paragraph);
            }

            // Write the section agenda items, ordered by position.
            foreach (var agendaItem in agendaSectionHeader.AgendaAgendaItems.OrderBy(a => a.Position))
            {
                WriteAgendaItemWithSubContent(agendaItem);
            }
        }

        /// <summary>
        /// Writes the <see cref="AgendaAgendaItem"/> to the document along with <see cref="AgendaReference"/>s,
        /// <see cref="AgendaAction"/>s and <see cref="AgendaActionItem"/>s.
        /// </summary>
        /// <param name="agendaAgendaItem">The <see cref="AgendaAgendaItem"/> to write.</param>
        private void WriteAgendaItemWithSubContent(AgendaAgendaItem agendaAgendaItem)
        {
            // Write the agenda item.
            var paragraphs = _agendaAgendaItemWriter.WriteParagraph(agendaAgendaItem);
            foreach (var paragraph in paragraphs)
            {
                _wordDocument.AppendParagraph(paragraph);
            }

            // Write the references if available.
            if (agendaAgendaItem.AgendaReferences.Any())
            {
                _wordDocument.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle("References:", StandardDocumentStyleInformation.ReferenceTitleStyleId));

                WriteReferences(agendaAgendaItem.AgendaReferences);
            }

            // Write the action/action items if available.
            if (agendaAgendaItem.AgendaActions.Any() || agendaAgendaItem.AgendaActionItems.Any())
            {
                _wordDocument.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreateWithStyle("Actions:", StandardDocumentStyleInformation.ActionTitleStyleId));

                if (agendaAgendaItem.AgendaActions.Any())
                {
                    WriteActions(agendaAgendaItem.AgendaActions);
                }

                if (agendaAgendaItem.AgendaActionItems.Any())
                {
                    WriteActionItems(agendaAgendaItem.AgendaActionItems);
                }
            }
        }

        /// <summary>
        /// Writes the <see cref="AgendaReference"/>s to the document.
        /// </summary>
        /// <param name="agendaReferences">The <see cref="AgendaReference"/>s to write.</param>
        private void WriteReferences(IEnumerable<AgendaReference> agendaReferences)
        {
            foreach (var reference in agendaReferences.OrderBy(agendaReference => agendaReference.Position))
            {
                // Write the reference.
                var paragraphs = _agendaReferenceWriter.WriteParagraph(reference);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }

        /// <summary>
        /// Writes the <see cref="AgendaAction"/>s to the document.
        /// </summary>
        /// <param name="agendaActions">The <see cref="AgendaAction"/>s to write.</param>
        private void WriteActions(IEnumerable<AgendaAction> agendaActions)
        {
            foreach (var action in agendaActions.OrderBy(agendaAction => agendaAction.Position))
            {
                // Write the action.
                var paragraphs = _agendaActionWriter.WriteParagraph(action);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }

        /// <summary>
        /// Writes the <see cref="AgendaActionItem"/>s to the document.
        /// </summary>
        /// <param name="agendaActionItems">The <see cref="AgendaActionItem"/> to write.</param>
        private void WriteActionItems(IEnumerable<AgendaActionItem> agendaActionItems)
        {
            foreach (var agendaActionItem in agendaActionItems)
            {
                // Write the action item.
                var paragraphs = _agendaActionItemWriter.WriteParagraph(agendaActionItem);
                foreach (var paragraph in paragraphs)
                {
                    _wordDocument.AppendParagraph(paragraph);
                }
            }
        }
    }
}
