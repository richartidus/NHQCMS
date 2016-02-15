using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem
{
    public class ActionItemDocumentBodyWriter
    {
        private readonly IActionItemReferenceWriter m_referenceWriter;

        private readonly IActionItemResponseWriter m_responseWriter;

        private XDocument m_aiXmlReport = default(XDocument);

        private SystemUser m_currentUser;

        private WordprocessingDocumentFacade m_Document = default(WordprocessingDocumentFacade);

        private DocumentSharePointConnector m_sharePointConnector;

        private UnitOfWork m_unitOfWork;

        private bool m_withLinks = false;

        public ActionItemDocumentBodyWriter(
            IActionItemReferenceWriter referenceWriter, 
            IActionItemResponseWriter responseWriter, 
            UnitOfWork unitOfWork, 
            DocumentSharePointConnector sharePoint, 
            SystemUser currentUser, 
            bool withLinks = false)
        {
            m_referenceWriter = referenceWriter;
            m_responseWriter = responseWriter;
            m_withLinks = withLinks;
            m_unitOfWork = unitOfWork;
            m_sharePointConnector = sharePoint;
            m_currentUser = currentUser;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionItemXml"></param>
        /// <param name="wordDocument"></param>
        public void WriteDocumentBody(XDocument actionItemXml, WordprocessingDocumentFacade wordDocument)
        {
            m_Document = wordDocument;
            m_aiXmlReport = actionItemXml;
            var rootElement = m_aiXmlReport.Root;

            m_Document.SetDocumentPageProperties(orientation: PageOrientationValues.Landscape);
            m_Document.SetDocumentPageMargins(
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)), 
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)));

            // Determine what meetings are in the report. Order by logic flawed as meetingID may not be sequential i.e Id =7122 Number = 02, Id = 7121 Number = 01.  However cannot order by MeetingRaisedNumber as this could contain text if a mistake was made
            // by dlss during meeting creation
            var actionItems = rootElement.Elements();
            var distinctNumbers = (from actionItem in actionItems
                orderby int.Parse(actionItem.Element("MeetingRaised").Value) ascending
                select
                    new MeetingDetails
                    {
                        MeetingID = int.Parse(actionItem.Element("MeetingRaised").Value), 
                        MeetingNumber = actionItem.Element("MeetingRaisedNumber").Value
                    })
                .Distinct();

            Table documentTable = new Table();

            TableProperties tableProps = new TableProperties();

            tableProps.TableWidth = new TableWidth()
            {
                Width = WordprocessingMLHelper.CentimetreToTwip(26.56).ToString()
            }; // 29.1cm (A4) - total margins

            documentTable.Append(tableProps);

            TableGrid tableGrid = new TableGrid(
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(1) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(6) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.75) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.75) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.5) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(7) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(1.25) });
            documentTable.Append(tableGrid);

            AppendTableHeader(documentTable);

            m_Document.AppendStyle(m_referenceWriter.ReferenceStyle());
            m_Document.AppendStyle(m_responseWriter.ResponseStyle());
            m_Document.AppendStyle(m_responseWriter.NewResponseStyle());

            // go through each meeting number and write out ai details of ai that match meeting created
            foreach (var meetingDetails in distinctNumbers)
            {
                // First write the meeting detail
                TableRow meetingRow = new TableRow();
                m_Document.AppendStyle(
                    new Style(
                        new ParagraphProperties() { SpacingBetweenLines = new SpacingBetweenLines() { Before = "200" } }, 
                        new RunProperties() { Color = new Color() { Val = "CCCCCC" }, Bold = new Bold() { Val = true } })
                    {
                        StyleId = "maHeader"
                    });
                TableCell meetingDetailCell =
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            string.Format("Meeting {0} Action Items", meetingDetails.MeetingNumber), 
                            "maHeader"))
                    {
                        TableCellProperties =
                            new TableCellProperties() { GridSpan = new GridSpan() { Val = 7 } }
                    };
                meetingRow.Append(meetingDetailCell);
                documentTable.Append(meetingRow);

                var matchingAIs = from aiElement in actionItems
                    where aiElement.Element("MeetingRaised").Value == meetingDetails.MeetingID.ToString()
                    orderby Convert.ToInt32(aiElement.Element("ActionItemSub").Value) ascending
                    select aiElement;

                foreach (var matchedAI in matchingAIs)
                {
                    TableRow aiRow = new TableRow();
                    Queue<TableCell> cellsToAdd = new Queue<TableCell>();

                    // Gets a hyperlinked action item number paragraph
                    var actionItemNumber = CreateReferenceParagraph(
                        matchedAI.Element("Reference").Value, 
                        m_unitOfWork.GetRepository<MeetingActionItem>().Get(int.Parse(matchedAI.Element("Id").Value)));

                    // cellsToAdd.Enqueue(new TableCell(WordprocessingMLHelper.QuickParagraphCreate(matchedAI.Element("Reference").Value)) { TableCellProperties = new TableCellProperties() { TableCellVerticalAlignment = new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center } } });
                    cellsToAdd.Enqueue(
                        new TableCell(actionItemNumber)
                        {
                            TableCellProperties =
                                new TableCellProperties()
                                {
                                    TableCellVerticalAlignment =
                                        new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
                                }
                        });

                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(matchedAI.Element("Description").Value), 
                            new TableCellProperties()
                            {
                                TableCellVerticalAlignment =
                                    new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
                            }));

                    m_Document.AppendStyle(
                        new Style(
                            new ParagraphProperties()
                            {
                                Justification = new Justification() { Val = JustificationValues.Center }
                            }, 
                            new RunProperties() { Bold = new Bold() { Val = true } }
                            )
                        {
                            StyleId = "boldcenter"
                        });

                    m_Document.AppendStyle(
                        new Style(
                            new RunProperties()
                            {
                                Color = new Color() { Val = "FF0000" }, 
                                Caps = new Caps() { Val = true }
                            }
                            )
                        {
                            StyleId = "status", 
                            BasedOn = new BasedOn() { Val = "boldcenter" }
                        });

                    var cellprops = new TableCellProperties()
                    {
                        TableCellVerticalAlignment =
                            new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
                    };
                    var actioneeProps = cellprops.CloneNode(true) as TableCellProperties;
                    actioneeProps.TableCellWidth = new TableCellWidth()
                    {
                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.75)
                    };

                    // linq query extract the nation values from the actionees 
                    var actionees =
                        (from actionee in matchedAI.Element("Actionees").Elements() select actionee.Value).ToArray();
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                string.Join(", ", actionees), 
                                "boldcenter"), 
                            actioneeProps));

                    var exemptProps = cellprops.CloneNode(true) as TableCellProperties;
                    exemptProps.TableCellWidth = new TableCellWidth()
                    {
                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.75)
                    };

                    // linq query to extract the nations that are exempt
                    var exemptions =
                        (from exempt in matchedAI.Element("Exemptions").Elements() select exempt.Value).ToArray();
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                string.Join(", ", exemptions), 
                                "boldcenter"), 
                            exemptProps));

                    var dateProps = cellprops.CloneNode(true) as TableCellProperties;
                    dateProps.TableCellWidth = new TableCellWidth()
                    {
                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.5)
                    };

                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                matchedAI.Element("Deadline").Value +
                                "\n" +
                                (bool.Parse(matchedAI.Element("SilenceProcedure").Value)
                                    ? "Silence Procedure"
                                    : string.Empty), 
                                "boldcenter"), 
                            dateProps));

                    // linq query to extract the exemptions needed
                    // var responses = (from response in matchedAI.Element("RecievedResponses").Elements() select response.Element("DocumentName").Value).ToArray();
                    // response cell is different as it requires the responses to be on a seperare line each.
                    TableCell responsesCell =
                        new TableCell(
                            m_responseWriter.WriteParagraph(
                                matchedAI.Element("RecievedResponses").Elements(), 
                                m_unitOfWork, 
                                m_Document, 
                                m_sharePointConnector, 
                                m_currentUser, 
                                m_withLinks));
                    cellsToAdd.Enqueue(responsesCell);

                    var statusprops = cellprops.CloneNode(true);
                    statusprops.Append(
                        new Shading()
                        {
                            Fill = matchedAI.Element("Status").Value.ToLower() == "closed" ? "009900" : "FFFF00"
                        });
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                matchedAI.Element("Status").Value, 
                                "status"), 
                            statusprops));

                    foreach (var cell in cellsToAdd)
                    {
                        cell.Append(new TableCellProperties(cellBorder()));
                    }

                    while (cellsToAdd.Count > 0)
                    {
                        aiRow.Append(cellsToAdd.Dequeue());
                    }

                    documentTable.Append(aiRow);
                }
            }

            m_Document.AppendTable(documentTable);
        }

        /// <summary>
        /// Creates the hyper-linked AI No element
        /// </summary>
        /// <param name="text"></param>
        /// <param name="actionItem"></param>
        /// <returns></returns>
        private Paragraph CreateReferenceParagraph(string text, MeetingActionItem actionItem)
        {
            var returnValue = default(Paragraph);

            var fileLocationRelativeToDocument = string.Format(
                @"../../{0}/{1}", 
                MeetingZipDirectoryStructure.AgendaDirectory_Record, 
                NumberOrdinal.Ordinal(actionItem.Meeting.Number) + " " + actionItem.Meeting.Group.Name + " " +
                "Meeting Agenda.docx");

            var fileUri = new Uri(
                string.Format("{0}#{1}", fileLocationRelativeToDocument, actionItem.Id), 
                UriKind.RelativeOrAbsolute);
            var hlRelationship = m_Document.AddHyperLinkRelationshipToDocument(
                fileUri, 
                true, 
                "rs" + actionItem.Id.ToString());

            var referenceHyperlinkRun = new Run();
            var referenceRunProperties = new RunProperties();
            var runFont = new RunFonts() { Ascii = "Arial", HighAnsi = "Arial" };
            var color = new Color() { Val = "242990" };

            referenceRunProperties.Append(runFont);

            if (m_withLinks)
            {
                referenceRunProperties.Append(color);
            }

            referenceRunProperties.Append(new Text(text));

            referenceHyperlinkRun.Append(referenceRunProperties);

            if (m_withLinks)
            {
                var reference = new Hyperlink(referenceHyperlinkRun)
                {
                    Id = hlRelationship.Id, 
                };
                returnValue = new Paragraph(reference);
            }
            else
            {
                returnValue = new Paragraph(referenceHyperlinkRun);
            }

            return returnValue;
        }

        /// <summary>
        /// appends headings to the supplied table Table headings
        /// </summary>
        private void AppendTableHeader(Table table)
        {
            TableRow headerRow = new TableRow();

            headerRow.TableRowProperties = new TableRowProperties();

            headerRow.TableRowProperties.Append(new TableHeader());

            Queue<TableCell> headerCells = new Queue<TableCell>();

            m_Document.AppendStyle(
                new Style(
                    new ParagraphProperties()
                    {
                        Justification = new Justification() { Val = JustificationValues.Center }
                    }, 
                    new RunProperties() { Bold = new Bold() { Val = true } }
                    )
                {
                    StyleId = "headerRow"
                });
            m_Document.AppendStyle(
                new Style(
                    new RunProperties() { Color = new Color() { Val = "FF0000" } }
                    )
                {
                    StyleId = "headerRowRed", 
                    BasedOn = new BasedOn() { Val = "headerRow" }
                });

            var props =
                new TableCellProperties(cellBorder())
                {
                    Shading = new Shading() { Fill = "CCCCCC" }, 
                    TableCellVerticalAlignment =
                        new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
                };

            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("AI No", "headerRowRed"), 
                    props.CloneNode(true)));
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Action Item Description", "headerRow"), 
                    props.CloneNode(true)));
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Actionees", "headerRow"), 
                    props.CloneNode(true)));
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Exemptions", "headerRow"), 
                    props.CloneNode(true)));
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Deadline", "headerRow"), 
                    props.CloneNode(true)));
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Responses Received", "headerRow"), 
                    props.CloneNode(true)));
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("STATUS", "headerRowRed"), 
                    props.CloneNode(true)));

            while (headerCells.Count > 0)
            {
                headerRow.Append(headerCells.Dequeue());
            }

            table.Append(headerRow);
        }

        /// <summary>
        /// Writes the row which details the meeting that the action item was raised at
        /// </summary>
        private void WriteMeetingInformation()
        {
        }

        private void WriteActionItemToTable(XNode aiXml)
        {
            foreach (var n in aiXml.ElementsAfterSelf())
            {
                m_Document.AppendParagraph(WordprocessingMLHelper.QuickParagraphCreate(n.ToString()));
            }
        }

        private TableCellBorders cellBorder()
        {
            TableCellBorders borderInfo = new TableCellBorders();
            borderInfo.TopBorder = new TopBorder() { Val = BorderValues.Single, Color = "000000" };
            borderInfo.BottomBorder = new BottomBorder() { Val = BorderValues.Single, Color = "000000" };
            borderInfo.LeftBorder = new LeftBorder() { Val = BorderValues.Single, Color = "000000" };
            borderInfo.RightBorder = new RightBorder() { Val = BorderValues.Single, Color = "000000" };

            return borderInfo;
        }

        /// <summary>
        /// Private struct used to contain the details of the meetings detailed in the report
        /// </summary>
        private struct MeetingDetails
        {
            public int MeetingID;

            public string MeetingNumber;
        }
    }
}
