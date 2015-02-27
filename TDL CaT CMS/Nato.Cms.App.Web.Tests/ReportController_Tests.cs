using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.ViewModels;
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
            where TModel : DataStoreEntityBase<TModel, int>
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
            var expected = "[{\"Id\":2,\"Name\":\"Section Header\",\"Position\":2,\"ReportId\":0,\"ReportAgendaItem\":null}]";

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
    }
}
