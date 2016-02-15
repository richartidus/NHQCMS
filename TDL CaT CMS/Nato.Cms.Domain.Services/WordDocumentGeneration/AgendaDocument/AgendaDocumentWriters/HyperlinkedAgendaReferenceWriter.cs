using System.Collections.Generic;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters
{
    internal class HyperlinkedAgendaReferenceWriter : IAgendaReferenceWriter
    {
        private Agenda m_Agenda = default(Agenda);

        private Dictionary<string, string> m_agendaFileResourceLocationsInZip;

        private WordprocessingDocumentFacade m_wordDocument = default(WordprocessingDocumentFacade);

        public HyperlinkedAgendaReferenceWriter(
            Agenda agenda, 
            WordprocessingDocumentFacade wordDocument, 
            Dictionary<string, string> AgendaFileResourceLocationInZip)
        {
            m_agendaFileResourceLocationsInZip = AgendaFileResourceLocationInZip;
            m_Agenda = agenda;
            m_wordDocument = wordDocument;
        }

        public List<Paragraph> WriteParagraph(AgendaReferences reference)
        {
            // AgendaReference
            List<Paragraph> returnParagraphs = new List<Paragraph>();
            Paragraph returnParagraph = default(Paragraph);

            // if the reference file name can be found in the resources add to the file as a hyperlink else add as standard
            // if (m_agendaFileResourceLocationsInZip.ContainsKey(reference.Document.DetermineFileNameForInclusion()))
            // {
            // returnParagraph = writeReferenceAsHyperLink(reference);
            // }
            // else
            // {
            returnParagraph = writeReferenceStandard(reference);

            // }
            returnParagraphs.Add(returnParagraph);
            return returnParagraphs;
        }

        // private Paragraph writeReferenceAsHyperLink(AgendaReferences reference)
        // {
        // //string fileLocationRelativeToDocument = @"../../" + m_agendaFileResourceLocationsInZip[reference.Document.DetermineFileNameForInclusion()];
        // //Uri fileUri = new Uri(fileLocationRelativeToDocument, UriKind.RelativeOrAbsolute);

        // HyperlinkRelationship hlRelationship = m_wordDocument.AddHyperLinkRelationshipToDocument("", true, "rs" + reference.Id.ToString());
        // Paragraph referenceParagraph = new Paragraph(
        // new Hyperlink(
        // new Run(new Text(reference.Document.Title)))
        // {
        // //fileLocationRelativeToDocument,
        // Id = hlRelationship.Id
        // });

        // referenceParagraph.ParagraphProperties = new ParagraphProperties();

        // if (reference.Document.MeetingId == m_Agenda.MeetingId)
        // {
        // referenceParagraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId { Val = AgendaDocumentStyleInformation.NewAgendaReferenceHyperLinkStyleID };
        // }
        // else
        // {
        // referenceParagraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId { Val = AgendaDocumentStyleInformation.AgendaReferenceHyperLinkStyleID };
        // }
        // return referenceParagraph;

        // }
        private Paragraph writeReferenceStandard(AgendaReferences reference)
        {
            Paragraph referenceParagraph = default(Paragraph);
            if (reference.Revision.Meeting.Id == m_Agenda.MeetingId)
            {
                referenceParagraph =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        reference.Revision.Document.Title, 
                        AgendaDocumentStyleInformation.NewAgendaReferenceStyleId);
            }
            else
            {
                referenceParagraph =
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                        reference.Revision.Document.Title, 
                        AgendaDocumentStyleInformation.AgendaReferenceStyleId);
            }

            return referenceParagraph;
        }
    }
}
