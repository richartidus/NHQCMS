using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices.RecordActionItemServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices.RecordActionItemServices
{
    /// <summary>
    /// Unit tests for <see cref="RecordActionItemService"/>.
    /// </summary>
    [TestClass]
    public class RecordActionItemServiceTests
    {
        /// <summary>
        /// Ensure the constructor of <see cref="RecordActionItemService"/> throws if a null <see cref="UnitOfWork"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new RecordActionItemService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItemService.Save"/> passes a valid <see cref="RecordActionItem"/> to the
        /// save method of the repository.
        /// </summary>
        [TestMethod]
        public void Save_ValidEntity_Saves()
        {
            // Create repository so we can verify it is called later.
            var mockActionItemRepository = UnitOfWorkMocker.MockRecordActionItemSetup();

            // Add repository to a UnitOfWork.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockActionItemRepository.Object);
            var actionItemService = NewActionItemServiceWithMocks(mockUnitOfWork);

            // Create action item we will verify is saved.
            var newActionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Save the action item.
            actionItemService.Save(newActionItem);

            // Assert the action item was passed to the Save method of the repository.
            mockActionItemRepository.Verify(repository => repository.Save(newActionItem));
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItemService.Save"/> throws if a null <see cref="RecordActionItem"/> is
        /// provided.
        /// </summary>
        [TestMethod]
        public void Save_NullEntity_Throws()
        {
            var actionItemService = NewActionItemServiceWithMocks();

            try
            {
                actionItemService.Save(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("actionItem", exception.ParamName);
            }
        }

        /// <summary>
        /// Creates a new <see cref="RecordActionItemService"/> with a mock <see cref="UnitOfWork"/>.
        /// </summary>
        /// <param name="mockUnitOfWork">
        /// <see cref="UnitOfWork"/> to use in the service. If null one will be created.
        /// </param>
        /// <returns>Created service.</returns>
        private static RecordActionItemService NewActionItemServiceWithMocks(Mock<UnitOfWork> mockUnitOfWork = null)
        {
            if (mockUnitOfWork == null)
            {
                mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
                mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockRecordActionItemSetup().Object);
            }

            return new RecordActionItemService(mockUnitOfWork.Object);
        }
    }
}
