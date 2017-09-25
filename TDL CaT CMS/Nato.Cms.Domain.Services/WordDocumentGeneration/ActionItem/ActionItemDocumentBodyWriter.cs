using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.Archiving;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem
{
    /// <summary>
    /// Responsible for writing out the Action Item Status List document.
    /// </summary>
    public class ActionItemDocumentBodyWriter
    {
        /// <summary>
        /// Whether to include hyperlink.
        /// </summary>
        private readonly bool _withHyperlink;

        /// <summary>
        /// Document that the Action Item Status List will be written to.
        /// </summary>
        private WordprocessingDocumentFacade _wordDocument = default(WordprocessingDocumentFacade);

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemDocumentBodyWriter"/> class.
        /// </summary>
        /// <param name="withHyperlink">Whether to include hyperlink.</param>
        public ActionItemDocumentBodyWriter(bool withHyperlink = false)
        {
            _withHyperlink = withHyperlink;
        }

        /// <summary>
        /// Writes to the body of the Action Item Status List document.
        /// </summary>
        /// <param name="wordDocument">Word document to write the Action Item Status List to.</param>
        /// <param name="meeting">The <see cref="Meeting"/> of the Action Item Status List.</param>
        /// <param name="meetingActionItems">Tbe <see cref="BaseActionItem"/>s of the <see cref="Meeting"/>.</param>
        public void WriteDocumentBody(WordprocessingDocumentFacade wordDocument, Meeting meeting, IEnumerable<BaseActionItem> meetingActionItems)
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
                    Width = WordprocessingMLHelper.CentimetreToTwip(26.56).ToString()
                }
            };
            documentTable.Append(tableProps);

            // Add table grid.
            var tableGrid = new TableGrid(
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(1) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(6) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.75) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.75) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.5) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(7) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(1.25) });
            documentTable.Append(tableGrid);

            // Add the table header row.
            documentTable.Append(GenerateTableHeader());

            // Determine what meetings have open action items.
            var meetingsWithOpenActionItems = meetingActionItems
                .Select(actionItem => actionItem.MeetingRaisedAt)
                .Distinct()
                .OrderBy(actionItemMeeting => actionItemMeeting.End);

            // For each meeting that has an open action item...
            foreach (var actionItemMeeting in meetingsWithOpenActionItems)
            {
                // Add meeting number detail.
                var meetingRow = new TableRow();
                meetingRow.Append(
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle($"Meeting {actionItemMeeting.Number} Action Items", StandardDocumentStyleInformation.TableSubHeaderStyleId),
                        new TableCellProperties() { GridSpan = new GridSpan() { Val = 7 } }));
                documentTable.Append(meetingRow);

                // For each open action item...
                foreach (var actionItem in meetingActionItems
                    .Where(actionItem => actionItem.MeetingRaisedAt.Id == actionItemMeeting.Id)
                    .OrderBy(actionItem => actionItem.Number))
                {
                    var actionItemRow = new TableRow();

                    // Action Item Number (with link to Record Of Meeting).
                    actionItemRow.Append(
                        new TableCell(
                            GenerateActionItemLink(actionItem),
                            WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));

                    // Description.
                    actionItemRow.Append(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreate(actionItem.Description),
                            WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));

                    // Actionees.
                    actionItemRow.Append(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(GenerateActionees(actionItem), StandardDocumentStyleInformation.TableCellCenteredBoldStyleId),
                            WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));

                    // Exemptees.
                    actionItemRow.Append(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(GenerateExemptees(actionItem), StandardDocumentStyleInformation.TableCellCenteredBoldStyleId),
                            WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));

                    // Deadline.
                    var deadlineParagraphs = new List<Paragraph>
                    {
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(actionItem.Deadline.ToString("dd-MMM-yyyy"), StandardDocumentStyleInformation.TableCellCenteredBoldStyleId)
                    };
                    if (actionItem.SilenceProcedure)
                    {
                        deadlineParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle("Silence Procedure", StandardDocumentStyleInformation.TableCellCenteredBoldStyleId));
                    }

                    actionItemRow.Append(
                        new TableCell(deadlineParagraphs)
                        {
                            TableCellProperties = WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)
                        });

                    // Responses.
                    actionItemRow.Append(
                        new TableCell(GenerateResponses(meeting, actionItem))
                        {
                            TableCellProperties = WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)
                        });

                    // Status.
                    var actionItemState = AgendaItemElementState.Open;
                    var recordActionItem = actionItem as RecordActionItem;
                    if (recordActionItem == null)
                    {
                        // Not a record action item, so state is based on accepting responses.
                        actionItemState = actionItem.AcceptingResponses
                            ? AgendaItemElementState.Open
                            : AgendaItemElementState.Closed;
                    }
                    else
                    {
                        // A record action item, so use the state itself.
                        actionItemState = recordActionItem.State;
                    }

                    var statusCellProperties = WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center);
                    statusCellProperties.Append(new Shading()
                    {
                        Fill = actionItemState == AgendaItemElementState.Open ? "FFFF00" : "009900"
                    });

                    actionItemRow.Append(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(actionItemState.ToString(), StandardDocumentStyleInformation.TableCellCenteredStatusStyleId),
                            statusCellProperties));

                    // Add row to table.
                    documentTable.Append(actionItemRow);
                }
            }

            _wordDocument.AppendTable(documentTable);
        }

        /// <summary>
        /// Generates a paragraph for the <see cref="BaseActionItem"/> link.
        /// </summary>
        /// <param name="actionItem">The <see cref="BaseActionItem"/> to use.</param>
        /// <returns>The generated paragraph.</returns>
        private Paragraph GenerateActionItemLink(BaseActionItem actionItem)
        {
            // Create default Record of Meeting name run.
            OpenXmlElement actionItemNameRun = new Run(new Text(actionItem.FormattedNumber));

            // Should we include hyperlink?
            if (_withHyperlink)
            {
                // Link to the Record of Meeting document.
                var documentName = $"Record of the {NumberOrdinal.Ordinal(actionItem.Meeting.Number)} {actionItem.Meeting.Group.Name} Meeting.docx";
                var fileLocationRelativeToDocument = $@"../../{MeetingZipDirectoryStructure.AgendaDirectoryRecordOfMeeting}/{documentName}";

                // If Record of Meeting doesn't exist, link to Agenda document instead.
                if (actionItem.Meeting.RecordOfMeeting == null)
                {
                    documentName = $"{NumberOrdinal.Ordinal(actionItem.Meeting.Number)} {actionItem.Meeting.Group.Name} Meeting Agenda.docx";
                    fileLocationRelativeToDocument = $@"../../{MeetingZipDirectoryStructure.AgendaDirectoryAgenda}/{documentName}";
                }

                var fileUri = new Uri($"{fileLocationRelativeToDocument}#ai{actionItem.FormattedNumber}", UriKind.RelativeOrAbsolute);
                var fileHyperlink = _wordDocument.AddHyperLinkRelationshipToDocument(fileUri, true);

                // Update Record of Meeting name run with hyperlink.
                actionItemNameRun = new Hyperlink(new Run(new Text(actionItem.FormattedNumber)))
                {
                    Id = fileHyperlink.Id
                };
            }

            var paragraph = new Paragraph(actionItemNameRun);
            WordprocessingMLHelper.AddBookmark(paragraph, $"ai{actionItem.FormattedNumber}");
            return paragraph;
        }

        /// <summary>
        /// Generates actionees display value.
        /// </summary>
        /// <param name="actionItem">The <see cref="BaseActionItem"/> to use.</param>
        /// <returns>The actionees display value.</returns>
        private string GenerateActionees(BaseActionItem actionItem)
        {
            var returnValue = "Nations and SCs";

            if (actionItem.IncludeAllActionees == false)
            {
                returnValue = string.Empty;

                var actionees = actionItem.ExplicitlyIncludedActionees.OrderBy(actionee => actionee.Abbreviation);
                foreach (var actionee in actionees)
                {
                    if (actionees.Count() == 1 || actionee == actionees.Last())
                    {
                        returnValue += actionee.Abbreviation;
                    }
                    else
                    {
                        returnValue += $"{actionee.Abbreviation}, ";
                    }
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Generates exemptees display value.
        /// </summary>
        /// <param name="actionItem">The <see cref="BaseActionItem"/> to use.</param>
        /// <returns>The exemptees display value.</returns>
        private string GenerateExemptees(BaseActionItem actionItem)
        {
            var returnValue = string.Empty;

            var actionees = actionItem.SelfExemptedActionees.OrderBy(actionee => actionee.Abbreviation);
            foreach (var actionee in actionees)
            {
                if (actionees.Count() == 1 || actionee == actionees.Last())
                {
                    returnValue += actionee.Abbreviation;
                }
                else
                {
                    returnValue += $"{actionee.Abbreviation}, ";
                }
            }

            return returnValue;
        }

        /// <summary>
        /// Generates paragraphs for the <see cref="BaseActionItem"/> <see cref="ActionItemResponse"/>s.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <param name="actionItem">The <see cref="BaseActionItem"/> to use.</param>
        /// <returns>The generated paragraphs.</returns>
        private List<Paragraph> GenerateResponses(Meeting meeting, BaseActionItem actionItem)
        {
            var responsesParagraphs = new List<Paragraph>();

            // For all responses for all meetings...
            var allResponseAllMeetings = actionItem.GetAllResponses();
            foreach (var meetingKey in allResponseAllMeetings.Keys.OrderBy(key => key.End))
            {
                // For response for the specific meeting...
                foreach (var response in allResponseAllMeetings[meetingKey])
                {
                    // Create default response name run.
                    OpenXmlElement responseNameRun = new Run(new Text(response.Revision.DocumentNumberForRevision));

                    // Should we include hyperlink?
                    if (_withHyperlink && response.Revision.PublishedFile != null)
                    {
                        // Determine the reference folder for the response.
                        var referenceResponseLocation = MeetingZipDirectoryStructure.ReferenceDirectory;
                        var recordActionItem = response.ActionItem as RecordActionItem;
                        if (recordActionItem != null)
                        {
                            referenceResponseLocation = $@"{referenceResponseLocation}/{recordActionItem.RecordAgendaItem.RecordSectionHeader.Position}_{recordActionItem.RecordAgendaItem.Position} {recordActionItem.RecordAgendaItem.Name}";
                        }
                        else
                        {
                            var agendaActionItem = response.ActionItem as AgendaActionItem;
                            referenceResponseLocation = $@"{referenceResponseLocation}/{agendaActionItem.AgendaAgendaItem.AgendaSectionHeader.Position}_{agendaActionItem.AgendaAgendaItem.Position} {agendaActionItem.AgendaAgendaItem.Name}";
                        }

                        var fileLocationRelativeToDocument = $@"../../{referenceResponseLocation}/{response.Revision.PublishedFile.FullFileName}";
                        var fileUri = new Uri(fileLocationRelativeToDocument, UriKind.RelativeOrAbsolute);
                        var fileHyperlink = _wordDocument.AddHyperLinkRelationshipToDocument(fileUri, true);

                        // Update response name run with hyperlink.
                        responseNameRun = new Hyperlink(new Run(new Text(response.Revision.DocumentNumberForRevision)))
                        {
                            Id = fileHyperlink.Id
                        };
                    }

                    responsesParagraphs.Add(new Paragraph(new Run(new RunProperties() { Bold = new Bold { Val = response.Meeting.Id == meeting.Id } }, responseNameRun)));
                }
            }

            // TableCells are considered corrupt if they do not contain a paragraph. if no responses were present then add a blank paragraph.
            if (responsesParagraphs.Any() == false)
            {
                responsesParagraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
            }

            return responsesParagraphs;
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
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("AI No", StandardDocumentStyleInformation.TableHeaderCenteredRedStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Action Item Description", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Actionees", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Exemptions", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Deadline", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Responses Received", StandardDocumentStyleInformation.TableHeaderCenteredStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("STATUS", StandardDocumentStyleInformation.TableHeaderCenteredRedStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellAllBorders(), TableVerticalAlignmentValues.Center)));

            return headerRow;
        }
    }
}
