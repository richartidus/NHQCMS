//using DocumentFormat.OpenXml.Packaging;
//using DocumentFormat.OpenXml.Wordprocessing;
//using Nato.Cms.Library.Xml.DocumentGeneration;
//using Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Xml.Linq;

//namespace Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters
//{
//    class HyperlinkedActionItemResponseWriter : IActionItemResponseWriter
//    {
//        private const string m_refStyleId = "hyperlinkAiRef";
//        private const string m_newRefStyleId = "newHyperlinkAiRef";

//        private readonly XDocument m_aiReport;
//        private readonly Dictionary<string, string> m_zipFileResources;
//        private readonly WordprocessingDocumentFacade m_wordDoc;

//        public HyperlinkedActionItemResponseWriter(XDocument aiReport, Dictionary<string, string> zipfileResources, WordprocessingDocumentFacade wordDoc)
//        {
//            m_aiReport = aiReport;
//            m_zipFileResources = zipfileResources;
//            m_wordDoc = wordDoc;
//        }

//        public Style ResponseStyle()
//        {
//            return new Style(
//                new ParagraphProperties()
//                {
//                    SpacingBetweenLines = new SpacingBetweenLines()
//                    {
//                        Before = "0",
//                        After = "0"
//                    }
//                },
//                new RunProperties()
//                {
//                    Color = new Color() { Val = "0000FF" },
//                    Underline = new Underline() { Val = UnderlineValues.Single }
//                }
//                ) { StyleId = m_refStyleId };
//        }

//        public Style NewResponseStyle()
//        {
//            return new Style(
//                new ParagraphProperties()
//                {
//                    SpacingBetweenLines = new SpacingBetweenLines()
//                    {
//                        Before = "0",
//                        After = "0"
//                    }
//                },
//                new RunProperties()
//                {
//                    Color = new Color() { Val = "0000FF" },
//                    Underline = new Underline() { Val = UnderlineValues.Single },
//                    Bold = new Bold() { Val = true }
//                }
//                ) { StyleId = m_newRefStyleId };
//        }

//        public List<Paragraph> WriteParagraph(IEnumerable<XElement> responses)
//        {
//            var result = new List<Paragraph>();

//            if (responses.Count() > 0)
//            {
//                responses.ToList()
//                    .ForEach(response =>
//                    {
//                        var paragraph = default(Paragraph);
//                        //var paragraph = WordprocessingMLHelper.QuickParagraphCreate(response.Element("DocumentName").Value);

//                        //determine whether original file or caveat note should be searched for 

//                        string fileToLink;

//                        //Get the filename, classification and releasability
//                        var responseDocumentInformation = new BasicDistributable();
//                        //file submission date not relevant for determine cover note file path
//                        responseDocumentInformation.File = new File(response.Element("FileName").Value, DateTime.Now);
//                        try
//                        {
//                            responseDocumentInformation.SecurityClassification = (Classification)Convert.ToInt32(response.Element("Classification").Value);
//                            responseDocumentInformation.DistributionCaveat = (DistributionCaveat)Convert.ToInt32(response.Element("Releasability").Value);
//                            fileToLink = responseDocumentInformation.DetermineFileNameForInclusion();
//                        }
//                        catch (Exception)
//                        {
//                            //as fail safe set file name to be that in "FileName" ELement
//                            fileToLink = response.Element("FileName").Value;
//                        }


//                        if (m_zipFileResources.ContainsKey(fileToLink))
//                        {
//                            string fileLocationRelativeToDocument = @"../../" + m_zipFileResources[fileToLink];
//                            Uri fileUri = new Uri(fileLocationRelativeToDocument, UriKind.RelativeOrAbsolute);

//                            //create hyuperlink relationship and remove spaces
//                            HyperlinkRelationship hlr = m_wordDoc.AddHyperLinkRelationshipToDocument(fileUri, true, "res" + Guid.NewGuid().ToString());

//                            paragraph = new Paragraph(new Hyperlink(new Run(new Text(response.Element("DocumentName").Value))) { Id = hlr.Id });

//                            paragraph.ParagraphProperties = new ParagraphProperties() { ParagraphStyleId = new ParagraphStyleId() { Val = m_refStyleId } };

//                            if (m_aiReport.Element("ActionList").Attribute("MeetingID").Value == response.Element("MeetingSubmitted").Value)
//                            {
//                                paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId() { Val = m_newRefStyleId };
//                            }
//                            else
//                            {
//                                paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId() { Val = m_newRefStyleId };
//                            }
//                        }
//                        else
//                        {
//                            m_wordDoc.AppendStyle(new Style(new ParagraphProperties() { SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "0" } }) { StyleId = "nolinAiRes" });
//                            m_wordDoc.AppendStyle(new Style(new ParagraphProperties() { SpacingBetweenLines = new SpacingBetweenLines() { After = "0", Before = "0" } }, new RunProperties() { Bold = new Bold() { Val = true } }) { StyleId = "newnolinAiRes" });

//                            paragraph = WordprocessingMLHelper.QuickParagraphCreateWithStyle(response.Element("DocumentName").Value, "nolinAiRes");

//                            if (m_aiReport.Element("ActionList").Attribute("MeetingID").Value == response.Element("MeetingSubmitted").Value)
//                                paragraph.ParagraphProperties.ParagraphStyleId = new ParagraphStyleId() { Val = "newnolinAiRes" };
//                        }

//                        result.Add(paragraph);
//                    });
//            }
//            else
//            {
//                //TableCells are considered corrupt unless if they don't contain a paragraph. if no comment sheets were present then add a blank paragraph
//                result.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
//            }

//            return result;
//        }
//    }
//}
