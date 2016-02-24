using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    internal class ZipFolderAgendaDocumentStyler : StandardAgendaWordDocumentStyler
    {
        public override void AppendStylesToWordDocument(WordprocessingDocumentFacade wordDocument)
        {
            base.AppendStylesToWordDocument(wordDocument);
            wordDocument.AppendStyle(CreateNewAgendaReferenceHyperlinkStyle());
            wordDocument.AppendStyle(CreateOldAgendaReferenceHyperlinkStyle());
        }

        /// <summary>
        /// Creates the style for hyperlinked reference documents that have been submitted at a meeting
        /// </summary>
        /// <returns></returns>
        private Style CreateNewAgendaReferenceHyperlinkStyle()
        {
            // create basic hyperlink style based on old style
            Style agendaReferenceHyperLinkedStyle = new Style();
            agendaReferenceHyperLinkedStyle.BasedOn = new BasedOn
            {
                Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId
            };
            agendaReferenceHyperLinkedStyle.StyleId = AgendaDocumentStyleInformation.AgendaReferenceHyperLinkStyleID;
            agendaReferenceHyperLinkedStyle.StyleName = new StyleName { Val = "Agenda Reference Hyperlink style" };
            agendaReferenceHyperLinkedStyle.StyleRunProperties = new StyleRunProperties();
            agendaReferenceHyperLinkedStyle.StyleRunProperties.Color = new Color { Val = "0000FF" };
            return agendaReferenceHyperLinkedStyle;
        }

        /// <summary>
        /// Creates the style for hyperlinked reference documents that have been submitted this meeting
        /// </summary>
        /// <returns></returns>
        private Style CreateOldAgendaReferenceHyperlinkStyle()
        {
            Style newAgendaReferenceHyperLinkedStyle = new Style();
            newAgendaReferenceHyperLinkedStyle.BasedOn = new BasedOn
            {
                Val = AgendaDocumentStyleInformation.AgendaReferenceHyperLinkStyleID
            };
            newAgendaReferenceHyperLinkedStyle.StyleName = new StyleName
            {
                Val = "New Agenda Reference Hyperlink style"
            };
            newAgendaReferenceHyperLinkedStyle.StyleId =
                AgendaDocumentStyleInformation.NewAgendaReferenceHyperLinkStyleID;
            newAgendaReferenceHyperLinkedStyle.StyleRunProperties = new StyleRunProperties();
            newAgendaReferenceHyperLinkedStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            return newAgendaReferenceHyperLinkedStyle;
        }
    }
}
