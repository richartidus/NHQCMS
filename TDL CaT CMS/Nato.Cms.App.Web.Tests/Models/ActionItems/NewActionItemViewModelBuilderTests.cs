using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.ActionItems;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.ActionItems
{
    /// <summary>
    /// Unit tests for <see cref="NewActionItemViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class NewActionItemViewModelBuilderTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="NewActionItemViewModelBuilder"/> throws if a null
        /// <see cref="UnitOfWork"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullUnitOfWork_Throws()
        {
            try
            {
                new NewActionItemViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewActionItemViewModelBuilder.Build"/> throws if the builder is in an invalid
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
                Assert.AreEqual(nameof(NewActionItemViewModelBuilder.SetMeeting), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="NewActionItemViewModelBuilder.Build"/> returns an updated view model instead of a
        /// new one if <see cref="NewActionItemViewModelBuilder.SetViewModel"/> was used.
        /// </summary>
        [TestMethod]
        public void Build_ExistingViewModel_Updates()
        {
            var targetMeeting = MeetingModels.GetValidMeeting();
            var existingModel = new NewActionItemViewModel
            {
                Action = "Test Action",
                MeetingId = targetMeeting.Id
            };

            var returnedModel = GetBuilderWithMocks()
                .SetViewModel(existingModel)
                .Build();

            Assert.AreSame(existingModel, returnedModel);
        }

        /// <summary>
        /// Ensures that <see cref="NewActionItemViewModelBuilder.Build"/> returns a view model with the
        /// <see cref="NewActionItemViewModel.MeetingId"/> property set to the Id of the provided
        /// <see cref="Meeting"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsMeetingId()
        {
            var expectedMeeting = MeetingModels.GetValidMeeting();
            var builder = GetBuilderWithMocks();

            var returnedModel = builder
                .SetMeeting(expectedMeeting)
                .Build();

            Assert.AreEqual(expectedMeeting.Id, returnedModel.MeetingId);
        }

        /// <summary>
        /// Ensures that <see cref="NewActionItemViewModelBuilder.Build"/> returns a view model with the
        /// <see cref="NewActionItemViewModel.Actionees"/> property set.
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
                .SetMeeting(MeetingModels.GetValidMeeting())
                .Build();

            // Ensure included actionees are set.
            var returnedIncludedActioneeValues = returnedModel.Actionees.IncludedActionees
                .Items.Select(item => item.Value);
            CollectionAssert.AreEqual(expectedActioneeIds.ToList(), returnedIncludedActioneeValues.ToList());

            // Ensure exempt actionees are set.
            var returnedExemptActioneeValues = returnedModel.Actionees.ExemptActionees
                .Items.Select(item => item.Value);
            CollectionAssert.AreEqual(expectedActioneeIds.ToList(), returnedExemptActioneeValues.ToList());
        }

        /// <summary>
        /// Gets a <see cref="NewActionItemViewModelBuilder"/> created using mocked repositories.
        /// </summary>
        /// <returns>Builder with mocks.</returns>
        private static NewActionItemViewModelBuilder GetBuilderWithMocks()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockMeetingSetup().Object);
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockNatoBodySetup().Object);

            return new NewActionItemViewModelBuilder(mockUnitOfWork.Object);
        }
    }
}
