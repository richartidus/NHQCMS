using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Models.Domain.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    internal class StandardMovementRecordSubmissionWriter : IMovementRecordSubmissionWriter
    {
        private const string m_subStyleId = "mrSubmission";

        private const string m_newSubStyleId = "newMrSubmission";

        private readonly XDocument m_movementRecords;

        public StandardMovementRecordSubmissionWriter(XDocument movementRecords)
        {
            m_movementRecords = movementRecords;
        }

        public Style SubmissionStyle()
        {
            return new Style(
                new ParagraphProperties()
                {
                    SpacingBetweenLines = new SpacingBetweenLines()
                    {
                        Before = "0", 
                        After = "0"
                    }
                }
                )
            {
                StyleId = m_subStyleId
            };
        }

        public Style NewSubmissionStyle()
        {
            return new Style(
                new RunProperties()
                {
                    Bold = new Bold() { Val = true }
                }
                )
            {
                StyleId = m_newSubStyleId, 
                BasedOn = new BasedOn() { Val = m_subStyleId }
            };
        }

        public List<Paragraph> WriteParagraph(IEnumerable<XElement> submissions)
        {
            var result = new List<Paragraph>();

            if (submissions.Count() > 0)
            {
                submissions.ToList()
                    .ForEach(
                        submission =>
                        {
                            var paragraphText = submission.Element("DocumentNumber").Value;
                            var paragraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                paragraphText, 
                                m_subStyleId);
                            paragraph.ParagraphProperties = new ParagraphProperties()
                            {
                                ParagraphStyleId = new ParagraphStyleId() { Val = m_subStyleId }
                            };

                            // If the Comment Sheet was added at this meeting then make it bold.
                            if (m_movementRecords.Root.Attribute("MeetingID").Value ==
                                submission.Element("MeetingSubmitted").Attribute("MeetingId").Value)
                            {
                                paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId()
                                {
                                    Val = m_newSubStyleId
                                };
                            }
                            else
                            {
                                // do not make it bold.
                                paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId()
                                {
                                    Val = m_subStyleId
                                };
                            }

                            result.Add(paragraph);
                        });
            }
            else
            {
                // TableCells are considered corrupt unless if they don't contain a paragraph. if no comment sheets were present then add a blank paragraph
                result.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
            }

            return result;
        }
    }
}
