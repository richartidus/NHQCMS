using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Unit tests for <see cref="ActionItemService"/>.
    /// </summary>
    [TestClass]
    public class ActionItemServiceTests
    {
        /// <summary>
        /// Ensure the constructor of <see cref="ActionItemService"/> throws if a null <see cref="UnitOfWork"/> is
        /// provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new ActionItemService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="ActionItemService.Save"/> passes a valid <see cref="ActionItem"/> to the save method of
        /// the repository.
        /// </summary>
        [TestMethod]
        public void Save_ValidEntity_Saves()
        {
            // Create repository so we can verify it is called later.
            var mockActionItemRepository = UnitOfWorkMocker.MockActionItemSetup();

            // Add repository to a UnitOfWork.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockActionItemRepository.Object);
            var actionItemService = NewActionItemServiceWithMocks(mockUnitOfWork);

            // Create action item we will verify is saved.
            var newActionItem = ActionItemModels.GetValidActionItem();

            // Save the action item.
            actionItemService.Save(newActionItem);

            // Assert the action item was passed to the Save method of the repository.
            mockActionItemRepository.Verify(repository => repository.Save(newActionItem));
        }

        /// <summary>
        /// Ensures <see cref="ActionItemService.Save"/> throws if a null <see cref="ActionItem"/> is provided.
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
        /// Creates a new <see cref="ActionItemService"/> with a mock <see cref="UnitOfWork"/>.
        /// </summary>
        /// <param name="mockUnitOfWork">
        /// <see cref="UnitOfWork"/> to use in the service. If null one will be created.
        /// </param>
        /// <returns>Created service.</returns>
        private static ActionItemService NewActionItemServiceWithMocks(Mock<UnitOfWork> mockUnitOfWork = null)
        {
            if (mockUnitOfWork == null)
            {
                mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
                mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockActionItemSetup().Object);
            }

            return new ActionItemService(mockUnitOfWork.Object);
        }
    }
}
