using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Interfaces;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Unit tests for <see cref="PositionalEntityService{TPositionalEntity}"/>.
    /// </summary>
    [TestClass]
    public class PositionalEntityServiceTests
    {
        /// <summary>
        /// Ensures <see cref="PositionalEntityService{TPositionalEntity}.SwapPositions"/> correctly swaps the
        /// <see cref="IPositionalEntity.Position"/> properties of two <see cref="IPositionalEntity"/> entities.
        /// </summary>
        [TestMethod]
        public void SwapPositions_Valid_Swaps()
        {
            const int initialPositionA = 1;
            const int initialPositionB = 2;

            // Get models of entities that are positional.
            var positionalEntityA = AgendaActionModels.GetValidAgendaAction(1);
            positionalEntityA.Position = initialPositionA;

            var positionalEntityB = AgendaActionModels.GetValidAgendaAction(2);
            positionalEntityB.Position = initialPositionB;

            // Add the models to the repository of their type.
            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(new[] { positionalEntityA, positionalEntityB });
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);

            // Swap the positions of the entities.
            var service = new PositionalEntityService<AgendaAction>(mockUnitOfWork.Object);
            service.SwapPositions(positionalEntityA, positionalEntityB);

            // Ensure positions have swapped.
            Assert.AreEqual(initialPositionA, positionalEntityB.Position);
            Assert.AreEqual(initialPositionB, positionalEntityA.Position);
        }

        /// <summary>
        /// Ensures <see cref="PositionalEntityService{TPositionalEntity}.SwapPositions"/> correctly swaps the
        /// <see cref="IPositionalEntity.Position"/> properties of two <see cref="IPositionalEntity"/> entities
        /// when the <see cref="IPositionalEntity.PositionContext"/> values are null.
        /// </summary>
        [TestMethod]
        public void SwapPositions_NullContexts_Swaps()
        {
            const int initialPositionA = 1;
            const int initialPositionB = 2;

            // Get models of entities that are positional with null contexts.
            var positionalEntityA = ClassificationModels.GetValidClassification(1);
            positionalEntityA.Position = initialPositionA;

            var positionalEntityB = ClassificationModels.GetValidClassification(2);
            positionalEntityB.Position = initialPositionB;

            // Add the models to the repository of their type.
            var classificationRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<Classification>, Classification>(new[] { positionalEntityA, positionalEntityB });
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(classificationRepository.Object);

            // Swap the positions of the entities.
            var service = new PositionalEntityService<Classification>(mockUnitOfWork.Object);
            service.SwapPositions(positionalEntityA, positionalEntityB);

            // Ensure positions have swapped.
            Assert.AreEqual(initialPositionA, positionalEntityB.Position);
            Assert.AreEqual(initialPositionB, positionalEntityA.Position);
        }

        /// <summary>
        /// Ensures <see cref="PositionalEntityService{TPositionalEntity}.SwapPositions"/> throws if null is passed as
        /// the first parameter.
        /// </summary>
        [TestMethod]
        public void SwapPositions_NullEntityA_Throws()
        {
            var service = new PositionalEntityService<AgendaAction>(UnitOfWorkMocker.MockUnitOfWork().Object);

            try
            {
                service.SwapPositions(null, AgendaActionModels.GetValidAgendaAction());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("entityA", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="PositionalEntityService{TPositionalEntity}.SwapPositions"/> throws if null is passed as
        /// the second parameter.
        /// </summary>
        [TestMethod]
        public void SwapPositions_NullEntityB_Throws()
        {
            var service = new PositionalEntityService<AgendaAction>(UnitOfWorkMocker.MockUnitOfWork().Object);

            try
            {
                service.SwapPositions(AgendaActionModels.GetValidAgendaAction(), null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("entityB", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="PositionalEntityService{TPositionalEntity}.SwapPositions"/> commits changes to the data
        /// store.
        /// </summary>
        [TestMethod]
        public void SwapPositions_Valid_Saves()
        {
            // Get models of entities that are positional.
            var positionalEntityA = AgendaActionModels.GetValidAgendaAction(1);
            positionalEntityA.Position = 1;

            var positionalEntityB = AgendaActionModels.GetValidAgendaAction(2);
            positionalEntityB.Position = 2;

            // Add the models to the repository of their type.
            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(new[] { positionalEntityA, positionalEntityB });
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);

            // Swap the positions of the entities.
            var service = new PositionalEntityService<AgendaAction>(mockUnitOfWork.Object);
            service.SwapPositions(positionalEntityA, positionalEntityB);

            // Ensure both objects were saved.
            agendaActionRepository.Verify(repository => repository.Save(positionalEntityA), Times.Once);
            agendaActionRepository.Verify(repository => repository.Save(positionalEntityB), Times.Once);
        }

        /// <summary>
        /// Ensures <see cref="PositionalEntityService{TPositionalEntity}.SwapPositions"/> throws if the provided
        /// entities have different parent <see cref="IPositionalEntity.PositionContext"/>s.
        /// </summary>
        [TestMethod]
        public void SwapPositions_DifferentContext_Throws()
        {
            var positionalEntityA = AgendaActionModels.GetValidAgendaAction(1);
            positionalEntityA.Position = 1;
            positionalEntityA.AgendaAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem(1);

            var positionalEntityB = AgendaActionModels.GetValidAgendaAction(2);
            positionalEntityB.Position = 2;
            positionalEntityB.AgendaAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem(2);

            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(new[] { positionalEntityA, positionalEntityB });
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);

            var service = new PositionalEntityService<AgendaAction>(mockUnitOfWork.Object);

            try
            {
                service.SwapPositions(positionalEntityA, positionalEntityB);
                Assert.Fail($"{nameof(DifferentPositionContextException<AgendaAction>)} not thrown.");
            }
            catch (DifferentPositionContextException<AgendaAction> exception)
            {
                Assert.AreSame(positionalEntityA, exception.EntityA);
                Assert.AreSame(positionalEntityB, exception.EntityB);
            }
        }

        /// <summary>
        /// Ensures <see cref="PositionalEntityService{TPositionalEntity}.SwapPositions"/> throws if one
        /// of the provided entities has a <see cref="IPositionalEntity.PositionContext"/> but the other is null.
        /// </summary>
        [TestMethod]
        public void SwapPositions_MixedDefinedAndNullContexts_Throws()
        {
            var positionalEntityA = AgendaActionModels.GetValidAgendaAction(1);
            positionalEntityA.Position = 1;
            positionalEntityA.AgendaAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem(1);

            var positionalEntityB = AgendaActionModels.GetValidAgendaAction(2);
            positionalEntityB.Position = 2;
            positionalEntityB.AgendaAgendaItem = null;

            var agendaActionRepository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<
                GenericRepository<AgendaAction>, AgendaAction>(new[] { positionalEntityA, positionalEntityB });
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(agendaActionRepository.Object);

            var service = new PositionalEntityService<AgendaAction>(mockUnitOfWork.Object);

            try
            {
                service.SwapPositions(positionalEntityA, positionalEntityB);
                Assert.Fail($"{nameof(DifferentPositionContextException<AgendaAction>)} not thrown.");
            }
            catch (DifferentPositionContextException<AgendaAction> exception)
            {
                Assert.AreSame(positionalEntityA, exception.EntityA);
                Assert.AreSame(positionalEntityB, exception.EntityB);
            }
        }
    }
}
