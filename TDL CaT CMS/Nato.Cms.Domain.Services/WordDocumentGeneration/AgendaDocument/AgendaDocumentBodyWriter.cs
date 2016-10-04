using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Responsible for writing the agenda document body
    /// </summary>
    internal class AgendaDocumentBodyWriter
    {
        /// <summary>
        /// Writer to use when writing <see cref="SectionHeader"/>s.
        /// </summary>
        private readonly ISectionHeaderWriter _agendaSectionHeaderWriter;

        /// <summary>
        /// Writer to use when writing <see cref="AgendaItem"/>s.
        /// </summary>
        private readonly IAgendaItemWriter _agendaAgendaItemWriter;

        /// <summary>
        /// Writer to use when writing <see cref="AgendaReferences"/>s.
        /// </summary>
        private readonly IAgendaReferenceWriter _agendaReferenceWriter;

        /// <summary>
        /// Writer to use when writing <see cref="AgendaAction"/>s.
        /// </summary>
        private readonly IMeetingActionWriter _agendaActionWriter;

        /// <summary>
        /// Writer to use when writing <see cref="AgendaActionItem"/>s.
        /// </summary>
        private readonly IAgendaActionItemWriter _agendaActionItemWriter;

        /// <summary>
        /// Document that the Agenda will be written to.
        /// </summary>
        private WordprocessingDocumentFacade _wordDocument;

        /*
         *   Writes AgendaDocument with the following Format:
         *
         *   1. SectionHeader
         *       1.1 AgendaItem
         *  References:
         *          a)
         *          b)
         *   Actions:
         *          a)
         *          b)
         *   Action Items:
         *          a)
         *          b)
         *      1.2 AgendaItem 2
         *          etc.
         *  2. SectionHeader 2
         *      .etc
         *
        */

        /// <summary>
        /// Current Meeting for the Agenda.
        /// </summary>
        private Meeting m_meeting;

        /// <summary>
        /// List of <see cref="AgendaActionItem"/> that need to be written in the document.
        /// </summary>
        private IEnumerable<AgendaActionItem> m_agendaActionItems;

        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaDocumentBodyWriter"/> class.
        /// </summary>
        /// <param name="setUpParameters">The setup resources.</param>
        public AgendaDocumentBodyWriter(AgendaDocumentBodyWriterSetUpParameters setUpParameters)
        {
            _agendaSectionHeaderWriter = setUpParameters.SectionHeaderWriter;
            _agendaAgendaItemWriter = setUpParameters.AgendaItemWriter;
            _agendaActionWriter = setUpParameters.MeetingActionWriter;
            _agendaReferenceWriter = setUpParameters.ReferenceWriter;
            _agendaActionItemWriter = setUpParameters.ActionItemWriter;
        }

        public bool WithLinks { get; set; }

        /// <summary>Writes to the body of the document the agenda.</summary>
        /// <param name="agenda"></param>
        /// <param name="agendaActionItems">List of items to write to the document.</param>
        /// <param name="wordDocument">Word document to write the ai report to</param>
        public void WriteDocumentBody(
            Agenda agenda,
            IEnumerable<AgendaActionItem> agendaActionItems,
            WordprocessingDocumentFacade wordDocument)
        {
            _wordDocument = wordDocument;

            m_meeting = agenda.Meeting;
            m_agendaActionItems = agendaActionItems;

            // Write each section, ordered by position.
            foreach (var header in agenda.SectionHeaders.OrderBy(sh => sh.Position))
            {
                WriteSectionHeaderWithSubContent(header);
            }

            _wordDocument.SetDocumentPageProperties();
            _wordDocument.SetDocumentPageMargins(
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(2)),
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(2)));
        }

        /// <summary>
        /// Writes The section header details to document and then iterates through its subcontent to be displayed on document
        /// </summary>
        /// <param name="header"></param>
        private void WriteSectionHeaderWithSubContent(SectionHeader header)
        {
            List<Paragraph> sectionHeaderParagraph = _agendaSectionHeaderWriter.WriteParagraph(header);
            foreach (Paragraph P in sectionHeaderParagraph)
            {
                _wordDocument.AppendParagraph(P);
            }

            // sort agenda items into agenda order
            foreach (var agendaItem in header.AgendaItems.OrderBy(ai => ai.Position))
            {
                WriteAgendaItemWithSubContent(agendaItem);
            }
        }

        /// <summary>
        /// Writes the agenda item to the document body along with references and actions
        /// </summary>
        /// <param name="agendaItem"></param>
        private void WriteAgendaItemWithSubContent(AgendaItem agendaItem)
        {
            List<Paragraph> agendaItemParagraph = _agendaAgendaItemWriter.WriteParagraph(agendaItem);
            foreach (Paragraph P in agendaItemParagraph)
            {
                _wordDocument.AppendParagraph(P);
            }

            // sort action items and references
            if (agendaItem.References.Any())
            {
                WriteAgendaReference(agendaItem);
            }

            var containsActionItem = default(bool);

            foreach (var actionItem in m_agendaActionItems)
            {
                if (actionItem.AgendaItem.Id == agendaItem.Id)
                {
                    containsActionItem = true;
                }
            }

            if (containsActionItem || agendaItem.MeetingActions.Any())
            {
                Paragraph actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("Actions:");
                _wordDocument.AppendParagraph(actionHeadingParagraph);
            }

            if (agendaItem.MeetingActions.Any())
            {
                WriteActionItem(agendaItem);
            }

            if (containsActionItem)
            {
                WriteAgendaActionItem(m_agendaActionItems, agendaItem);
            }
        }

        /// <summary>
        /// Writes action items to body
        /// </summary>
        /// <param name="agendaitem"></param>
        private void WriteActionItem(AgendaItem agendaitem)
        {
            // iterate meeting actions
            foreach (var meetingAction in agendaitem.MeetingActions.OrderBy(a => a.Position))
            {
                List<Paragraph> meetingActionParagraph = _agendaActionWriter.WriteParagraph(meetingAction);
                foreach (Paragraph P in meetingActionParagraph)
                {
                    _wordDocument.AppendParagraph(P);
                }
            }
        }

        /// <summary>
        /// Writes agenda references to the document
        /// </summary>
        /// <param name="agendaitem"></param>
        private void WriteAgendaReference(AgendaItem agendaitem)
        {
            // add a heading for references  and then iterate the references
            Paragraph referenceHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("Reference:");
            _wordDocument.AppendParagraph(referenceHeadingParagraph);
            foreach (var reference in agendaitem.References.OrderBy(r => r.Position))
            {
                var paragraph = default(Paragraph);
                if (WithLinks)
                {
                    var fileLocationRelativeToDocument =
                        string.Format(
                            @"../../{0}/{1}",
                            MeetingZipDirectoryStructure.ReferenceDirectory,
                            reference.Revision.PublishedFile.FullFileName);

                    var fileUri = new Uri(
                        string.Format("{0}#{1}", fileLocationRelativeToDocument, reference.Id),
                        UriKind.RelativeOrAbsolute);
                    var hlRelationship = _wordDocument.AddHyperLinkRelationshipToDocument(
                        fileUri,
                        true,
                        "rs" + reference.Id.ToString());

                    paragraph = new Paragraph(
                        new Hyperlink(
                            new Run(new Text(reference.Revision.Document.Title)))
                        {
                            Id = hlRelationship.Id
                        });

                    paragraph.ParagraphProperties = new ParagraphProperties();

                    if (reference.ItemWasAddedAtMeeting(m_meeting))
                    {
                        paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
                        {
                            Val = AgendaDocumentStyleInformation.NewAgendaReferenceStyleLinkId
                        };
                    }
                    else
                    {
                        paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
                        {
                            Val = AgendaDocumentStyleInformation.AgendaReferenceStyleLinkId
                        };
                    }
                }
                else
                {
                    paragraph = new Paragraph(
                        new Run(new Text(reference.Revision.DocumentNumberForRevision)));

                    paragraph.ParagraphProperties = new ParagraphProperties();
                    if (reference.ItemWasAddedAtMeeting(m_meeting))
                    {
                        paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
                        {
                            Val = AgendaDocumentStyleInformation.NewAgendaReferenceStyleId
                        };
                    }
                    else
                    {
                        paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
                        {
                            Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId
                        };
                    }
                }

                _wordDocument.AppendParagraph(paragraph);
            }
        }

        private void WriteAgendaActionItem(IEnumerable<AgendaActionItem> actionItems, AgendaItem agendaitem)
        {
            // iterate meeting actions
            foreach (var actionItem in actionItems)
            {
                if (actionItem.AgendaItem.Id == agendaitem.Id)
                {
                    var paragraph = default(Paragraph);
                    if (WithLinks)
                    {
                        var fileLocationRelativeToDocument =
                            string.Format(
                                @"../../{0}/{1}",
                                MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList,
                                NumberOrdinal.Ordinal(actionItem.Meeting.Number) + " " + actionItem.Meeting.Group.Name +
                                " " + "Meeting Action Item Status List.docx");

                        var fileUri = new Uri(
                            string.Format("{0}#{1}", fileLocationRelativeToDocument, actionItem.Id),
                            UriKind.RelativeOrAbsolute);
                        var hlRelationship = _wordDocument.AddHyperLinkRelationshipToDocument(
                            fileUri,
                            true,
                            "ai" + actionItem.Id.ToString());

                        var hyperlinkText =
                            new Text(
                                actionItem.Meeting.Group.Name + " Action Item " + actionItem.FormattedNumber);
                        var actionHyperlinkRun = new Run();
                        var actionHyperlinkRunProperties = new RunProperties();
                        var runFont = new RunFonts() { Ascii = "Arial", HighAnsi = "Arial" };
                        var bold = new Bold();
                        var text = hyperlinkText;
                        var color = new Color() { Val = "242990" };

                        actionHyperlinkRunProperties.Append(runFont);
                        actionHyperlinkRunProperties.Append(color);
                        actionHyperlinkRunProperties.Append(bold);
                        actionHyperlinkRunProperties.Append(text);

                        actionHyperlinkRun.Append(actionHyperlinkRunProperties);

                        var actionItemLink = new Hyperlink(actionHyperlinkRun)
                        {
                            Id = hlRelationship.Id,
                        };

                        var noteTheStatusOf =
                            new Run(new Text("Note the status of ") { Space = SpaceProcessingModeValues.Preserve });

                        paragraph = new Paragraph(
                            noteTheStatusOf,
                            actionItemLink);

                        paragraph.ParagraphProperties = new ParagraphProperties();
                        paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
                        {
                            Val = AgendaDocumentStyleInformation.ExistingAgendaItemStyleId
                        };
                    }
                    else
                    {
                        paragraph = new Paragraph(
                            new Run(
                                new Text(
                                    "Note the status of " +
                                    actionItem.Meeting.Group.Name +
                                    " Action Item " +
                                    actionItem.FormattedNumber)));

                        paragraph.ParagraphProperties = new ParagraphProperties();

                        paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
                        {
                            Val = AgendaDocumentStyleInformation.ExistingAgendaItemStyleId
                        };
                    }

                    _wordDocument.AppendParagraph(paragraph);

                    List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
                    foreach (var actionee in actionItem.ExplicitlyIncludedActionees)
                    {
                        var includedActionee =
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                "- " + actionee.Abbreviation,
                                AgendaDocumentStyleInformation.IndentedNationStyleId);
                        agendaItemParagraphs.Add(includedActionee);
                    }

                    // Add the deadline for the meeting action item
                    var meetingDeadline =
                        actionItem.Meeting.Group.Meetings.Where(m => actionItem.Deadline.Date <= m.End.Date)
                            .OrderBy(m => m.Start)
                            .FirstOrDefault();

                    if (meetingDeadline != null)
                    {
                        var deadLine =
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                "- " + NumberOrdinal.Ordinal(meetingDeadline.Number) + " " + meetingDeadline.Group.Name +
                                " Meeting",
                                AgendaDocumentStyleInformation.IndentedNationStyleId);
                        agendaItemParagraphs.Add(deadLine);
                    }

                    foreach (var paragraphs in agendaItemParagraphs)
                    {
                        _wordDocument.AppendParagraph(paragraphs);
                    }
                }
            }
        }
    }
}
