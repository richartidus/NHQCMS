using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests the Report Agenda Item Model CRUD methods and any validation logic.
    /// </summary>
    [TestClass]
    public class ReportAgendaItem_Tests
    {
        /// <summary>
        /// Ensure that the returned type is of the expected type.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_Returns_List_Of_References_For_AgendaItemId()
        {
            var reportAgendaItem = new ReportAgendaItem(123);
            var reportReferences = new List<ReportReferences>
            {
                new ReportReferences { ReportAgendaItemId = 123 }
            };
            reportAgendaItem.ReportReferences = reportReferences;

            var result = reportAgendaItem.GetReportReferencesBasedOnReportAgendaItem(reportAgendaItem.Id);

            Assert.IsInstanceOfType(result, typeof(IEnumerable<ReportReferences>));
        }

        /// <summary>
        /// Ensure that the returned type is of the expected type.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_Returns_List_Of_Actions_For_AgendaItemId()
        {
            var reportAgendaItem = new ReportAgendaItem(123);
            var reportActions = new List<ReportActions>
            {
                new ReportActions { ReportAgendaItemId = 123 }
            };
            reportAgendaItem.ReportActions = reportActions;

            var result = reportAgendaItem.GetReportActionsBasedOnReportAgendaItem(reportAgendaItem.Id);

            Assert.IsInstanceOfType(result, typeof(IEnumerable<ReportActions>));
        }

        /// <summary>
        /// Ensures that the GetReportReferencesBasedOnReportAgendaItem method is actually looking for the
        /// correct reportAgendaItemId and returns the ReportReference with the reportAgendaItem that matches.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_Returns_List_Of_ReportReferences_Correct_Value()
        {
            var reportAgendaItem = new ReportAgendaItem(123);
            var reportReferences = new List<ReportReferences>
            {
                new ReportReferences { ReportAgendaItemId = 456 },
                new ReportReferences { ReportAgendaItemId = 123 },
                new ReportReferences { ReportAgendaItemId = 789 }
            };
            reportAgendaItem.ReportReferences = reportReferences;

            var result = reportAgendaItem.GetReportReferencesBasedOnReportAgendaItem(reportAgendaItem.Id).First();

            Assert.AreEqual(123, result.ReportAgendaItemId);
        }

        /// <summary>
        /// Ensures that the GetReportActionsBasedOnReportAgendaItem method is actually looking for the
        /// correct reportAgendaItemId and returns the ReportActions with the reportAgendaItem that matches.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_Returns_List_Of_ReportAction_Correct_Value()
        {
            var reportAgendaItem = new ReportAgendaItem(123);
            var reportActions = new List<ReportActions>
            {
                new ReportActions { ReportAgendaItemId = 456 },
                new ReportActions { ReportAgendaItemId = 123 },
                new ReportActions { ReportAgendaItemId = 789 }
            };
            reportAgendaItem.ReportActions = reportActions;

            var result = reportAgendaItem.GetReportActionsBasedOnReportAgendaItem(reportAgendaItem.Id).First();

            Assert.AreEqual(123, result.ReportAgendaItemId);
        }

        /// <summary>
        /// If no result were found, an ArgumentException should be thrown indicating such result.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_Throws_ArgumentException_On_No_Results_Found_ReportReferences()
        {
            var reportAgendaItem = new ReportAgendaItem();
            var reportActions = new List<ReportActions>
            {
                new ReportActions { ReportAgendaItemId = 123 }
            };
            reportAgendaItem.ReportActions = reportActions;

            try
            {
                reportAgendaItem.GetReportReferencesBasedOnReportAgendaItem(reportAgendaItem.Id);
                Assert.Fail("No Argument Exception was thrown when the References list return a count of 0");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// If no results were found, an ArgumentException should be thrown indicating such result.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_Throws_ArgumentException_On_No_Results_Found_ReportAction()
        {
            var reportAgendaItem = new ReportAgendaItem
            {
                ReportActions = new List<ReportActions>()
            };

            try
            {
                reportAgendaItem.GetReportActionsBasedOnReportAgendaItem(123);
                Assert.Fail("No Argument Exception was thrown when the Action list returned a count of 0");
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// If the Enumeration from GetReportReferencesBasedOnReportAgendaItem yields no results, then 
        /// an ArgumentException is thrown with a matching message. This test checks that the message 
        /// exists by causing this exception to be thrown.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_ArgumentException_Message_As_Expected_Reference()
        {
            var reportAgendaItem = new ReportAgendaItem();
            var reportReference = new List<ReportReferences>
            {
                new ReportReferences { ReportAgendaItemId = 456 }
            };
            reportAgendaItem.ReportReferences = reportReference;
            var actual = default(string);
            var expected = "No Report References were found for Id 123";

            try
            {
                reportAgendaItem.GetReportReferencesBasedOnReportAgendaItem(123);
            }
            catch (ArgumentException ex)
            {
                actual = ex.Message;
            }

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// If the Enumeration from GetReportReferencesBasedOnReportAgendaItem yields no results, then 
        /// an ArgumentException is thrown with a matching message. This test checks that the message 
        /// exists by causing this exception to be thrown.
        /// </summary>
        [TestMethod]
        public void ReportAgendaItem_ArgumentException_Message_As_Expected_Action()
        {
            var reportAgendaItem = new ReportAgendaItem();
            var reportAction = new List<ReportActions>
            {
                new ReportActions { ReportAgendaItemId = 456 }
            };
            reportAgendaItem.ReportActions = reportAction;
            var actual = default(string);
            var expected = "No Report Actions were found for Id 123";

            try
            {
                reportAgendaItem.GetReportActionsBasedOnReportAgendaItem(123);
            }
            catch (ArgumentException ex)
            {
                actual = ex.Message;
            }

            Assert.AreEqual(expected, actual);
        }
    }
}
