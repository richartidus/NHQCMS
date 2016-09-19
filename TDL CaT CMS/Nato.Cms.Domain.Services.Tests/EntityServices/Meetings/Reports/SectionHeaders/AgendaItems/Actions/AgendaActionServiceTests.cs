using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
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
    }
}
