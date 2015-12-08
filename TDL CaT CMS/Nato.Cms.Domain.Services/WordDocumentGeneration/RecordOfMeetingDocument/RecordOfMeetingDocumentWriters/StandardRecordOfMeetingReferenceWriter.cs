using System.Collections.Generic;
using Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Models.Domain;
using Nato.Cms.Common.WordAutomation.Archiving;
using System;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.RecordOfMeetingDocument.RecordOfMeetingDocumentWriters
{
    class StandardRecordOfMeetingReferenceWriter : IROMReferenceWriter
    {
        private bool m_WithLinks = false;

        private ReportReference m_reportReference = default(ReportReference);

        private WordprocessingDocumentFacade m_wordDocument = default(WordprocessingDocumentFacade);

        public StandardRecordOfMeetingReferenceWriter(WordprocessingDocumentFacade wordDocument, bool withLinks = false)
        {
            m_WithLinks = withLinks;
            m_wordDocument = wordDocument;
        }

        public List<Paragraph> WriteParagraph(ReportReference reportReference)
        {
            m_reportReference = reportReference;

            var returnValue = new List<Paragraph>();

            returnValue.Add(CreateParagraph(reportReference.IsDeleted, reportReference.ItemWasAddedAtMeeting(reportReference.ReportAgendaItem.Report_Section_Header.Report.Meeting.Id)));

            if (!string.IsNullOrEmpty(reportReference.FreeText))
            {
                returnValue.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(reportReference.FreeText, AgendaDocumentStyleInformation.FreeTextId));
            }

            return returnValue;
        }


        private Paragraph CreateParagraph(bool referenceIsDeleted, bool referenceWasAddedAtCurrentMeeting)
        {
            var returnValue = default(Paragraph);

            var fileLocationRelativeToDocument = string.Format(@"../../{0}/{1}", MeetingZipDirectoryStructure.ReferenceDirectory, m_reportReference.Revision.File.FullFileName);
            var fileUri = new Uri(string.Format("{0}#{1}", fileLocationRelativeToDocument, m_reportReference.Id), UriKind.RelativeOrAbsolute);
            var hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument(fileUri, true, "rs" + m_reportReference.Id.ToString());

            var text = new Text(m_reportReference.Revision.File.FullFileName);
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
            returnValue.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId { Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId };

            return returnValue;
        }
    }
}
