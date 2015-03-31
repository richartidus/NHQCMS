using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces;
using Nato.Cms.Library.Xml.DocumentGeneration;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.WordDocumentModels;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Responsible for writing the agenda document body
    /// </summary>
    class AgendaDocumentBodyWriter
    {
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
        /// Writer that will write the agendaItem to the document
        /// </summary>
        private IAgendaItemWriter m_agendaItemWriter = default(IAgendaItemWriter);

        /// <summary>
        /// Writer that will write the Meeting Action to the document
        /// </summary>
        private IMeetingActionWriter m_meetingActionWriter = default(IMeetingActionWriter);

        /// <summary>
        /// Writer that will write the Reference to the document
        /// </summary>
        private IAgendaReferenceWriter m_referenceWriter = default(IAgendaReferenceWriter);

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
        }


        /// <summary>Writes to the body of the document the agenda.</summary>
        /// <param name="agenda"></param>
        ///<param name="wordDocument">Word document to write the ai report to</param>
        public void WriteDocumentBody(WDAgenda agenda, WordprocessingDocumentFacade wordDocument)
        {
            m_wordDocument = wordDocument;

            //order section headers before writing
            agenda.WDSectionHeader = agenda.WDSectionHeader.OrderBy(sh => sh.Order);
            foreach (WDSectionHeader header in agenda.WDSectionHeader)
            {
                WriteSectionHeaderWithSubContent(header);
            }
        }

        /// <summary>
        /// Writes The section header details to document and then iterates through its subcontent to be displayed on document
        /// </summary>
        /// <param name="header"></param>
        private void WriteSectionHeaderWithSubContent(WDSectionHeader header)
        {
            List<Paragraph> sectionHeaderParagraph = m_sectionHeaderWriter.WriteParagraph(header);
            foreach (Paragraph P in sectionHeaderParagraph)
                m_wordDocument.AppendParagraph(P);

            //sort agenda items into agenda order
            header.WDAgendaItem = header.WDAgendaItem.OrderBy(ai => ai.Order);

            foreach (WDAgendaItem agendaItem in header.WDAgendaItem)
            {
                WriteAgendaItemWithSubContent(agendaItem);
            }
        }

        /// <summary>
        /// Writes the agenda item to the document body along with references and actions
        /// </summary>
        /// <param name="agendaItem"></param>
        private void WriteAgendaItemWithSubContent(WDAgendaItem agendaItem)
        {
            List<Paragraph> agendaItemParagraph = m_agendaItemWriter.WriteParagraph(agendaItem);
            foreach (Paragraph P in agendaItemParagraph)
                m_wordDocument.AppendParagraph(P);
            //sort action items and references

            agendaItem.WDReferences = agendaItem.WDReferences.OrderBy(r => r.Order);
            agendaItem.WDActions = agendaItem.WDActions.OrderBy(ai => ai.Order);

            if (agendaItem.WDReferences.Count() > 0)
            {
                WriteAgendaReference(agendaItem);
            }
            if (agendaItem.WDActions.Count() > 0)
            {
                WriteActionItem(agendaItem);
            }
        }

        /// <summary>
        /// Writes action items to body
        /// </summary>
        /// <param name="agendaitem"></param>
        private void WriteActionItem(WDAgendaItem agendaitem)
        {
            Paragraph actionHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("Actions:");
            m_wordDocument.AppendParagraph(actionHeadingParagraph);
            //iterate meeting actions
            foreach (WDAction meetingAction in agendaitem.WDActions)
            {
                List<Paragraph> meetingActionParagraph = m_meetingActionWriter.WriteParagraph(meetingAction);
                foreach (Paragraph P in meetingActionParagraph)
                    m_wordDocument.AppendParagraph(P);
            }
        }

        /// <summary>
        /// Writes agenda references to the document
        /// </summary>
        /// <param name="agendaitem"></param>
        private void WriteAgendaReference(WDAgendaItem agendaitem)
        {
            //add a heading for references  and then iterate the references
            Paragraph referenceHeadingParagraph = WordprocessingMLHelper.QuickParagraphCreate("Reference:");
            m_wordDocument.AppendParagraph(referenceHeadingParagraph);
            foreach (WDReference reference in agendaitem.WDReferences)
            {
                List<Paragraph> referenceParagraph = m_referenceWriter.WriteParagraph(reference);
                foreach (Paragraph P in referenceParagraph)
                    m_wordDocument.AppendParagraph(P);
            }
        }

    }
}