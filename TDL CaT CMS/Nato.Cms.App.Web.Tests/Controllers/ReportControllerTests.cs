using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Unit tests for the <see cref="ReportController"/>.
    /// </summary>
    [TestClass]
    public class ReportControllerTests
    {
        /// <summary>
        /// There should be a method that returns a JSON representation of all the
        /// sections for a given report.
        /// </summary>
        [TestMethod]
        public void Report_Returns_List_Of_Section_Headers_Based_On_Report_Id()
        {
            var json = new JavaScriptSerializer();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var record = new Record(1)
            {
                Meeting = MeetingModels.GetValidMeeting(8)
            };
            var listOfReports = new List<Record>()
            {
               record
            };
            var listOfReportSectionHeaders = new List<RecordSectionHeader>
            {
                new RecordSectionHeader(2)
                {
                    Record = record,
                    Name = "Section Header",
                    Position = 2
                }
            };

            // This must be the same as the id within the mockReportRepository.
            var reportViewModel = new ReportViewModel { Id = 1 };

            // Mock items within the Facade.
            var mockReportRepository =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<Record>, Record>(
                    listOfReports);
            var mockReportSectionHeader =
                RepositoryMockingHelpers
                    .GetMockedRepositoryWithSamples<GenericRepository<RecordSectionHeader>, RecordSectionHeader>(
                        listOfReportSectionHeaders);
            mockFacade.RegisterMockRepository(mockReportRepository.Object);
            mockFacade.RegisterMockRepository(mockReportSectionHeader.Object);
            var controller = new ReportController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<ISharePointWebService>());

            var actual = json.Serialize(controller.GetReportSectionHeaders(reportViewModel).Data);
            var expected =
                "[{\"Id\":2,\"Name\":\"Section Header\",\"Position\":2,\"ReportId\":0,\"IsDeleted\":false,\"NextAgenda\":false,\"ReportAgendaItem\":null}]";

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Ensure that when we are passed a report with no section headers, that the systems returns an empty
        /// JSON string representing that there are no section headers. This is then handled by the view, where
        /// the view sees that there are no element in the JSON and formats the view accordingly.
        /// </summary>
        [TestMethod]
        public void Report_Deals_With_No_Report_Found()
        {
            var json = new JavaScriptSerializer();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var expected = "[]";
            var reportViewModel = new ReportViewModel { Id = 123456789 };
            var controller = new ReportController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<ISharePointWebService>());

            var actual = json.Serialize(controller.GetReportSectionHeaders(reportViewModel).Data);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Ensure that section headers can be added to the project. (basic test)
        /// </summary>
        [TestMethod]
        public void Report_Is_Able_To_Add_Report_Section_Header()
        {
            var json = new JavaScriptSerializer();
            var reportSectionHeaderViewModel = new ReportSectionHeaderViewModel
            {
                Name = "Example View Model",
                Position = 1,
                ReportId = 2
            };
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var expected = "{\"Success\":true,\"Id\":0,\"ExceptionMessage\":null}";
            var controller = new ReportController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<ISharePointWebService>());

            var actual = json.Serialize(controller.SaveReportSectionHeader(reportSectionHeaderViewModel).Data);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Checks that if a null section header is passed into the system, that the system
        /// catches the Exception thrown by the model validation logic and returns the correct Exception Message.
        /// </summary>
        [TestMethod]
        public void Report_Add_Report_Returns_Exception_Message_On_Null_Name()
        {
            var json = new JavaScriptSerializer();
            var reportSectionHeaderViewModel = new ReportSectionHeaderViewModel
            {
                Position = 1,
                ReportId = 2
            };
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var expected = "{\"Success\":false,\"Id\":0,\"ExceptionMessage\":\"Name cannot be null\"}";
            var controller = new ReportController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<ISharePointWebService>());

            var actual = json.Serialize(controller.SaveReportSectionHeader(reportSectionHeaderViewModel).Data);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// The system should not save a blank name, rather it should return an error.
        /// </summary>
        [TestMethod]
        public void Report_Add_Report_Returns_Exception_Message_On_Blank_Name()
        {
            var json = new JavaScriptSerializer();
            var reportSectionHeaderViewModel = new ReportSectionHeaderViewModel
            {
                Name = " ",
                Position = 1,
                ReportId = 2
            };
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var expected = "{\"Success\":false,\"Id\":0,\"ExceptionMessage\":\"Name cannot be white space\"}";
            var controller = new ReportController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<ISharePointWebService>());

            var actual = json.Serialize(controller.SaveReportSectionHeader(reportSectionHeaderViewModel).Data);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// The system should not save a title that is longer than 256 characters. Instead, it should return an error.
        /// </summary>
        [TestMethod]
        public void Report_Add_Report_Returns_Exception_Message_On_Large_Name()
        {
            var json = new JavaScriptSerializer();
            var reportSectionHeaderViewModel = new ReportSectionHeaderViewModel
            {
                // There are 257 "i" here...
                Name =
                    "iiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiii",
                Position = 1,
                ReportId = 2
            };

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            mockFacade.DefaultValue = DefaultValue.Mock;
            var mockFacadeMocker = mockFacade.Object;

            var expected =
                "{\"Success\":false,\"Id\":0,\"ExceptionMessage\":\"Name cannot be greater than 256 characters\"}";
            var controller = new ReportController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<ISharePointWebService>());

            var actual = json.Serialize(controller.SaveReportSectionHeader(reportSectionHeaderViewModel).Data);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// The system should accept Names that are longer than 256 providing that the extra length
        /// is the white space at the start and end which is trimmed off.
        /// </summary>
        [TestMethod]
        public void Report_Add_Report_Trims_String_Before_Trying_To_Save()
        {
            var json = new JavaScriptSerializer();
            var reportSectionHeaderViewModel = new ReportSectionHeaderViewModel
            {
                // There are 255 i's here but with 3 spaces at the start and end.
                Name =
                    "   iiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiii   ",
                Position = 1,
                ReportId = 2
            };

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            mockFacade.DefaultValue = DefaultValue.Mock;
            var mockFacadeMocker = mockFacade.Object;

            var expected = "{\"Success\":true,\"Id\":0,\"ExceptionMessage\":null}";
            var controller = new ReportController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<ISharePointWebService>());

            var actual = json.Serialize(controller.SaveReportSectionHeader(reportSectionHeaderViewModel).Data);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Given a Section Header Id, we should be able to return all the Agenda Items for that particular item.
        /// </summary>
        [TestMethod]
        public void Get_Agenda_Items_Returns_Agenda_Items_Based_On_Section_Header_Id()
        {
            var json = new JavaScriptSerializer();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();

            var recordSectionHeader = new RecordSectionHeader(2)
            {
                Name = "Section Header",
                Position = 2,
            };
            var listOfReportSectionHeaders = new List<RecordSectionHeader>
            {
                recordSectionHeader
            };

            var listOfReportAgendaItems = new List<RecordAgendaItem>
            {
                new RecordAgendaItem(3)
                {
                    RecordSectionHeader = recordSectionHeader,
                    Position = 1,
                    Name = "Agenda Item"
                }
            };

            // This must be the same as the id within the mockReportRepository.
            var reportSectionHeaderViewModel = new ReportSectionHeaderViewModel { Id = 2 };

            // Mock items within the Facade.
            var mockReportSectionHeader =
                RepositoryMockingHelpers
                    .GetMockedRepositoryWithSamples<GenericRepository<RecordSectionHeader>, RecordSectionHeader>(
                        listOfReportSectionHeaders);
            var mockReportAgendaItems =
                RepositoryMockingHelpers
                    .GetMockedRepositoryWithSamples<GenericRepository<RecordAgendaItem>, RecordAgendaItem>(
                        listOfReportAgendaItems);

            mockFacade.RegisterMockRepository(mockReportSectionHeader.Object);
            mockFacade.RegisterMockRepository(mockReportAgendaItems.Object);
            var controller = new ReportController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<ISharePointWebService>());

            var actual = json.Serialize(controller.GetAgendaItems(reportSectionHeaderViewModel).Data);
            var expected =
                "[{\"Id\":3,\"Name\":\"Agenda Item\",\"Position\":1,\"SectionHeaderId\":2,\"IsDeleted\":false,\"NextAgenda\":false,\"ReportReference\":null,\"ReportActions\":null}]";

            Assert.AreEqual(expected, actual);
        }
    }
}
