using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.UpdateModal;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.UpdateModal
{
    /// <summary>
    /// Tests for <see cref="UpdateAgendaActionDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class UpdateAgendaActionDomainModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="UpdateAgendaActionDomainModelBuilder"/> throws if a null
        /// <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new UpdateAgendaActionDomainModelBuilder(null, new Mock<IClassificationService>().Object, new ReleasabilityMembersHelper(new Mock<UnitOfWork>().Object));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="UpdateAgendaActionDomainModelBuilder"/> throws if a null
        /// <see cref="IClassificationService"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullClassificationService_Throws()
        {
            try
            {
                new UpdateAgendaActionDomainModelBuilder(new Mock<UnitOfWork>().Object, null, new ReleasabilityMembersHelper(new Mock<UnitOfWork>().Object));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("classificationService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="UpdateAgendaActionDomainModelBuilder"/> throws if a null
        /// <see cref="ReleasabilityMembersHelper"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullReleasabilityMembersHelper_Throws()
        {
            try
            {
                new UpdateAgendaActionDomainModelBuilder(new Mock<UnitOfWork>().Object, new Mock<IClassificationService>().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("releasabilityMembersHelper", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="UpdateAgendaActionDomainModelBuilder.Build"/> throws if
        /// <see cref="UpdateAgendaActionDomainModelBuilder.SetViewModel"/> has not been called.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = GetValidBuilder();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(nameof(UpdateAgendaActionDomainModelBuilder.SetViewModel), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="UpdateAgendaActionDomainModelBuilder.Build"/> updates the correct entity from the data
        /// store based on the ID of the <see cref="AgendaAction"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_GetsCorrectEntity()
        {
            var expectedEntity = AgendaActionModels.GetValidAgendaAction();
            var viewModel = GetValidViewModel(expectedEntity);
            var builder = GetValidBuilder();

            var domainModel = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(expectedEntity.Id, domainModel.Id);
        }

        /// <summary>
        /// Ensures <see cref="UpdateAgendaActionDomainModelBuilder.Build"/> updates the description property.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsDescription()
        {
            var viewModel = GetValidViewModel(AgendaActionModels.GetValidAgendaAction());

            var domainModel = GetValidBuilder()
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(viewModel.Description, domainModel.Description);
        }

        /// <summary>
        /// Gets a builder configured with a mock unit of work.
        /// </summary>
        /// <returns>Configured builder for use in tests.</returns>
        private static UpdateAgendaActionDomainModelBuilder GetValidBuilder()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockAgendaActionSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockReleasabilitySetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockCommunitySetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);

            var releasabilityMembersHelper = new ReleasabilityMembersHelper(mockUnitOfWork.Object);

            return new UpdateAgendaActionDomainModelBuilder(mockUnitOfWork.Object, new Mock<IClassificationService>().Object, releasabilityMembersHelper);
        }

        /// <summary>
        /// Method for getting a valid view model for use in tests.
        /// </summary>
        /// <param name="agendaAction">The agenda action to build the view model with.</param>
        /// <returns>A valid view model.</returns>
        private static UpdateAgendaActionViewModel GetValidViewModel(AgendaAction agendaAction)
        {
            return new UpdateAgendaActionViewModel(agendaAction)
            {
                Description = "Test description",
                Releasability = new ReleasabilityEditorModel
                {
                    ReleasabilityId = 1
                },
                Classification = new ClassificationEditorModel
                {
                    ClassificationId = 1
                }
            };
        }
    }
}
