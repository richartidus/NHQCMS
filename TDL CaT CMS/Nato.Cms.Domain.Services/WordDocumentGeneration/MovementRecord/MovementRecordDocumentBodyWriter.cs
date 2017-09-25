using System;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.Archiving;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    /// <summary>
    /// Responsible for writing out the Movement Record document.
    /// </summary>
    public class MovementRecordDocumentBodyWriter
    {
        /// <summary>
        /// Cell widths to use.
        /// </summary>
        private readonly double[] _cellWidths = { 6.0, 0.63, 2.14, 9.49, 0.75, 7.83, 0.64 };

        /// <summary>
        /// Whether to include hyperlink.
        /// </summary>
        private readonly bool _withHyperlink;

        /// <summary>
        /// Document that the Movement Record will be written to.
        /// </summary>
        private WordprocessingDocumentFacade _wordDocument = default(WordprocessingDocumentFacade);

        /// <summary>
        /// Initializes a new instance of the <see cref="MovementRecordDocumentBodyWriter"/> class.
        /// </summary>
        /// <param name="withHyperlink">Whether to include hyperlink.</param>
        public MovementRecordDocumentBodyWriter(bool withHyperlink = false)
        {
            _withHyperlink = withHyperlink;
        }

        /// <summary>
        /// Writes to the body of the Movement Record document.
        /// </summary>
        /// <param name="wordDocument">Word document to write the Movement Record to.</param>
        /// <param name="movementRecord">The <see cref="MovementRecordModel"/> to use.</param>
        public void WriteDocumentBody(WordprocessingDocumentFacade wordDocument, MovementRecordModel movementRecord)
        {
            _wordDocument = wordDocument;

            // Set document orientation landscape.
            _wordDocument.SetDocumentPageProperties(orientation: PageOrientationValues.Landscape);
            _wordDocument.SetDocumentPageMargins(
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)),
                Convert.ToUInt32(WordprocessingMLHelper.CentimetreToTwip(1.27)));

            // Setup base table properties.
            var documentTable = new Table();
            var tableProps = new TableProperties
            {
                TableWidth = new TableWidth()
                {
                    // 29.1cm (A4) - total margins
                    Width = WordprocessingMLHelper.CentimetreToTwip(27.11).ToString()
                }
            };
            documentTable.Append(tableProps);

            // Add table grid.
            var tableGrid = new TableGrid(
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(_cellWidths[0]) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(_cellWidths[1]) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(_cellWidths[2]) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(_cellWidths[3]) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(_cellWidths[4]) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(_cellWidths[5]) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(_cellWidths[6]) });
            documentTable.Append(tableGrid);

            // Add the table header row.
            documentTable.Append(GenerateTableHeader());

            // Add Single Document header.
            var singleLinkTitleRow = new TableRow();
            singleLinkTitleRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Single Document (SD) CPS", StandardDocumentStyleInformation.TableSubHeaderCollectionStyleId),
                    new TableCellProperties()
                    {
                        GridSpan = new GridSpan() { Val = 7 },
                        Shading = new Shading() { Fill = "CCCCCC" }
                    }));
            documentTable.Append(singleLinkTitleRow);

            // For each configuration item for Single Document change proposals...
            foreach (var singleLink in movementRecord.SingleLinks
                .OrderBy(singleLink => singleLink.ConfigurationItem.CiOrder))
            {
                var configurationItemTitleRow = new TableRow();

                // Add configuration item title.
                configurationItemTitleRow.Append(
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(singleLink.ConfigurationItem.Name, StandardDocumentStyleInformation.TableSubHeaderCollectionItemStyleId),
                        new TableCellProperties() { GridSpan = new GridSpan() { Val = 7 } }));
                documentTable.Append(configurationItemTitleRow);

                // For each change proposal...
                foreach (var record in singleLink.ChangeProposals
                    .OrderBy(record => record.ChangeProposal.SequenceNumber))
                {
                    // Add row to table.
                    documentTable.AppendChild(PopulateSingleLinkRow(movementRecord.Meeting, record));
                }
            }

            // Add Multi Document header.
            var multiLinkTitleRow = new TableRow();
            multiLinkTitleRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Multi Document (MD) CPS", StandardDocumentStyleInformation.TableSubHeaderCollectionStyleId),
                    new TableCellProperties()
                    {
                        GridSpan = new GridSpan() { Val = 7 },
                        Shading = new Shading() { Fill = "CCCCCC" }
                    }));
            documentTable.Append(multiLinkTitleRow);

            // For each Multi Document group...
            foreach (var multiDocumentGroup in movementRecord.MultiLinks
                .OrderBy(multiDocumentGroup => multiDocumentGroup.MultiDocumentGroup.Number))
            {
                var multiLinkGroupRow = new TableRow();

                // Add Multi Document group title.
                multiLinkGroupRow.Append(
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle($"ML{multiDocumentGroup.MultiDocumentGroup.Number}", StandardDocumentStyleInformation.TableSubHeaderCollectionItemStyleId),
                        new TableCellProperties() { GridSpan = new GridSpan() { Val = 7 } }));
                documentTable.Append(multiLinkGroupRow);

                // For each change proposal...
                var records = multiDocumentGroup.ChangeProposals
                    .OrderBy(record => record.ChangeProposal.SequenceNumber);
                foreach (var record in records)
                {
                    // Add row to table.
                    documentTable.AppendChild(PopulateMultiLinkRow(movementRecord.Meeting, multiDocumentGroup, record, record == records.First()));
                }
            }

            _wordDocument.AppendTable(documentTable);
        }

        /// <summary>
        /// Generates the <see cref="TableRow"/> header.
        /// </summary>
        /// <returns>The populated <see cref="TableRow"/> hedaer.</returns>
        private TableRow GenerateTableHeader()
        {
            // Create table header row.
            var headerRow = new TableRow();
            headerRow.TableRowProperties = new TableRowProperties();
            headerRow.TableRowProperties.Append(new TableHeader());

            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("CP No", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[0])));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("LM", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[1])));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Last Action", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[2])));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("CP Title", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[3])));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("OLV", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[4])));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Submissions", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[5])));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Sec", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[6])));

            return headerRow;
        }

        /// <summary>
        /// Generate the Single Document <see cref="ChangeProposal"/> record row.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <param name="record">The <see cref="MovementRecordChangeProposalModel"/> to use.</param>
        /// <returns>The populated Single Document <see cref="ChangeProposal"/> record row.</returns>
        private TableRow PopulateSingleLinkRow(Meeting meeting, MovementRecordChangeProposalModel record)
        {
            var changeProposalRow = new TableRow();

            // Change proposal revision document number.
            changeProposalRow.Append(
                new TableCell(
                    new Paragraph(GenerateRevisionRun(record.ChangeProposalRevision, meeting, MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsSingleLink)),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[0])));

            // Section at last meeting.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(record.SectionAtLastMeeting, StandardDocumentStyleInformation.TableCellCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[1])),
                    new TableCellProperties() { Shading = new Shading() { Fill = "CCCCCC" } });

            // Last action.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(record.LastActionDate, StandardDocumentStyleInformation.TableCellCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[2])));

            // Change proposal title.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreate(record.ChangeProposal.Title),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[3])));

            // Online voting status.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(record.OnlineVotingStatus, SectionStyling(record.OnlineVotingStatus)),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[4])),
                    new TableCellProperties() { Shading = new Shading() { Fill = "CCCCCC" } });

            // Comment sheets...
            var commentSheetRevisionsParagraphs = new Paragraph();
            var commentSheetsRevision = record.CommentSheetsRevision(meeting)
                .OrderBy(commentSheetRevision => commentSheetRevision.Meeting.Id)
                .ThenBy(commentSheetRevision => commentSheetRevision.Document.Originator.Abbreviation);
            foreach (var commentSheetRevision in commentSheetsRevision)
            {
                // Add revision link.
                commentSheetRevisionsParagraphs.Append(GenerateRevisionRun(commentSheetRevision, meeting, MeetingZipDirectoryStructure.SubmissionDirectoryPreviousMeetingCommentSheets));

                // If this is not the last revision, add a newline break.
                if (commentSheetRevision != commentSheetsRevision.Last())
                {
                    commentSheetRevisionsParagraphs.Append(new Break());
                }
            }

            changeProposalRow.Append(
                new TableCell(
                    commentSheetRevisionsParagraphs,
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[5])));

            // Last movement in meeting.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(record.LastMovementInMeeting, SectionStyling(record.LastMovementInMeeting)),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[6])),
                    new TableCellProperties() { Shading = new Shading() { Fill = "CCCCCC" } });

            return changeProposalRow;
        }

        /// <summary>
        /// Generate the Multi Document <see cref="ChangeProposal"/> record row.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <param name="multiDocumentGroup">The Multi Document collection for this record.</param>
        /// <param name="record">The <see cref="MovementRecordChangeProposalModel"/> to use.</param>
        /// <param name="firstRow">Whether this is the first row in the Multi Document collection.</param>
        /// <returns>The populated Multi Document <see cref="ChangeProposal"/> record row.</returns>
        private TableRow PopulateMultiLinkRow(Meeting meeting, MovementRecordMultiLinkModel multiDocumentGroup, MovementRecordChangeProposalModel record, bool firstRow)
        {
            var changeProposalRow = new TableRow();

            // Change proposal revision document number.
            changeProposalRow.Append(
                new TableCell(
                    new Paragraph(GenerateRevisionRun(record.ChangeProposalRevision, meeting, MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsMultiLink)),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[0])));

            // Section at last meeting.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(record.SectionAtLastMeeting, StandardDocumentStyleInformation.TableCellCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[1])),
                    new TableCellProperties() { Shading = new Shading() { Fill = "CCCCCC" } });

            // Last action.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(record.LastActionDate, StandardDocumentStyleInformation.TableCellCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[2])));

            // Is this the first record of the collection?
            if (firstRow)
            {
                // Change proposal title.
                changeProposalRow.Append(
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreate(record.ChangeProposal.Title),
                        WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[3]),
                        new TableCellProperties { VerticalMerge = new VerticalMerge() { Val = MergedCellValues.Restart } }));
            }
            else
            {
                // Placeholder for merge cells.
                changeProposalRow.Append(
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreate(string.Empty),
                        WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[3]),
                        new TableCellProperties { VerticalMerge = new VerticalMerge() { Val = MergedCellValues.Continue } }));
            }

            // Online voting status.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(record.OnlineVotingStatus, SectionStyling(record.OnlineVotingStatus)),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[4])),
                    new TableCellProperties() { Shading = new Shading() { Fill = "CCCCCC" } });

            // Is this the first record of the collection?
            if (firstRow)
            {
                // Multi Document comment sheets...
                var commentSheetRevisionsParagraphs = new Paragraph();
                var commentSheetsRevision = multiDocumentGroup.CommentSheetsRevision(meeting)
                    .OrderBy(commentSheetRevision => commentSheetRevision.Meeting.Id)
                    .ThenBy(commentSheetRevision => commentSheetRevision.Document.Originator.Abbreviation);
                foreach (var commentSheetRevision in commentSheetsRevision)
                {
                    // Add revision link.
                    commentSheetRevisionsParagraphs.Append(GenerateRevisionRun(commentSheetRevision, meeting, MeetingZipDirectoryStructure.SubmissionDirectoryPreviousMeetingCommentSheets));

                    // If this is not the last revision, add a newline break.
                    if (commentSheetRevision != commentSheetsRevision.Last())
                    {
                        commentSheetRevisionsParagraphs.Append(new Break());
                    }
                }

                changeProposalRow.Append(
                    new TableCell(
                        commentSheetRevisionsParagraphs,
                        WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[5]),
                        new TableCellProperties { VerticalMerge = new VerticalMerge() { Val = MergedCellValues.Restart } }));
            }
            else
            {
                // Placeholder for merge cells.
                changeProposalRow.Append(
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreate(string.Empty),
                        WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[5]),
                        new TableCellProperties { VerticalMerge = new VerticalMerge() { Val = MergedCellValues.Continue } }));
            }

            // Last movement in meeting.
            changeProposalRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle(record.LastMovementInMeeting, SectionStyling(record.LastMovementInMeeting)),
                    WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Top, _cellWidths[6])),
                    new TableCellProperties() { Shading = new Shading() { Fill = "CCCCCC" } });

            return changeProposalRow;
        }

        /// <summary>
        /// Generates a <see cref="Revision"/> paragraph with hyperlinks.
        /// </summary>
        /// <param name="revision">The <see cref="Revision"/> to use.</param>
        /// <param name="meeting">The <see cref="Meeting"/> the movment record is for.</param>
        /// <param name="revisionFolder">The folder that contains the document.</param>
        /// <returns>The <see cref="Revision"/> paragraph.</returns>
        private Run GenerateRevisionRun(Revision revision, Meeting meeting, string revisionFolder)
        {
            var revisionParagraph = default(Run);

            // Bold if this revision was raised at this meeting.
            var runProperties = new RunProperties
            {
                Bold = new Bold { Val = revision.Meeting.Id == meeting.Id }
            };

            // Create the default paragraph.
            revisionParagraph = new Run(runProperties, new Text(revision.DocumentNumberForRevision));

            // Should we include hyperlink?
            if (_withHyperlink)
            {
                // Generate hyperlink if published file is available.
                if (revision.PublishedFile != null)
                {
                    var fileLocationRelativeToDocument = $@"../../{revisionFolder}/{revision.PublishedFile.FullFileName}";
                    var fileUri = new Uri(fileLocationRelativeToDocument, UriKind.RelativeOrAbsolute);
                    var fileHyperlink = _wordDocument.AddHyperLinkRelationshipToDocument(fileUri, true);

                    // Bold if this revision was raised at this meeting.
                    var runHyperlinkProperties = new RunProperties
                    {
                        Bold = new Bold { Val = revision.Meeting.Id == meeting.Id }
                    };

                    // Update paragraph with hyperlink.
                    revisionParagraph = new Run(new Hyperlink(new Run(runHyperlinkProperties, new Text(revision.DocumentNumberForRevision)))
                    {
                        Id = fileHyperlink.Id
                    });
                }
            }

            return revisionParagraph;
        }

        /// <summary>
        /// Determines the section styling to apply.
        /// </summary>
        /// <param name="section">The section to use.</param>
        /// <returns>The sections styling to apply.</returns>
        private string SectionStyling(string section)
        {
            var returnStyle = StandardDocumentStyleInformation.TableCellCenteredBoldStyleId;

            if (section == "B")
            {
                returnStyle = StandardDocumentStyleInformation.TableCellCenteredBoldRedStyleId;
            }
            else if (section == "F")
            {
                returnStyle = StandardDocumentStyleInformation.TableCellCenteredBoldGreenStyleId;
            }

            return returnStyle;
        }
    }
}
