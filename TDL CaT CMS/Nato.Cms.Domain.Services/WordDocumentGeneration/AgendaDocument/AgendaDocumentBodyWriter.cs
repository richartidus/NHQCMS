using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Responsible for writing the agenda document body
    /// </summary>
    internal class AgendaDocumentBodyWriter
    {
        /// <summary>
        /// Writer that will write the Action Items to the document
        /// </summary>
        private IAgendaActionItemWriter m_actionItemWriter = default(IAgendaActionItemWriter);

        /// <summary>
        /// Writer that will write the agendaItem to the document
        /// </summary>
        private IAgendaItemWriter m_agendaItemWriter = default(IAgendaItemWriter);

        /// <summary>
        /// Current Meeting for the Agenda
        /// </summary>
        private Meeting m_meeting;

        private IEnumerable<MeetingActionItem> m_meetingActionItem = default(IEnumerable<MeetingActionItem>);

        /// <summary>
        /// Writer that will write the Meeting Action to the document
        /// </summary>
        private IMeetingActionWriter m_meetingActionWriter = default(IMeetingActionWriter);

        /// <summary>
        /// Writer that will write the Reference to the document
        /// </summary>
        private IAgendaReferenceWriter m_referenceWriter = default(IAgendaReferenceWriter);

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
        /// Writer that will write the section header to the document
        /// </summary>
        private ISectionHeaderWriter m_sectionHeaderWriter = default(ISectionHeaderWriter);

        /// <summary>
        /// Document that the agenda will be written to.
        /// </summary>
        private WordprocessingDocumentFacade m_wordDocument = default(WordprocessingDocumentFacade);

        public AgendaDocumentBodyWriter(AgendaDocumentBodyWriterSetUpParameters setUpParameters)
        {
            m_sectionHeaderWriter = setUpParameters.SectionHeaderWriter;
            m_agendaItemWriter = setUpParameters.AgendaItemWriter;
            m_meetingActionWriter = setUpParameters.MeetingActionWriter;
            m_referenceWriter = setUpParameters.ReferenceWriter;
            m_actionItemWriter = setUpParameters.ActionItemWriter;
        }

        public bool WithLinks { get; set; }

        /// <summary>Writes to the body of the document the agenda.</summary>
        /// <param name="agenda"></param>
        ///<param name="wordDocument">Word document to write the ai report to</param>
        public void WriteDocumentBody(
            Agenda agenda, 
            IEnumerable<MeetingActionItem> meetingActionItem, 
            WordprocessingDocumentFacade wordDocument)
        {
            m_meeting = agenda.Meeting;

            m_wordDocument = wordDocument;
            m_meetingActionItem = meetingActionItem;

            // order section headers before writing
            foreach (var header in agenda.SectionHeaders.OrderBy(sh => sh.Position))
            {
                WriteSectionHeaderWithSubContent(header);
            }

            m_wordDocument.SetDocumentPageProperties();
            m_wordDocument.SetDocumentPageMargins(
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(2)), 
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(2)));
        }

        /// <summary>
        /// Writes The section header details to document and then iterates through its subcontent to be displayed on document
        /// </summary>
        /// <param name="header"></param>
        private void WriteSectionHeaderWithSubContent(SectionHeader header)
        {
            List<Paragraph> sectionHeaderParagraph = m_sectionHeaderWriter.WriteParagraph(header);
            foreach (Paragraph P in sectionHeaderParagraph)
            {
                m_wordDocument.AppendParagraph(P);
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
            List<Paragraph> agendaItemParagraph = m_agendaItemWriter.WriteParagraph(agendaItem);
            foreach (Paragraph P in agendaItemParagraph)
            {
                m_wordDocument.AppendParagraph(P);
            }

            // sort action items and references
            if (agendaItem.References.Any())
            {
                WriteAgendaReference(agendaItem);
            }

            var containsActionItem = default(bool);

            foreach (var actionItem in m_meetingActionItem)
            {
                if (actionItem.AgendaItemId == agendaItem.Id)
                {
                    containsActionItem = true;
                }
            }

            if (containsActionItem || agendaItem.MeetingActions.Any())
            {
                Paragraph actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("Actions:");
                m_wordDocument.AppendParagraph(actionHeadingParagraph);
            }

            if (agendaItem.MeetingActions.Any())
            {
                WriteActionItem(agendaItem);
            }

            if (containsActionItem)
            {
                WriteMeetingActionItem(m_meetingActionItem, agendaItem);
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
                List<Paragraph> meetingActionParagraph = m_meetingActionWriter.WriteParagraph(meetingAction);
                foreach (Paragraph P in meetingActionParagraph)
                {
                    m_wordDocument.AppendParagraph(P);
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
            m_wordDocument.AppendParagraph(referenceHeadingParagraph);
            foreach (var reference in agendaitem.References.OrderBy(r => r.Position))
            {
                var paragraph = default(Paragraph);
                if (WithLinks)
                {
                    var fileLocationRelativeToDocument =
                        string.Format(
                            @"../../{0}/{1}", 
                            MeetingZipDirectoryStructure.ReferenceDirectory, 
                            reference.Revision.File.FullFileName);

                    var fileUri = new Uri(
                        string.Format("{0}#{1}", fileLocationRelativeToDocument, reference.Id), 
                        UriKind.RelativeOrAbsolute);
                    var hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(
                        fileUri, 
                        true, 
                        "rs" + reference.Id.ToString());

                    paragraph = new Paragraph
                        (
                        new Hyperlink(
                            new Run(new Text(reference.Revision.Document.Title)))
                        {
                            Id = hlRelationship.Id
                        }
                        );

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
                    paragraph = new Paragraph
                        (
                        new Run(new Text(reference.Revision.DocumentNumberForRevision))
                        );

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

                m_wordDocument.AppendParagraph(paragraph);
            }
        }

        private void WriteMeetingActionItem(IEnumerable<MeetingActionItem> actionItems, AgendaItem agendaitem)
        {
            // iterate meeting actions
            foreach (var actionItem in actionItems)
            {
                if (actionItem.AgendaItemId == agendaitem.Id)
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
                        var hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(
                            fileUri, 
                            true, 
                            "ai" + actionItem.Id.ToString());

                        var hyperlinkText =
                            new Text(
                                actionItem.Meeting.Group.Name + " Action Item " + actionItem.IntroducedAtMeeting.Number +
                                "/" + actionItem.ActionItem.ActionItemNumber);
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

                        paragraph = new Paragraph
                            (
                            noteTheStatusOf, 
                            actionItemLink
                            );

                        paragraph.ParagraphProperties = new ParagraphProperties();
                        paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
                        {
                            Val = AgendaDocumentStyleInformation.ExistingAgendaItemStyleId
                        };
                    }
                    else
                    {
                        paragraph = new Paragraph
                            (
                            new Run(
                                new Text(
                                    "Note the status of " +
                                    actionItem.Meeting.Group.Name +
                                    " Action Item " +
                                    actionItem.IntroducedAtMeeting.Number +
                                    "/" +
                                    actionItem.ActionItem.ActionItemNumber
                                    ))
                            );

                        paragraph.ParagraphProperties = new ParagraphProperties();

                        paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
                        {
                            Val = AgendaDocumentStyleInformation.ExistingAgendaItemStyleId
                        };
                    }

                    m_wordDocument.AppendParagraph(paragraph);

                    List<Paragraph> agendaItemParagraphs = new List<Paragraph>();
                    foreach (var nation in actionItem.ListOfNations)
                    {
                        if (nation.IsIncluded)
                        {
                            var includedNation =
                                WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                    "- " + nation.DocumentOwner.Abbreviation, 
                                    AgendaDocumentStyleInformation.IndentedNationStyleId);
                            agendaItemParagraphs.Add(includedNation);
                        }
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
                        m_wordDocument.AppendParagraph(paragraphs);
                    }
                }
            }
        }
    }
}
