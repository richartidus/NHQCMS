using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Unit tests for <see cref="RecordActionItemService"/>.
    /// </summary>
    [TestClass]
    public class RecordActionItemServiceTests
    {
        /// <summary>
        /// Ensures <see cref="RecordActionItemService.UpdateStatus"/> throws if a null <see cref="RecordActionItem"/>
        /// is provided.
        /// </summary>
        [TestMethod]
        public void UpdateStatus_NullRecordActionItem_Throws()
        {
            // Arrange
            var service = new RecordActionItemService(UnitOfWorkMocker.MockUnitOfWork().Object);

            // Act and Assert
            try
            {
                service.UpdateStatus(null, DiscussionStatus.Discussed);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("recordActionItem", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="RecordActionItemService.UpdateStatus"/> updates if valid.
        /// </summary>
        [TestMethod]
        public void UpdateStatus_Valid_Updates()
        {
            var updatedDomainObject = default(RecordActionItem);

            // Arrange
            var mockRecordActionItemRepository = RepositoryMockingHelpers.GetEmptyMockedRepository
                <GenericRepository<RecordActionItem>, RecordActionItem>();
            mockRecordActionItemRepository.Setup(repository => repository.Save(It.IsAny<RecordActionItem>()))
                .Callback<RecordActionItem>(passedRecordActionItem => updatedDomainObject = passedRecordActionItem);

            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockRecordActionItemRepository.Object);

            var service = new RecordActionItemService(mockUnitOfWork.Object);
            var recordActionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Act
            service.UpdateStatus(recordActionItem, DiscussionStatus.ToBeRevisited);

            // Assert
            Assert.AreEqual(DiscussionStatus.ToBeRevisited, updatedDomainObject.Status);
        }
    }
}
