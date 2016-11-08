using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Tests for <see cref="AgendaActionService"/>.
    /// </summary>
    [TestClass]
    public class AgendaActionServiceTests
    {
        /// <summary>
        /// Ensures <see cref="AgendaActionService.Delete"/> correctly calls delete on the underlying repository.
        /// </summary>
        [TestMethod]
        public void Delete_Valid_Deletes()
        {
            // Gets the action that will be deleted.
            var actionToDelete = AgendaActionModels.GetValidAgendaAction(99999);

            // Create a mock unit of work using mock repository, so verify can be called on it later.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var mockAgendaActionRepository = RepositoryMockingHelpers.GetEmptyMockedRepository<
                GenericRepository<AgendaAction>, AgendaAction>();
            mockUnitOfWork.RegisterMockRepository(mockAgendaActionRepository.Object);

            // Create the agenda action service using the mock repository.
            var agendaActionService = new AgendaActionService(mockUnitOfWork.Object);

            // Delete the action.
            agendaActionService.Delete(actionToDelete);

            // Verify that delete was called for the correct ID.
            mockAgendaActionRepository.Verify(repository => repository.Delete(actionToDelete.Id));
        }

        /// <summary>
        /// Ensures <see cref="AgendaActionService.Delete"/> throws if passed a null <see cref="AgendaAction"/>.
        /// </summary>
        [TestMethod]
        public void Delete_Null_Throws()
        {
            var agendaActionService = new AgendaActionService(UnitOfWorkMocker.MockUnitOfWork().Object);

            try
            {
                agendaActionService.Delete(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("agendaAction", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="AgendaActionService.Delete"/> updates the position of remaining
        /// <see cref="AgendaAction"/> entities that belong to the same <see cref="AgendaItem"/>.
        /// </summary>
        [TestMethod]
        public void Delete_RemainingActions_UpdatePositions()
        {
            // Create an agenda item that the actions will belong to.
            var parentAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem();

            // Create the action that will be deleted with a lower position than an action that will not be deleted.
            var agendaActionToDelete = AgendaActionModels.GetValidAgendaAction(1);
            agendaActionToDelete.AgendaAgendaItem = parentAgendaItem;
            agendaActionToDelete.Position = 1;

            // Create the action that will have its position changed, since it is higher than the action being deleted.
            var agendaActionToUpdate = AgendaActionModels.GetValidAgendaAction(2);
            agendaActionToUpdate.AgendaAgendaItem = parentAgendaItem;
            agendaActionToUpdate.Position = 2;

            // Assign the actions to the agenda item so the navigation properties knows of them.
            parentAgendaItem.AgendaActions = new List<AgendaAction>
            {
                agendaActionToDelete,
                agendaActionToUpdate
            };

            // Create a mock repository using the items above.
            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(parentAgendaItem.AgendaActions);

            // Create a unit of work using the repository, and create the service with it.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);
            var agendaActionService = new AgendaActionService(mockUnitOfWork.Object);

            // Delete the item to be deleted.
            agendaActionService.Delete(agendaActionToDelete);

            // Assert that the item left over has it's position updated and is saved to the data store.
            Assert.AreEqual(agendaActionToDelete.Position, agendaActionToUpdate.Position);
            agendaActionRepository.Verify(repository => repository.Save(agendaActionToUpdate));
        }

        /// <summary>
        /// Ensures <see cref="AgendaActionService.Delete"/> rolls back the transaction if an exception occurs.
        /// </summary>
        [TestMethod]
        public void Delete_Exception_RollsBack()
        {
            // Create an agenda item that the actions will belong to.
            var parentAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem();

            // Create the action that will be deleted with a lower position than an action that will not be deleted.
            var agendaActionToDelete = AgendaActionModels.GetValidAgendaAction(1);
            agendaActionToDelete.AgendaAgendaItem = parentAgendaItem;
            agendaActionToDelete.Position = 1;

            // Create the action that will have its position changed, since it is higher than the action being deleted.
            var agendaActionToUpdate = AgendaActionModels.GetValidAgendaAction(2);
            agendaActionToUpdate.AgendaAgendaItem = parentAgendaItem;
            agendaActionToUpdate.Position = 2;

            // Assign the actions to the agenda item so the navigation properties knows of them.
            parentAgendaItem.AgendaActions = new List<AgendaAction>
            {
                agendaActionToDelete,
                agendaActionToUpdate
            };

            // Create a mock repository using the items above.
            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(parentAgendaItem.AgendaActions);

            // Create a mock transaction and add it to the repository so we can verify Rollback was called.
            var mockTransaction = new Mock<ITransaction>();
            agendaActionRepository.Setup(repositroy => repositroy.BeginTransaction()).Returns(mockTransaction.Object);

            // Configure the repository to throw an exception so we can make rollback be called.
            agendaActionRepository.Setup(repository => repository.Save(It.IsAny<AgendaAction>())).Throws<Exception>();

            // Create a unit of work using the repository, and create the service with it.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);
            var agendaActionService = new AgendaActionService(mockUnitOfWork.Object);

            try
            {
                agendaActionService.Delete(agendaActionToDelete);
            }
            catch (Exception)
            {
                // Catch all exceptions since error handling code throws after the rollback.
                // Verify rollback was performed.
                mockTransaction.Verify(transaction => transaction.Rollback());
            }
        }

        /// <summary>
        /// Ensures <see cref="AgendaActionService.Delete"/> commits changes to the data store on success.
        /// </summary>
        [TestMethod]
        public void Delete_Valid_Commits()
        {
            // Create a mock transaction and add it to a repository, so we can verify it was used.
            var mockTransaction = new Mock<ITransaction>();
            var agendaActionRepository = UnitOfWorkMocker.MockAgendaActionSetup();
            agendaActionRepository.Setup(repository => repository.BeginTransaction()).Returns(mockTransaction.Object);

            // Add the repository to the a unit of work and create a service with it.
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);
            var agendaActionService = new AgendaActionService(mockUnitOfWork.Object);

            // Delete the agenda action and ensure commit was called.
            agendaActionService.Delete(AgendaActionModels.GetValidAgendaAction());
            mockTransaction.Verify(transaction => transaction.Commit());
        }

        /// <summary>
        /// Ensures <see cref="AgendaActionService.SwapPositions"/> correctly swaps
        /// the <see cref="BaseAction.Position"/> properties of two <see cref="AgendaAction"/> entities.
        /// </summary>
        [TestMethod]
        public void SwapPositions_Valid_Swaps()
        {
            const int initialPositionActionA = 1;
            const int initialPositionActionB = 2;

            var actionA = AgendaActionModels.GetValidAgendaAction(1);
            actionA.Position = initialPositionActionA;

            var actionB = AgendaActionModels.GetValidAgendaAction(2);
            actionB.Position = initialPositionActionB;

            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(new[] { actionA, actionB });
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);

            var service = new AgendaActionService(mockUnitOfWork.Object);
            service.SwapPositions(actionA, actionB);

            Assert.AreEqual(initialPositionActionA, actionB.Position);
            Assert.AreEqual(initialPositionActionB, actionA.Position);
        }

        /// <summary>
        /// Ensures <see cref="AgendaActionService.SwapPositions"/> throws if null is passed as the first parameter.
        /// </summary>
        [TestMethod]
        public void SwapPositions_NullActionA_Throws()
        {
            var service = new AgendaActionService(UnitOfWorkMocker.MockUnitOfWork().Object);

            try
            {
                service.SwapPositions(null, AgendaActionModels.GetValidAgendaAction());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("actionA", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="AgendaActionService.SwapPositions"/> throws if null is passed as the second parameter.
        /// </summary>
        [TestMethod]
        public void SwapPositions_NullActionB_Throws()
        {
            var service = new AgendaActionService(UnitOfWorkMocker.MockUnitOfWork().Object);

            try
            {
                service.SwapPositions(AgendaActionModels.GetValidAgendaAction(), null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("actionB", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="AgendaActionService.SwapPositions"/> commits changes to the data store.
        /// </summary>
        [TestMethod]
        public void SwapPositions_Valid_Saves()
        {
            var actionA = AgendaActionModels.GetValidAgendaAction(1);
            actionA.Position = 1;

            var actionB = AgendaActionModels.GetValidAgendaAction(2);
            actionB.Position = 2;

            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(new[] { actionA, actionB });
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);

            var service = new AgendaActionService(mockUnitOfWork.Object);
            service.SwapPositions(actionA, actionB);

            agendaActionRepository.Verify(repository => repository.Save(actionA), Times.Once);
            agendaActionRepository.Verify(repository => repository.Save(actionB), Times.Once);
        }

        /// <summary>
        /// Ensures <see cref="AgendaActionService.SwapPositions"/> throws if the provided actions have a different
        /// parents <see cref="AgendaItem"/>.
        /// </summary>
        [TestMethod]
        public void SwapPositions_DifferentAgendaItem_Throws()
        {
            var actionA = AgendaActionModels.GetValidAgendaAction(1);
            actionA.Position = 1;
            actionA.AgendaAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem(1);

            var actionB = AgendaActionModels.GetValidAgendaAction(2);
            actionB.Position = 2;
            actionB.AgendaAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem(2);

            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(new[] { actionA, actionB });
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);

            var service = new AgendaActionService(mockUnitOfWork.Object);

            try
            {
                service.SwapPositions(actionA, actionB);
                Assert.Fail($"{nameof(DifferentAgendaItemException<BaseAction>)} not thrown.");
            }
            catch (DifferentAgendaItemException<BaseAction> exception)
            {
                Assert.AreSame(actionA, exception.ElementA);
                Assert.AreSame(actionB, exception.ElementB);
            }
        }
    }
}
