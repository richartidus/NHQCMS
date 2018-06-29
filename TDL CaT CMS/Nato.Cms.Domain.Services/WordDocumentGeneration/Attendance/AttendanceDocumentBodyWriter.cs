using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Meetings;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.Attendance
{
    /// <summary>
    /// Responsible for writing out the Attendance List document.
    /// </summary>
    public class AttendanceDocumentBodyWriter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AttendanceDocumentBodyWriter"/> class.
        /// </summary>
        public AttendanceDocumentBodyWriter()
        {
        }

        /// <summary>
        /// Writes to the body of the Attendance List document.
        /// </summary>
        /// <param name="wordDocument">Word document to write the Attendance List to.</param>
        /// <param name="meeting">The <see cref="Meeting"/> of the Attendance List.</param>
        public void WriteDocumentBody(WordprocessingDocumentFacade wordDocument, Meeting meeting)
        {
            // Set document orientation landscape.
            wordDocument.SetDocumentPageProperties(orientation: PageOrientationValues.Landscape);
            wordDocument.SetDocumentPageMargins(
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
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.5) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(1) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.75) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.75) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(6) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(6) },
                new GridColumn() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(2.25) });
            documentTable.Append(tableGrid);

            // Add the table header row.
            documentTable.Append(GenerateTableHeader());

            // Determine what orignators are attending.
            var orignators = meeting.Attendees
                .Select(attendee => attendee.User.GetUserOwner())
                .Distinct()
                .OrderBy(orignator => orignator.Name);

            // For each orignator...
            foreach (var orignator in orignators)
            {
                // Add orignator detail.
                var meetingRow = new TableRow();
                meetingRow.Append(
                    new TableCell(
                        WordprocessingMLHelper.QuickParagraphCreateWithStyle(orignator.Name, StandardDocumentStyleInformation.TableSubHeaderStyleId),
                        new TableCellProperties() { GridSpan = new GridSpan() { Val = 7 } }));
                documentTable.Append(meetingRow);

                // For each attendee associated to the orignator...
                foreach (var attendee in meeting.Attendees
                    .Where(attendee => attendee.User.GetUserOwner().Id == orignator.Id)
                    .OrderBy(attendee => attendee.User.LastName))
                {
                    var attendeeRow = new TableRow();

                    // Name
                    attendeeRow.Append(
                        new TableCell(GenerateName(attendee))
                        {
                            TableCellProperties = WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)
                        });

                    // Rank / Title.
                    attendeeRow.Append(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(attendee.User.NatoRankTitle.Name, StandardDocumentStyleInformation.TableCellBoldStyleId),
                            WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));

                    // Nation.
                    attendeeRow.Append(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(attendee.User.Nationality.Abbreviation, StandardDocumentStyleInformation.TableCellBoldStyleId),
                            WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));

                    // Svc.
                    attendeeRow.Append(
                        new TableCell(
                            WordprocessingMLHelper.QuickParagraphCreateWithStyle(attendee.User.MilitaryService?.Abbreviation ?? "Civ", StandardDocumentStyleInformation.TableCellBoldStyleId),
                            WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));

                    // Organisation / Mailing Address.
                    attendeeRow.Append(
                        new TableCell(GenerateOrganisation(attendee.User))
                        {
                            TableCellProperties = WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)
                        });

                    // Email Addresses.
                    attendeeRow.Append(
                        new TableCell(GenerateEmailAddress(attendee.User))
                        {
                            TableCellProperties = WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)
                        });

                    // Phone.
                    attendeeRow.Append(
                        new TableCell(GeneratePhoneFax(attendee.User))
                        {
                            TableCellProperties = WordprocessingTableHelper.GenerateTableCellProperties(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)
                        });

                    // Add row to table.
                    documentTable.Append(attendeeRow);
                }
            }

            wordDocument.AppendTable(documentTable);
        }

        /// <summary>
        /// Geneerates the Name paragraphs.
        /// </summary>
        /// <param name="attendee">The <see cref="MeetingAttendee"/> to use.</param>
        /// <returns>The populated Name paragraphs..</returns>
        private List<Paragraph> GenerateName(MeetingAttendee attendee)
        {
            var paragraphs = new List<Paragraph>();

            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(attendee.User.LastName, StandardDocumentStyleInformation.TableCellBoldStyleId));
            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(attendee.User.FirstName));
            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(attendee.User.Position));
            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(string.Empty));
            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(attendee.MeetingAttendanceDisplayValue()));

            return paragraphs;
        }

        /// <summary>
        /// Geneerates the Organisation paragraphs.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to use.</param>
        /// <returns>The populated Organisation paragraphs..</returns>
        private List<Paragraph> GenerateOrganisation(User user)
        {
            var paragraphs = new List<Paragraph>();

            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle(user.Organisation, StandardDocumentStyleInformation.TableCellBoldStyleId));

            if (string.IsNullOrWhiteSpace(user.AddressLine1) == false)
            {
                paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(user.AddressLine1));
            }

            if (string.IsNullOrWhiteSpace(user.AddressLine2) == false)
            {
                paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(user.AddressLine2));
            }

            if (string.IsNullOrWhiteSpace(user.AddressLine3) == false)
            {
                paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(user.AddressLine3));
            }

            if (string.IsNullOrWhiteSpace(user.City) == false)
            {
                paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(user.City));
            }

            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(user.Country.Name));
            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate(user.ZipCode));

            return paragraphs;
        }

        /// <summary>
        /// Generates the Email paragraphs.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to use.</param>
        /// <returns>The populated Email paragraphs.</returns>
        private Paragraph GenerateEmailAddress(User user)
        {
            return WordprocessingMLHelper.QuickParagraphCreateWithStyle(user.Email, StandardDocumentStyleInformation.TableCellBoldStyleId);
        }

        /// <summary>
        /// Generates the Phone/Fax paragraphs.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to use.</param>
        /// <returns>The populate Phone/Fax paragraphs.</returns>
        private List<Paragraph> GeneratePhoneFax(User user)
        {
            var paragraphs = new List<Paragraph>();

            paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreateWithStyle($"Phone {user.Phone}", StandardDocumentStyleInformation.TableCellBoldStyleId));

            if (string.IsNullOrWhiteSpace(user.NsnDsn) == false)
            {
                paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"Mil Network {user.NsnDsn}"));
            }

            if (string.IsNullOrWhiteSpace(user.Fax) == false)
            {
                paragraphs.Add(WordprocessingMLHelper.QuickParagraphCreate($"Fax {user.Fax}"));
            }

            return paragraphs;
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
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Name", StandardDocumentStyleInformation.TableHeaderStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Rank / Title", StandardDocumentStyleInformation.TableHeaderStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Nation", StandardDocumentStyleInformation.TableHeaderStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Service", StandardDocumentStyleInformation.TableHeaderStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Organisation", StandardDocumentStyleInformation.TableHeaderStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Email Address(es)", StandardDocumentStyleInformation.TableHeaderStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));
            headerRow.Append(
                new TableCell(
                    WordprocessingMLHelper.QuickParagraphCreateWithStyle("Phone / Fax", StandardDocumentStyleInformation.TableHeaderStyleId),
                    WordprocessingTableHelper.GenerateTableHeaderCell(WordprocessingTableHelper.GenerateTableCellTopBottomBorders(), TableVerticalAlignmentValues.Top)));

            return headerRow;
        }
    }
}
