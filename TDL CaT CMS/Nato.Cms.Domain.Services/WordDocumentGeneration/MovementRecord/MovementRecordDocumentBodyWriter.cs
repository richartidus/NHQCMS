using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    /// <summary>
    /// Responsible for writing the body of the movement record word document
    /// </summary>
    public class MovementRecordDocumentBodyWriter
    {
        private readonly IMovementRecordDLCPWriter m_dlcpWriter;

        private readonly IMovementRecordSubmissionWriter m_submissionWriter;

        private WordprocessingDocumentFacade m_Document = default(WordprocessingDocumentFacade);

        private XDocument m_movementRecordXmlReport = default(XDocument);

        public MovementRecordDocumentBodyWriter(
            IMovementRecordSubmissionWriter submissionWriter, 
            IMovementRecordDLCPWriter dlcpWriter)
        {
            m_submissionWriter = submissionWriter;
            m_dlcpWriter = dlcpWriter;
        }

        public void WriteDocumentBody(
            XDocument movementRecordXml, 
            WordprocessingDocumentFacade wordDocument, 
            UnitOfWork unitOfWork, 
            bool withLinks)
        {
            m_movementRecordXmlReport = movementRecordXml;
            m_Document = wordDocument;

            DocDefaults documentDefaultStyling = new DocDefaults();
            ParagraphPropertiesDefault documentDefaultParagraphStyling = new ParagraphPropertiesDefault();
            RunPropertiesDefault documentRunDefaults = new RunPropertiesDefault();
            RunPropertiesBaseStyle baseRunStyle = new RunPropertiesBaseStyle();
            baseRunStyle.FontSize = new FontSize() { Val = "20" };
            baseRunStyle.RunFonts = new RunFonts() { Ascii = "Calibri" };
            documentRunDefaults.RunPropertiesBaseStyle = baseRunStyle;
            documentDefaultStyling.RunPropertiesDefault = documentRunDefaults;
            documentDefaultStyling.ParagraphPropertiesDefault = documentDefaultParagraphStyling;
            m_Document.AppendDocumentDefaultStyle(documentDefaultStyling);

            m_Document.SetDocumentPageProperties(orientation: PageOrientationValues.Landscape);
            m_Document.SetDocumentPageMargins(
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)), 
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)));
            var documentRoot = movementRecordXml.Root;

            Table documentTable = new Table();
            TableProperties tableProps = new TableProperties(
                new TableWidth() { Width = "15369", Type = TableWidthUnitValues.Dxa });
            documentTable.Append(tableProps);

            TableGrid tableGrid = new TableGrid(
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(6) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(0.635) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.2225) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(10) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(0.635) }, 
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(8.5) }, 
                new GridColumn());
            documentTable.Append(tableGrid);

            AppendTableHeaderToTable(documentTable);

            m_Document.AppendStyle(m_submissionWriter.SubmissionStyle());
            m_Document.AppendStyle(m_submissionWriter.NewSubmissionStyle());
            m_Document.AppendStyle(m_dlcpWriter.DlcpStyle());
            m_Document.AppendStyle(m_dlcpWriter.NewDlcpStyle());

            var singleDocuments = documentRoot.Elements("SingleDocument");

            var multiDocuments = documentRoot.Elements("MultiDocument");

            // write SL heading to the document
            TableRow slHeading = new TableRow();
            m_Document.AppendStyle(
                new Style(
                    new ParagraphProperties() { SpacingBetweenLines = new SpacingBetweenLines() { Before = "200" } }, 
                    new RunProperties()
                    {
                        Color = new Color() { Val = "FFFFFF" }, 
                        Bold = new Bold() { Val = true }, 
                        FontSize = new FontSize() { Val = "24" }
                    })
                {
                    StyleId = "slheading"
                });
            m_Document.AppendStyle(
                new Style(
                    new RunProperties()
                    {
                        Color = new Color() { Val = "00FF00" }, 
                        Bold = new Bold() { Val = true }, 
                        Italic = new Italic() { Val = true }
                    }, 
                    new ParagraphProperties()
                    {
                        Justification = new Justification() { Val = JustificationValues.Center }
                    })
                {
                    StyleId = "green"
                });
            m_Document.AppendStyle(
                new Style(
                    new RunProperties()
                    {
                        Color = new Color() { Val = "FF0000" }, 
                        Bold = new Bold() { Val = true }, 
                        Italic = new Italic() { Val = true }
                    }, 
                    new ParagraphProperties()
                    {
                        Justification = new Justification() { Val = JustificationValues.Center }
                    })
                {
                    StyleId = "red"
                });
            TableCell slHeadingCell =
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Single Link (SL) DLCPS", "slheading"))
                {
                    TableCellProperties =
                        new TableCellProperties()
                        {
                            Shading = new Shading() { Fill = "CCCCCC" }, 
                            GridSpan = new GridSpan() { Val = 9 }, 
                            TableCellVerticalAlignment =
                                new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
                        }
                };
            slHeading.Append(slHeadingCell);
            documentTable.Append(slHeading);

            m_Document.AppendStyle(
                new Style(
                    new ParagraphProperties() { SpacingBetweenLines = new SpacingBetweenLines() { Before = "200" } }, 
                    new RunProperties() { Bold = new Bold() { Val = true }, FontSize = new FontSize() { Val = "24" } })
                {
                    StyleId = "cititle"
                });
            m_Document.AppendStyle(
                new Style(
                    new ParagraphProperties()
                    {
                        Justification = new Justification() { Val = JustificationValues.Center }
                    })
                {
                    StyleId = "center"
                });

            foreach (var singleDocument in singleDocuments)
            {
                // write CI to the document
                TableRow ciRow = new TableRow();
                TableCell ciDetailCell =
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            singleDocument.Element("DocumentStandardName").Value, 
                            "cititle"))
                    {
                        TableCellProperties =
                            new TableCellProperties() { GridSpan = new GridSpan() { Val = 9 } }
                    };
                ciRow.Append(ciDetailCell);
                documentTable.Append(ciRow);

                // select all SL that match the CI
                foreach (var changeProposal in singleDocument.Elements("ChangeProposal"))
                {
                    Queue<TableCell> cellsToAdd = new Queue<TableCell>();
                    TableRow slRow = new TableRow();

                    slRow.TableRowProperties = new TableRowProperties() { };

                    // DLCP
                    // cellsToAdd.Enqueue(new TableCell(WordprocessingMLHelper.QuickParagraphCreate(singleLink.Element("LongNumber").Value)));
                    // cellsToAdd.Enqueue(new TableCell(m_dlcpWriter.WriteParagraph(changeProposal),
                    // new TableCellProperties() { TableCellWidth = new TableCellWidth() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(6), Type = TableWidthUnitValues.Dxa } }
                    // ));
                    var movementRecordParagraphWriter = new MovementRecordParagraphWriter();
                    var changeProposalRevision =
                        unitOfWork.GetRepository<Revision>().Get(int.Parse(changeProposal.Element("Id").Value));

                    cellsToAdd.Enqueue(
                        new TableCell(
                            movementRecordParagraphWriter.ChangeProposal(changeProposalRevision)
                                .WithLinks(withLinks)
                                .WordDocument(wordDocument)
                                .GetParagraph(), 
                            new TableCellProperties()
                            {
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(6), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                            }
                            ));

                    // Section last meeting
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                changeProposal.Element("SectionAtLastMeeting").Value, 
                                "center"), 
                            new TableCellProperties()
                            {
                                Shading = new Shading() { Fill = "CCCCCC" }, 
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(0.635), 
                                        Type = TableWidthUnitValues.Dxa
                                    }, 
                                TableCellVerticalAlignment =
                                    new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
                            }));

                    // Last Action
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(changeProposal.Element("LastAction").Value), 
                            new TableCellProperties()
                            {
                                TableCellWidth = new TableCellWidth()
                                {
                                    Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.2225), 
                                    Type = TableWidthUnitValues.Dxa
                                }
                            }
                            ));

                    // DLCP Title
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(
                                changeProposal.Element("ChangeProposalTitle").Value), 
                            new TableCellProperties()
                            {
                                TableCellWidth = new TableCellWidth()
                                {
                                    Width = WordprocessingMLHelper.CentimetreToTwipAsString(10), 
                                    Type = TableWidthUnitValues.Dxa
                                }
                            }
                            ));

                    // Online voting Status
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                changeProposal.Element("OnlineVotingStatus").Value, 
                                changeProposal.Element("OnlineVotingStatus").Value == "F" ? "green" : "red"), 
                            new TableCellProperties()
                            {
                                Shading = new Shading() { Fill = "CCCCCC" }, 
                                TableCellVerticalAlignment =
                                    new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }, 
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(0.635), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                            }));

                    // Comment sheets               
                    var commentSheets = changeProposal.Elements("CommentSheet")
                        .OrderBy(csElement => csElement.Element("MeetingSubmitted").Attribute("MeetingId").Value)
                        .ThenBy(csElement => csElement.Element("Originator").Value);

                    var singleLinkSubmissions = new List<Paragraph>();

                    // for each comment sheet...
                    foreach (var commentSheet in commentSheets)
                    {
                        var commentSheetRevisionId = int.Parse(commentSheet.FirstAttribute.Value);
                        var databaseFetchedCommentSheets =
                            unitOfWork.GetRepository<Revision>().Get(commentSheetRevisionId);
                        movementRecordParagraphWriter = new MovementRecordParagraphWriter();
                        var paragraph =
                            movementRecordParagraphWriter.CommentSheet(databaseFetchedCommentSheets)
                                .WithLinks(true)
                                .WordDocument(m_Document)
                                .GetParagraph();
                        singleLinkSubmissions.Add(paragraph);
                    }

                    if (!commentSheets.Any())
                    {
                        singleLinkSubmissions.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
                    }

                    TableCell commentsCell = new TableCell(singleLinkSubmissions);
                    commentsCell.Append(
                        new TableCellProperties()
                        {
                            TableCellWidth =
                                new TableCellWidth()
                                {
                                    Width = WordprocessingMLHelper.CentimetreToTwipAsString(8.3), 
                                    Type = TableWidthUnitValues.Dxa
                                }
                        }
                        );
                    cellsToAdd.Enqueue(commentsCell);

                    // Last movement in voting period
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(
                                changeProposal.Element("LastMovementInMeetingPeriod").Value), 
                            new TableCellProperties()
                            {
                                Shading = new Shading() { Fill = "CCCCCC" }, 
                                TableCellVerticalAlignment =
                                    new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }, 
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(0.635), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                            }));

                    foreach (var cell in cellsToAdd)
                    {
                        cell.Append(new TableCellProperties(dlcpInformationCellBorder()));
                    }

                    // add to the row
                    while (cellsToAdd.Count > 0)
                    {
                        slRow.AppendChild<TableCell>(cellsToAdd.Dequeue());
                    }

                    // append the row
                    documentTable.AppendChild<TableRow>(slRow);
                }
            }

            // write SL heading to the document
            TableRow mlHeading = new TableRow();
            TableCell mlHeadingCell =
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Multi Link (ML) DLCPS", "slheading"))
                {
                    TableCellProperties =
                        new TableCellProperties()
                        {
                            Shading = new Shading() { Fill = "CCCCCC" }, 
                            GridSpan = new GridSpan() { Val = 9 }
                        }
                };
            mlHeading.Append(mlHeadingCell);
            documentTable.Append(mlHeading);

            foreach (var multiDocument in multiDocuments)
            {
                // write CI to the document
                TableRow mlGroupRow = new TableRow();
                TableCell mlGroupCell =
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                            "ML" + multiDocument.Element("MultiLinkNumber").Value, 
                            "cititle"))
                    {
                        TableCellProperties =
                            new TableCellProperties() { GridSpan = new GridSpan() { Val = 9 } }
                    };
                mlGroupRow.Append(mlGroupCell);
                documentTable.Append(mlGroupRow);

                var changeProposals = multiDocument.Elements("ChangeProposal");

                foreach (var changeProposal in changeProposals)
                {
                    // write the details!!!
                    Queue<TableCell> cellsToAdd = new Queue<TableCell>();
                    TableRow mlRow = new TableRow();
                    var movementRecordParagraphWriter = new MovementRecordParagraphWriter();
                    var id = int.Parse(changeProposal.Element("Id").Value);
                    var changeProposalRevision = unitOfWork.GetRepository<Revision>().Get(id);

                    // DLCP
                    // cellsToAdd.Enqueue(new TableCell(WordprocessingMLHelper.QuickParagraphCreate(mlDLCP.Element("LongNumber").Value)));
                    cellsToAdd.Enqueue(
                        new TableCell(
                            movementRecordParagraphWriter.ChangeProposal(changeProposalRevision)
                                .WithLinks(withLinks)
                                .WordDocument(wordDocument)
                                .GetParagraph(), 
                            new TableCellProperties()
                            {
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(5.5), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                            }
                            ));

                    // Section last meeting
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(
                                changeProposal.Element("SectionAtLastMeeting").Value), 
                            new TableCellProperties()
                            {
                                Shading = new Shading() { Fill = "CCCCCC" }, 
                                TableCellVerticalAlignment =
                                    new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }, 
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(0.635), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                            }));

                    // Last Action
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(changeProposal.Element("LastAction").Value), 
                            new TableCellProperties()
                            {
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.2225), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                            }
                            ));

                    // DLCP Title
                    if (changeProposal == changeProposals.First())
                    {
                        cellsToAdd.Enqueue(
                            new TableCell(
                                WordprocessingMLHelper.QuickParagraphCreate(
                                    changeProposal.Element("ChangeProposalTitle").Value), 
                                new TableCellProperties()
                                {
                                    VerticalMerge = new VerticalMerge() { Val = MergedCellValues.Restart }, 
                                    TableCellVerticalAlignment =
                                        new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }, 
                                    TableCellWidth = new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(10), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                                }));
                    }
                    else
                    {
                        cellsToAdd.Enqueue(
                            new TableCell(
                                WordprocessingMLHelper.QuickParagraphCreate(string.Empty), 
                                new TableCellProperties()
                                {
                                    VerticalMerge = new VerticalMerge() { Val = MergedCellValues.Continue }, 
                                    TableCellVerticalAlignment =
                                        new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }, 
                                    TableCellWidth = new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(10), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                                }));
                    }

                    // Online voting Status
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(
                                changeProposal.Element("OnlineVotingStatus").Value, 
                                changeProposal.Element("OnlineVotingStatus").Value == "F" ? "green" : "red"), 
                            new TableCellProperties()
                            {
                                Shading = new Shading() { Fill = "CCCCCC" }, 
                                TableCellVerticalAlignment =
                                    new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }, 
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(0.635), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                            }));

                    // Comment sheets

                    // group comment sheets together
                    if (changeProposal == changeProposals.First())
                    {
                        var commentSheets = multiDocument.Elements("CommentSheet").ToList();

                        foreach (var cp in multiDocument.Elements("ChangeProposal"))
                        {
                            commentSheets.AddRange(cp.Elements("CommentSheet"));
                        }

                        commentSheets = commentSheets
                            .OrderBy(csElement => csElement.Element("MeetingSubmitted").Attribute("MeetingId").Value)
                            .ThenBy(csElement => csElement.Element("Originator").Value).ToList();

                        var multiLinkSubmissions = new List<Paragraph>();

                        // for each comment sheet...
                        foreach (var commentSheet in commentSheets)
                        {
                            var commentSheetRevisionId = int.Parse(commentSheet.FirstAttribute.Value);
                            var databaseFetchedCommentSheets =
                                unitOfWork.GetRepository<Revision>().Get(commentSheetRevisionId);
                            movementRecordParagraphWriter = new MovementRecordParagraphWriter();
                            var paragraph =
                                movementRecordParagraphWriter.CommentSheet(databaseFetchedCommentSheets)
                                    .WithLinks(true)
                                    .WordDocument(m_Document)
                                    .GetParagraph();
                            multiLinkSubmissions.Add(paragraph);
                        }

                        if (!commentSheets.Any())
                        {
                            multiLinkSubmissions.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
                        }

                        TableCell commentsCell = new TableCell(multiLinkSubmissions);
                        commentsCell.Append(
                            new TableCellProperties()
                            {
                                VerticalMerge = new VerticalMerge() { Val = MergedCellValues.Restart }, 
                                TableCellWidth = new TableCellWidth()
                                {
                                    Width = WordprocessingMLHelper.CentimetreToTwipAsString(8), 
                                    Type = TableWidthUnitValues.Dxa
                                }
                            }
                            );
                        cellsToAdd.Enqueue(commentsCell);
                    }
                    else
                    {
                        TableCell commentsCell = new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
                        commentsCell.Append(
                            new TableCellProperties()
                            {
                                VerticalMerge = new VerticalMerge() { Val = MergedCellValues.Continue }, 
                                TableCellWidth = new TableCellWidth()
                                {
                                    Width = WordprocessingMLHelper.CentimetreToTwipAsString(8), 
                                    Type = TableWidthUnitValues.Dxa
                                }
                            }
                            );
                        cellsToAdd.Enqueue(commentsCell);
                    }

                    // Last movement in voting period
                    cellsToAdd.Enqueue(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(
                                changeProposal.Element("LastMovementInMeetingPeriod").Value), 
                            new TableCellProperties()
                            {
                                Shading = new Shading() { Fill = "CCCCCC" }, 
                                TableCellVerticalAlignment =
                                    new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }, 
                                TableCellWidth =
                                    new TableCellWidth()
                                    {
                                        Width = WordprocessingMLHelper.CentimetreToTwipAsString(0.635), 
                                        Type = TableWidthUnitValues.Dxa
                                    }
                            }));

                    foreach (var cell in cellsToAdd)
                    {
                        cell.Append(new TableCellProperties(dlcpInformationCellBorder()));
                    }

                    // add to the row
                    while (cellsToAdd.Count > 0)
                    {
                        mlRow.AppendChild<TableCell>(cellsToAdd.Dequeue());
                    }

                    // append the row
                    documentTable.AppendChild<TableRow>(mlRow);
                }
            }

            m_Document.AppendTable(documentTable);
        }

        private void AppendTableHeaderToTable(Table table)
        {
            TableRow headerRow = new TableRow();

            headerRow.TableRowProperties = new TableRowProperties();

            headerRow.TableRowProperties.Append(new TableHeader());

            Queue<TableCell> headerCells = new Queue<TableCell>();

            var cellProperties = new TableCellProperties(dlcpInformationCellBorder());
            cellProperties.Append(
                new TableCellWidth(), 
                new Shading() { Fill = "CCCCCC" }, 
                new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
                );
            var style =
                new Style(
                    new ParagraphProperties()
                    {
                        Justification = new Justification() { Val = JustificationValues.Center }
                    }, 
                    new RunProperties() { Bold = new Bold() { Val = true }, FontSize = new FontSize() { Val = "24" } })
                {
                    StyleId = "99"
                };
            m_Document.AppendStyle(style);

            cellProperties.GetFirstChild<TableCellWidth>().Width = WordprocessingMLHelper.CentimetreToTwipAsString(5.5);
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("CP No", "99"), 
                    cellProperties.CloneNode(true)));

            cellProperties.GetFirstChild<TableCellWidth>().Width = WordprocessingMLHelper.CentimetreToTwipAsString(
                0.635);
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("LM", "99"), 
                    cellProperties.CloneNode(true)));

            cellProperties.GetFirstChild<TableCellWidth>().Width =
                WordprocessingMLHelper.CentimetreToTwipAsString(2.2225);
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Last Action", "99"), 
                    cellProperties.CloneNode(true)));

            cellProperties.GetFirstChild<TableCellWidth>().Width = WordprocessingMLHelper.CentimetreToTwipAsString(10);
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("CP Title", "99"), 
                    cellProperties.CloneNode(true)));

            cellProperties.GetFirstChild<TableCellWidth>().Width = WordprocessingMLHelper.CentimetreToTwipAsString(
                0.635);
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("OLV", "99"), 
                    cellProperties.CloneNode(true)));

            cellProperties.GetFirstChild<TableCellWidth>().Width = WordprocessingMLHelper.CentimetreToTwipAsString(8);
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Submissions", "99"), 
                    cellProperties.CloneNode(true)));

            cellProperties.GetFirstChild<TableCellWidth>().Width = WordprocessingMLHelper.CentimetreToTwipAsString(
                0.635);
            headerCells.Enqueue(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Sec", "99"), 
                    cellProperties.CloneNode(true)));

            while (headerCells.Count > 0)
            {
                headerRow.Append(headerCells.Dequeue());
            }

            table.Append(headerRow);
        }

        private TableCellBorders dlcpInformationCellBorder()
        {
            TableCellBorders borderInfo = new TableCellBorders();
            borderInfo.TopBorder = new TopBorder() { Val = BorderValues.Single, Color = "000000" };
            borderInfo.BottomBorder = new BottomBorder() { Val = BorderValues.Single, Color = "000000" };
            borderInfo.LeftBorder = new LeftBorder() { Val = BorderValues.Single, Color = "000000" };
            borderInfo.RightBorder = new RightBorder() { Val = BorderValues.Single, Color = "000000" };

            return borderInfo;
        }
    }
}
