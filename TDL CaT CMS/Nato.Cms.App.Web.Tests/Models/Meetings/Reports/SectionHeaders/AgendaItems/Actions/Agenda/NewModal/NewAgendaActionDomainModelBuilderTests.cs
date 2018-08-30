using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.NewModal;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.NewModal
{
    /// <summary>
    /// Unit tests for <see cref="NewRecordActionItemDomainModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class NewAgendaActionDomainModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="NewAgendaActionDomainModelBuilder"/> throws if a null
        /// <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new NewAgendaActionDomainModelBuilder(null, new Mock<IClassificationService>().Object, new ReleasabilityMembersHelper(new Mock<UnitOfWork>().Object));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="NewAgendaActionDomainModelBuilder"/> throws if a null
        /// <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullClassificationService_Throws()
        {
            try
            {
                new NewAgendaActionDomainModelBuilder(new Mock<UnitOfWork>().Object, null, new ReleasabilityMembersHelper(new Mock<UnitOfWork>().Object));
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("classificationService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures the constructor of <see cref="NewAgendaActionDomainModelBuilder"/> throws if a null
        /// <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullReleasabilityMembersHelper_Throws()
        {
            try
            {
                new NewAgendaActionDomainModelBuilder(new Mock<UnitOfWork>().Object, new Mock<IClassificationService>().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("releasabilityMembersHelper", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="NewAgendaActionDomainModelBuilder.Build"/> throws if
        /// <see cref="NewAgendaActionDomainModelBuilder.SetViewModel"/> has not been set.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = GetBuilderWithMocks();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(nameof(NewAgendaActionDomainModelBuilder.SetViewModel), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="NewAgendaActionDomainModelBuilder.Build"/> sets <see cref="BaseAction.Description"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsDescription()
        {
            var viewModel = GetValidViewModel();
            var builder = GetBuilderWithMocks();
            viewModel.Classification = new ClassificationEditorModel
            {
                ClassificationId = 1
            };
            viewModel.Releasability = new ReleasabilityEditorModel
            {
                ReleasabilityId = 1
            };

            var agendaAction = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(viewModel.Description, agendaAction.Description);
        }

        /// <summary>
        /// Ensures <see cref="NewAgendaActionDomainModelBuilder.Build"/> sets <see cref="BaseAction.Position"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsPosition()
        {
            // Create a agenda item and get the next expected position from it.
            var agendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem();
            var expectedPosition = agendaItem.GetNextActionPosition();

            // Create the view model and ensure the agenda item created above is used.
            var viewModel = GetValidViewModel();
            viewModel.AgendaItemId = agendaItem.Id;
            viewModel.Classification = new ClassificationEditorModel
            {
                ClassificationId = 1
            };
            viewModel.Releasability = new ReleasabilityEditorModel
            {
                ReleasabilityId = 1
            };

            // Build the domain model.
            var builder = GetBuilderWithMocks();
            var agendaAction = builder
                .SetViewModel(viewModel)
                .Build();

            // Ensure the Position property was set.
            Assert.AreEqual(expectedPosition, agendaAction.Position);
        }

        /// <summary>
        /// Ensures <see cref="NewAgendaActionDomainModelBuilder.Build"/> sets <see cref="AgendaAction.AgendaAgendaItem"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsAgendaItem()
        {
            var expectedAgendaItem = AgendaAgendaItemModels.GetValidAgendaAgendaItem();

            var viewModel = GetValidViewModel();
            viewModel.AgendaItemId = expectedAgendaItem.Id;
            viewModel.Classification = new ClassificationEditorModel
            {
                ClassificationId = 1
            };
            viewModel.Releasability = new ReleasabilityEditorModel
            {
                ReleasabilityId = 1
            };

            var builder = GetBuilderWithMocks();

            var agendaAction = builder
                .SetViewModel(viewModel)
                .Build();

            Assert.AreEqual(expectedAgendaItem.Id, agendaAction.AgendaAgendaItem.Id);
        }

        /// <summary>
        /// Gets a <see cref="NewAgendaActionViewModel"/> with properties set to valid values.
        /// </summary>
        /// <returns>Valid view model.</returns>
        private static NewAgendaActionViewModel GetValidViewModel()
        {
            return new NewAgendaActionViewModel
            {
                AgendaItemId = AgendaAgendaItemModels.GetValidAgendaAgendaItem().Id,
                Description = "Test Action"
            };
        }

        /// <summary>
        /// Gets a <see cref="NewAgendaActionDomainModelBuilder"/> created using mocked repositories.
        /// </summary>
        /// <returns>Builder with mocks.</returns>
        private static NewAgendaActionDomainModelBuilder GetBuilderWithMocks()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockAgendaAgendaItemSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockReleasabilitySetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockCommunitySetup().Object);

            var releasabilityMembersHelper = new ReleasabilityMembersHelper(mockUnitOfWork.Object);

            return new NewAgendaActionDomainModelBuilder(mockUnitOfWork.Object, new Mock<IClassificationService>().Object, releasabilityMembersHelper);
        }
    }
}
