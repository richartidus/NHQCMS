using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    internal class StandardRecordOfMeetingReferenceWriter : IROMReferenceWriter
    {
        private RecordReference m_reportReference = default(RecordReference);

        private bool m_WithLinks = false;

        private WordprocessingDocumentFacade m_wordDocument = default(WordprocessingDocumentFacade);

        /// <summary>
        /// Constructor used to pass a reference to the word document (for adding hyper-link id's too) and for determining
        /// whether the Record of Meeting is being created using the "download zip folder" option or not
        /// </summary>
        /// <param name="wordDocument"></param>
        /// <param name="withLinks"></param>
        public StandardRecordOfMeetingReferenceWriter(WordprocessingDocumentFacade wordDocument, bool withLinks = false)
        {
            m_WithLinks = withLinks;
            m_wordDocument = wordDocument;
        }

        /// <summary>
        /// Creates a <see cref="Paragraph"/> based on the report reference given
        /// </summary>
        /// <param name="reportReference"></param>
        /// <returns></returns>
        public List<Paragraph> WriteParagraph(RecordReference reportReference)
        {
            m_reportReference = reportReference;

            var returnValue = new List<Paragraph>();

            returnValue.Add(
                CreateParagraph(
                    reportReference.State == AgendaItemElementState.Closed,
                    reportReference.IsInitialRaising));

            if (!string.IsNullOrEmpty(reportReference.Comments))
            {
                var freeTextParagraphs = reportReference.Comments.Split(new[] { "\n" }, StringSplitOptions.None);

                returnValue.Add(
                    WordprocessingMLHelper.QuickParagraphCreate(
                        string.Format(
                            "The {0}:",
                            reportReference.RecordAgendaItem.Report_Section_Header.Report.Meeting.Group.Name)));

                foreach (var paragraph in freeTextParagraphs)
                {
                    if (!string.IsNullOrWhiteSpace(paragraph))
                    {
                        returnValue.Add(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(paragraph, AgendaDocumentStyleInformation.CommentStyleId));
                    }
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Create a paragraph for a reference (for the Record of Meeting)
        /// </summary>
        /// <param name="referenceIsDeleted">If true, Paragraph will have the <see cref="Strike"/> run property applied</param>
        /// <param name="referenceWasAddedAtCurrentMeeting">If true, Paragraph will have the <see cref="Bold"/> run property applied</param>
        /// <returns>Fully formatted paragraph</returns>
        private Paragraph CreateParagraph(bool referenceIsDeleted, bool referenceWasAddedAtCurrentMeeting)
        {
            var returnValue = default(Paragraph);

            var fileLocationRelativeToDocument = string.Format(
                @"../../{0}/{1}",
                MeetingZipDirectoryStructure.ReferenceDirectory,
                m_reportReference.Revision.PublishedFile.FullFileName);
            var fileUri = new Uri(
                string.Format("{0}#{1}", fileLocationRelativeToDocument, m_reportReference.Id),
                UriKind.RelativeOrAbsolute);
            var hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(
                fileUri,
                true,
                "rs" + m_reportReference.Id.ToString());

            var text = new Text(m_reportReference.Revision.DocumentNumberForRevision);
            var run = new Run();
            var runProperties = new RunProperties();
            var colour = new Color { Val = "242990" };
            var bold = new Bold();
            var strike = new Strike();

            if (referenceIsDeleted)
            {
                runProperties.Append(strike);
            }

            if (referenceWasAddedAtCurrentMeeting)
            {
                runProperties.Append(bold);
            }

            if (m_WithLinks)
            {
                runProperties.Append(colour);
            }

            runProperties.Append(text);

            run.Append(runProperties);

            if (m_WithLinks)
            {
                var referenceLink = new Hyperlink(run)
                {
                    Id = hlRelationship.Id
                };

                returnValue = new Paragraph(referenceLink);
            }
            else
            {
                returnValue = new Paragraph(run);
            }

            returnValue.ParagraphProperties = new ParagraphProperties();
            returnValue.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId
            {
                Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId
            };

            return returnValue;
        }
    }
}
