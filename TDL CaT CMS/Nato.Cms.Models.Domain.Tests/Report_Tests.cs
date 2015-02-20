using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests the Report Model CRUD methods and any validation logic.
    /// </summary>
    [TestClass]
    public class Report_Tests
    {
        /// <summary>
        /// Ensure that the return type is as expected.
        /// </summary>
        [TestMethod]
        public void Report_Returns_List_Of_Report_Section_Headers_Type_Check()
        {
            var report = new Report(123);
            var reportSectionHeader = new List<ReportSectionHeader>
            {
                new ReportSectionHeader{ ReportId = 123}
            };
            report.ReportSectionHeader = reportSectionHeader;

            var result = report.GetSectionHeadersBasedOnReport(report.Id);

            Assert.IsInstanceOfType(result, typeof(IEnumerable<ReportSectionHeader>));
        }

        /// <summary>
        /// Check that the GetSectionHeadersBasedOnReport method is actually looking for the 
        /// correct ReportId and returns the ReportSectionHeader with ReportIds that match.
        /// </summary>
        [TestMethod]
        public void Report_Returns_List_Of_Report_Section_Headers_Correct_Value()
        {
            var report = new Report(123);
            var reportSectionHeader = new List<ReportSectionHeader>
            {
                new ReportSectionHeader{ ReportId = 456},
                new ReportSectionHeader{ ReportId = 123}, // Should return this one only in the list.
                new ReportSectionHeader{ ReportId = 789}
            };
            report.ReportSectionHeader = reportSectionHeader;

            var result = report.GetSectionHeadersBasedOnReport(report.Id).First();

            Assert.AreEqual(123, result.ReportId);
        }

        /// <summary>
        /// If no results were found, an ArgumentException should be thrown indicating such result.
        /// </summary>
        [TestMethod]
        public void Report_Throws_ArgumentException_On_No_Results_For_Report_Id_Get_Section_Headers()
        {
            var report = new Report();
            var reportSectionHeader = new List<ReportSectionHeader>
            {
                new ReportSectionHeader{ ReportId = 123}
            };
            // Populate the ReportSectionHeader to prevent null from throwing an ArgumentException.
            report.ReportSectionHeader = reportSectionHeader;

            try
            {
                report.GetSectionHeadersBasedOnReport(report.Id);
                Assert.Fail("No Argument Exception was thrown when the Section Header returned a count of 0");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// If the Enumeration from GetSectionHeadersBasedOnReport yield no results, then an ArgumentException is 
        /// thrown with a matching message. This test check that the message exists by causing this Exception to be thrown.
        /// </summary>
        [TestMethod]
        public void Report_Argument_Exception_On_Get_Section_Headers_Message_Is_As_Expected()
        {
            var report = new Report 
            { 
                ReportSectionHeader = new List<ReportSectionHeader>()
            };
            var actual = default(string);
            var expected = "No Report Section Headers Found For Id 123";

            try
            {
                report.GetSectionHeadersBasedOnReport(123);
            }
            catch (ArgumentException ex)
            {
                actual = ex.Message;
            }

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// The report model should be able to take a pertaining view model <see cref="ReportViewModel"/>
        /// and populate itself with the values as a means to creating a new "Meeting Report" document.
        /// </summary>
        [TestMethod]
        public void Report_Able_To_Create_New_Report()
        {
            var reportViewModel = new ReportViewModel
            {
                MeetingId = 1234
            };

            var actual = new Report(reportViewModel);

            Assert.AreEqual(1234, actual.MeetingId);
        }

        /// <summary>
        /// When we create a new Report, we should return a new Report.
        /// More sanity check than anything else!
        /// </summary>
        [TestMethod]
        public void Report_Create_New_Report_Returns_Type_Report()
        {
            var reportViewModel = new ReportViewModel();

            var actual = new Report(reportViewModel);

            Assert.IsInstanceOfType(actual, typeof(Report));
        }

        /// <summary>
        /// Basic test to ensure that the flow of constructing a report via a factory is as expected.
        /// This creates an entire Report * View Model structure and then passes it into a Report model
        /// as a means to creating a 
        /// </summary>
        [TestMethod]
        public void Report_Create_Returns_ViewModel_Content()
        {
            var reportReferences = new List<ReportReferencesViewModel>
            {
                new ReportReferencesViewModel 
                { 
                    DocumentId = 5,
                    DocumentTypeId = 6,
                    Order = 7
                }
            };

            var reportActions = new List<ReportActionsViewModel>
            {
                new ReportActionsViewModel 
                {
                    Description = "Report Action Description",
                    Order = 4
                },
            };

            var reportAgendaItems = new List<ReportAgendaItemViewModel>
            {
                new ReportAgendaItemViewModel 
                {
                    Name = "Report Agenda Item View Model",
                    Position = 3,
                    ReportActions = reportActions,
                    ReportReference = reportReferences
                }
            };

            var reportSectionHeaders = new List<ReportSectionHeaderViewModel>
            {
                new ReportSectionHeaderViewModel 
                {
                    Name = "Report Section Header View Model",
                    Position = 2,
                    ReportAgendaItem = reportAgendaItems
                },
            };

            var reportViewModel = new ReportViewModel
            {
                MeetingId = 123,
                ReportSectionHeaders = reportSectionHeaders
            };

            var actual = new Report(reportViewModel); // Act.

            var sectionHeader = actual.ReportSectionHeader.First();
            var agendaItem = sectionHeader.ReportAgendaItems.First();
            var action = agendaItem.ReportActions.First();
            var reference = agendaItem.ReportReferences.First();

            Assert.AreEqual(123, actual.MeetingId);
            Assert.AreEqual("Report Section Header View Model", sectionHeader.Name);
            Assert.AreEqual(2, sectionHeader.Position);
            Assert.AreEqual("Report Agenda Item View Model", agendaItem.Name);
            Assert.AreEqual(3, agendaItem.Position);
            Assert.AreEqual("Report Action Description", action.Description);
            Assert.AreEqual(4, action.Position);
            Assert.AreEqual(5, reference.DocumentId);
            Assert.AreEqual(6, reference.DocumentTypeId);
            Assert.AreEqual(7, reference.Order);
        }
    }
}
