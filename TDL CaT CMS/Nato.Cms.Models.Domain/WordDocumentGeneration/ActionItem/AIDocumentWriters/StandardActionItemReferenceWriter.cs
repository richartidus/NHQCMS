using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters
{
    class StandardActionItemReferenceWriter : IActionItemReferenceWriter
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
