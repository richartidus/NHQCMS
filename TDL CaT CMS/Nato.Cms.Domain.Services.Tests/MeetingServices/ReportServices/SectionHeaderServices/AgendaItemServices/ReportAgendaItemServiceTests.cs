using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices
{
    /// <summary>
    /// Tests for <see cref="ReportAgendaItemService"/>.
    /// </summary>
    [TestClass]
    public class ReportAgendaItemServiceTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="ReportAgendaItemService"/> throws if a null <see cref="UnitOfWork"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new ReportAgendaItemService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure that the <see cref="ReportAgendaItemService.GetActiveReportAgendaItem"/> method returns the item
        /// when an unarchived ID is provided.
        /// </summary>
        [TestMethod]
        public void GetActiveReportAgendaItem_ActiveId_Returns()
        {
            // Create an item and add it to the repository.
            var expectedReportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            var mockReportAgendaItemRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<ReportAgendaItem>, ReportAgendaItem>(new[] { expectedReportAgendaItem });

            // Create a unit of work and add the populated repository.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockReportAgendaItemRepository.Object);

            // Create the service being tested.
            var reportAgendaItemService = new ReportAgendaItemService(mockUnitOfWork.Object);

            // Get the active item.
            var reportAgendaItem = reportAgendaItemService.GetActiveReportAgendaItem(expectedReportAgendaItem.Id);

            // Assert the returned item is the same as the expected item.
            Assert.AreEqual(expectedReportAgendaItem, reportAgendaItem);
        }

        /// <summary>
        /// Ensures that <see cref="ReportAgendaItemService.GetActiveReportAgendaItem"/> throws if the ID of an
        /// archived entity is provided.
        /// </summary>
        [TestMethod]
        public void GetActiveReportAgendaItem_InactiveId_Throws()
        {
            // Create an item and mark it as archived.
            var inactiveReportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            inactiveReportAgendaItem.Archived = true;

            // Create a repository and add the archived item to it.
            var mockReportAgendaItemRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<ReportAgendaItem>, ReportAgendaItem>(new[] { inactiveReportAgendaItem });

            // Create a unit of work and add the populated repository.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockReportAgendaItemRepository.Object);

            // Create the service being tested.
            var reportAgendaItemService = new ReportAgendaItemService(mockUnitOfWork.Object);

            try
            {
                // Try to retrieve the archived item (and fail if the exception is not shown).
                reportAgendaItemService.GetActiveReportAgendaItem(inactiveReportAgendaItem.Id);
                Assert.Fail($"{nameof(EntityArchivedException)} not thrown.");
            }
            catch (EntityArchivedException entityArchivedException)
            {
                // Assert the entity that causes the exception was the one that was expected.
                Assert.AreEqual(inactiveReportAgendaItem, entityArchivedException.ArchivedEntity);
            }
        }

        /// <summary>
        /// Ensures that <see cref="ReportAgendaItemService.GetActiveReportAgendaItem"/> throws if a non-existent ID is
        /// provided.
        /// </summary>
        [TestMethod]
        public void GetActiveSymbol_NonExistentId_Throws()
        {
            // Create a random ID that is non-existent for use in test.
            const int nonExistentId = 1234;

            // Create an empty repository and add it to a unit of work.
            var mockReportAgendaItemRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<ReportAgendaItem>, ReportAgendaItem>(new List<ReportAgendaItem>());
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockReportAgendaItemRepository.Object);

            // Create the service being tested.
            var reportAgendaItemService = new ReportAgendaItemService(mockUnitOfWork.Object);

            try
            {
                reportAgendaItemService.GetActiveReportAgendaItem(nonExistentId);
                Assert.Fail($"{nameof(EntityNotFoundException)} not thrown.");
            }
            catch (EntityNotFoundException)
            {
                // Expected.
            }
        }
    }
}
