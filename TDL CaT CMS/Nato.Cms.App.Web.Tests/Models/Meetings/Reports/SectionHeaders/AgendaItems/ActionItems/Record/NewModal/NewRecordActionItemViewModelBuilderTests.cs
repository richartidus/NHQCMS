using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal
{
    /// <summary>
    /// Unit tests for <see cref="NewRecordActionItemViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class NewRecordActionItemViewModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="NewRecordActionItemViewModelBuilder"/> throws if a null
        /// <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new NewRecordActionItemViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewRecordActionItemViewModelBuilder.Build"/> throws if the builder is in an invalid
        /// state.
        /// </summary>
        [TestMethod]
        public void Build_InvalidBuilder_Throws()
        {
            var builder = GetBuilderWithMocks();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(nameof(NewRecordActionItemViewModelBuilder.SetRecordAgendaItem), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewRecordActionItemViewModelBuilder.Build"/> returns an updated view model instead
        /// of a new one if <see cref="NewRecordActionItemViewModelBuilder.SetViewModel"/> was used.
        /// </summary>
        [TestMethod]
        public void Build_ExistingViewModel_Updates()
        {
            var targetRecordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            var existingModel = new NewRecordActionItemViewModel
            {
                Description = "Test Action",
                RecordAgendaItemId = targetRecordAgendaItem.Id
            };

            var returnedModel = GetBuilderWithMocks()
                .SetViewModel(existingModel)
                .Build();

            Assert.AreSame(existingModel, returnedModel);
        }

        /// <summary>
        /// Ensures that <see cref="NewRecordActionItemViewModelBuilder.Build"/> returns a view model with the
        /// <see cref="NewRecordActionItemViewModel.RecordAgendaItemId"/> property set to the Id of the provided
        /// <see cref="RecordAgendaItem"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsRecordAgendaItemId()
        {
            var expectedRecordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            var builder = GetBuilderWithMocks();

            var returnedModel = builder
                .SetRecordAgendaItem(expectedRecordAgendaItem)
                .Build();

            Assert.AreEqual(expectedRecordAgendaItem.Id, returnedModel.RecordAgendaItemId);
        }

        /// <summary>
        /// Ensures that <see cref="NewRecordActionItemViewModelBuilder.Build"/> returns a view model with the
        /// <see cref="NewRecordActionItemViewModel.NextActionItemNumber"/> property propulated.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsNextActionItemNumber()
        {
            var recordAgendaItem = RecordAgendaItemModels.GetValidRecordAgendaItem();
            var builder = GetBuilderWithMocks();

            var returnedModel = builder
                .SetRecordAgendaItem(recordAgendaItem)
                .Build();

            var expectedNextActionItemNumber = "01/01";

            Assert.AreEqual(expectedNextActionItemNumber, returnedModel.NextActionItemNumber);
        }

        /// <summary>
        /// Ensures that <see cref="NewRecordActionItemViewModelBuilder.Build"/> returns a view model with the
        /// <see cref="BaseActionItemViewModel.Actionees"/> property set.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsActionees()
        {
            // Create a list to hold all the expected actionee IDs, then add the expected IDs to the list.
            var expectedActioneeIds = new List<int>();
            expectedActioneeIds.AddRange(
                MeetingModels.GetValidMeeting().Releasability.AllNations.Select(actionee => actionee.Id));
            expectedActioneeIds.AddRange(
                UnitOfWorkMocker.MockNatoBodySetup().Object.Get().Select(natoBody => natoBody.Id));
            expectedActioneeIds.Add(
                MeetingModels.GetValidMeeting().Group.SupportStaff.Id);
            expectedActioneeIds.AddRange(
                UnitOfWorkMocker.MockMultinationalOrganisationSetup().Object.Get().Select(multinationalOrganisation => multinationalOrganisation.Id));
            var builder = GetBuilderWithMocks();

            var returnedModel = builder
                .SetRecordAgendaItem(RecordAgendaItemModels.GetValidRecordAgendaItem())
                .Build();

            // Ensure included actionees are set.
            var returnedIncludedActioneeValues = returnedModel.Actionees.ExplicitlyIncludedActionees
                .Items.Select(item => item.Value);
            CollectionAssert.AreEqual(expectedActioneeIds.ToList(), returnedIncludedActioneeValues.ToList());
        }

        /// <summary>
        /// Gets a <see cref="NewRecordActionItemViewModelBuilder"/> created using mocked repositories.
        /// </summary>
        /// <returns>Builder with mocks.</returns>
        private static NewRecordActionItemViewModelBuilder GetBuilderWithMocks()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockRecordAgendaItemSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoBodySetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockMultinationalOrganisationSetup().Object);

            return new NewRecordActionItemViewModelBuilder(mockUnitOfWork.Object);
        }
    }
}
