using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.ActionItems;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.ActionItems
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
                Assert.AreEqual(nameof(NewRecordActionItemViewModelBuilder.SetReportAgendaItem), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewRecordActionItemViewModelBuilder.Build"/> returns an updated view model instead
        /// of a new one if <see cref="NewRecordActionItemViewModelBuilder.SetViewModel"/> was used.
        /// </summary>
        [TestMethod]
        public void Build_ExistingViewModel_Updates()
        {
            var targetReportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            var existingModel = new NewRecordActionItemViewModel
            {
                Action = "Test Action",
                ReportAgendaItemId = targetReportAgendaItem.Id
            };

            var returnedModel = GetBuilderWithMocks()
                .SetViewModel(existingModel)
                .Build();

            Assert.AreSame(existingModel, returnedModel);
        }

        /// <summary>
        /// Ensures that <see cref="NewRecordActionItemViewModelBuilder.Build"/> returns a view model with the
        /// <see cref="NewRecordActionItemViewModel.ReportAgendaItemId"/> property set to the Id of the provided
        /// <see cref="ReportAgendaItem"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsReportAgendaItemId()
        {
            var expectedReportAgendaItem = ReportAgendaItemModels.GetValidReportAgendaItem();
            var builder = GetBuilderWithMocks();

            var returnedModel = builder
                .SetReportAgendaItem(expectedReportAgendaItem)
                .Build();

            Assert.AreEqual(expectedReportAgendaItem.Id, returnedModel.ReportAgendaItemId);
        }

        /// <summary>
        /// Ensures that <see cref="NewRecordActionItemViewModelBuilder.Build"/> returns a view model with the
        /// <see cref="NewRecordActionItemViewModel.Actionees"/> property set.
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
            var builder = GetBuilderWithMocks();

            var returnedModel = builder
                .SetReportAgendaItem(ReportAgendaItemModels.GetValidReportAgendaItem())
                .Build();

            // Ensure included actionees are set.
            var returnedIncludedActioneeValues = returnedModel.Actionees.ExplicitlyIncludedActionees
                .Items.Select(item => item.Value);
            CollectionAssert.AreEqual(expectedActioneeIds.ToList(), returnedIncludedActioneeValues.ToList());

            // Ensure exempt actionees are set.
            var returnedExemptActioneeValues = returnedModel.Actionees.SelfExemptedActionees
                .Items.Select(item => item.Value);
            CollectionAssert.AreEqual(expectedActioneeIds.ToList(), returnedExemptActioneeValues.ToList());
        }

        /// <summary>
        /// Gets a <see cref="NewRecordActionItemViewModelBuilder"/> created using mocked repositories.
        /// </summary>
        /// <returns>Builder with mocks.</returns>
        private static NewRecordActionItemViewModelBuilder GetBuilderWithMocks()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockReportAgendaItemSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoBodySetup().Object);

            return new NewRecordActionItemViewModelBuilder(mockUnitOfWork.Object);
        }
    }
}
