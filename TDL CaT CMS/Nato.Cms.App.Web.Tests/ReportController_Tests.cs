using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Script.Serialization;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="ReportController"/>.
    /// </summary>
    [TestClass]
    public class ReportController_Tests
    {
        /// <summary>
        /// Mocks the Get() part of the repository based on the Repository Interface, the Model to be mocked
        /// and the sample model passed into the arguments. Example usage is as follows:
        ///     var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
        ///     var mockReportRepository = GetMockedRepositoryWithSamples<IReportRepository, Report>(listOfReports);
        ///     mockFacade.ReportRepository = mockReportRepository.Object;
        /// </summary>
        /// <typeparam name="TRepository">The type of repository to mock.</typeparam>
        /// <typeparam name="TModel">The model to use in the mock repository.</typeparam>
        /// <param name="samples">List of sample models that the repository will return.</param>
        /// <returns>Mocked repository containing passed samples.</returns>
        private static Mock<TRepository> GetMockedRepositoryWithSamples<TRepository, TModel>(List<TModel> samples)
            where TRepository : class, IBasicRepository<TModel, int>
            where TModel : DataStoreEntityBase<int>
        {
            var repository = new Mock<TRepository>();

            repository.Setup(repo => repo.Get(false)).Returns(samples);
            repository.Setup(repo => repo.Get(It.IsAny<Expression<Func<TModel, bool>>>(), false))
                .Returns<Expression<Func<TModel, bool>>, bool>((expression, includeArchived) =>
                    samples.Where(expression.Compile()));

            foreach (var sample in samples)
            {
                repository.Setup(repo => repo.Get(sample.Id)).Returns(sample);
            }

            return repository;
        }

        /// <summary>
        /// There should be a method that returns a JSON representation of all the 
        /// Section Headers for a given report.
        /// </summary>
        [TestMethod]
        public void Report_Returns_List_Of_Section_Headers_Based_On_Report_Id()
        {
            var json = new JavaScriptSerializer();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var listOfReports = new List<Report>()
            {
                new Report(1) 
                {
                    MeetingId = 8
                } 
            };
            var listOfReportSectionHeaders = new List<ReportSectionHeader>
            {
                new ReportSectionHeader(2)
                { 
                    ReportId = 1,
                    Name = "Section Header",
                    Position = 2
                }
            };
            // This must be the same as the id within the mockReportRepository.
            var reportViewModel = new ReportViewModel { Id = 1 };
            // Mock items within the Facade.
            var mockReportRepository = GetMockedRepositoryWithSamples<IReportRepository, Report>(listOfReports);
            var mockReportSectionHeader = GetMockedRepositoryWithSamples<IReportSectionHeaderRepository, ReportSectionHeader>(listOfReportSectionHeaders);
            mockFacade.ReportRepository = mockReportRepository.Object;
            mockFacade.ReportSectionHeaderRepository = mockReportSectionHeader.Object;
            var controller = new ReportController(mockFacade);

            var actual = json.Serialize(controller.GetReportSectionHeaders(reportViewModel).Data);
            var expected = "[{\"Id\":2,\"Name\":\"Section Header\",\"Position\":2,\"ReportId\":0,\"IsDeleted\":false,\"ReportAgendaItem\":null}]";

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
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var expected = "[]";
            var reportViewModel = new ReportViewModel { Id = 123456789 };
            var controller = new ReportController(mockFacade);
            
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
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var expected = "{\"Success\":true,\"Id\":0,\"ExceptionMessage\":null}";
            var controller = new ReportController(mockFacade);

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
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var expected = "{\"Success\":false,\"Id\":0,\"ExceptionMessage\":\"Name cannot be null\"}";
            var controller = new ReportController(mockFacade);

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
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var expected = "{\"Success\":false,\"Id\":0,\"ExceptionMessage\":\"Name cannot be white space\"}";
            var controller = new ReportController(mockFacade);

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
                Name = "iiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiii",
                Position = 1,
                ReportId = 2
            };
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var expected = "{\"Success\":false,\"Id\":0,\"ExceptionMessage\":\"Name cannot be greater than 256 characters\"}";
            var controller = new ReportController(mockFacade);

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
                Name = "   iiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiiii   ",
                Position = 1,
                ReportId = 2
            };
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var expected = "{\"Success\":true,\"Id\":0,\"ExceptionMessage\":null}";
            var controller = new ReportController(mockFacade);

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
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var listOfReportAgendaItems = new List<ReportAgendaItem>
            {
                new ReportAgendaItem(3)
                {
                    ReportSectionHeaderId = 2,
                    Position = 1,
                    Name = "Agenda Item"
                }
            };
            var listOfReportSectionHeaders = new List<ReportSectionHeader>
            {
                new ReportSectionHeader(2)
                { 
                    Name = "Section Header",
                    Position = 2,
                }
            };

            // This must be the same as the id within the mockReportRepository.
            var reportSectionHeaderViewModel = new ReportSectionHeaderViewModel { Id = 2 };
            // Mock items within the Facade.
            var mockReportSectionHeader = GetMockedRepositoryWithSamples<IReportSectionHeaderRepository, ReportSectionHeader>(listOfReportSectionHeaders);
            var mockReportAgendaItems = GetMockedRepositoryWithSamples<IReportAgendaItemRepository, ReportAgendaItem>(listOfReportAgendaItems);

            mockFacade.ReportSectionHeaderRepository = mockReportSectionHeader.Object;
            mockFacade.ReportAgendaItemRepository = mockReportAgendaItems.Object;
            var controller = new ReportController(mockFacade);

            var actual = json.Serialize(controller.GetAgendaItems(reportSectionHeaderViewModel).Data);
            var expected = "[{\"Id\":3,\"Name\":\"Agenda Item\",\"Position\":1,\"SectionHeaderId\":2,\"IsDeleted\":false,\"ReportReference\":null,\"ReportActions\":null}]";

            Assert.AreEqual(expected, actual);
        }

    }
}
