using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters
{
    class StandardActionItemResponseWriter : IActionItemResponseWriter
    {
        private const string m_refStyleId = "standardAiResponse";
        private const string m_newRefStyleId = "newStandardAiResponse";

        private readonly XDocument m_aiReport;

        public StandardActionItemResponseWriter(XDocument aiReport)
        {
            m_aiReport = aiReport;
        }

        public Style ResponseStyle()
        {
            return new Style(
                new ParagraphProperties()
                {
                    SpacingBetweenLines = new SpacingBetweenLines()
                    {
                        Before = "0",
                        After = "0"
                    }
                },
                new RunProperties()
                {
                    Bold = new Bold() { Val = false }
                }
                ) { StyleId = m_refStyleId };
        }

        public Style NewResponseStyle()
        {
            return new Style(
                new ParagraphProperties()
                {
                    SpacingBetweenLines = new SpacingBetweenLines()
                    {
                        Before = "0",
                        After = "0"
                    }
                },
                new RunProperties()
                {
                    Bold = new Bold() { Val = true }
                }
                ) { StyleId = m_newRefStyleId };
        }

        public List<Paragraph> WriteParagraph(IEnumerable<XElement> responses)
        {
            var result = new List<Paragraph>();

            if (responses.Any())
            {
                responses.ToList()
                    .ForEach(response =>
                    {
                        var paragraph = default(Paragraph);

                        if (m_aiReport.Element("ActionList").Attribute("MeetingID").Value == response.Element("MeetingSubmitted").Value)
                        {
                            paragraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(response.Element("DocumentName").Value, m_newRefStyleId);
                            paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId() { Val = m_newRefStyleId };
                        }
                        else
                        {
                            paragraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(response.Element("DocumentName").Value, m_refStyleId);
                            paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId() { Val = m_refStyleId };
                        }

                        result.Add(paragraph);
                    });
            }
            else
            {
                //TableCells are considered corrupt unless if they don't contain a paragraph. if no comment sheets were present then add a blank paragraph
                result.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
            }

            return result;
        }
    }
}
