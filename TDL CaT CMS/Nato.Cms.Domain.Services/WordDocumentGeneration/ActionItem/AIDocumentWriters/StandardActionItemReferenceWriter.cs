using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters
{
    internal class StandardActionItemReferenceWriter : IActionItemReferenceWriter
    {
        private const string m_refStyleId = "standardAiReference";

        public Style ReferenceStyle()
        {
            return new Style() { StyleId = m_refStyleId };
        }

        public Paragraph WriteParagraph(string reference)
        {
            return WordprocessingMLHelper.QuickParagraphCreateWithStyle(reference, m_refStyleId);
        }
    }
}
