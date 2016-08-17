using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.ActionItemStatusList;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.App.Web.Tests.Models.ActionItemStatus
{
    /// <summary>
    /// Unit tests for <see cref="RecordActionItemStatusViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class RecordActionItemStatusViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that the constructor of <see cref="RecordActionItemStatusViewModelBuilder"/> throws if a null
        /// <see cref="PermissionChecker"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullPermissionChecker_Throws()
        {
            try
            {
                new RecordActionItemStatusViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("permissionChecker", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> throws if
        /// <see cref="RecordActionItemStatusViewModelBuilder.SetRecordActionItem"/> has been set to null.
        /// </summary>
        [TestMethod]
        public void Build_RecordActionItemNull_Throws()
        {
            var builder = NewValidBuilder();
            builder.SetRecordActionItem(null);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(
                    nameof(RecordActionItemStatusViewModelBuilder.SetRecordActionItem),
                    exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> throws if
        /// <see cref="RecordActionItemStatusViewModelBuilder.SetCurrentUser"/> has been set to null.
        /// </summary>
        [TestMethod]
        public void Build_CurrentUserNull_Throws()
        {
            var builder = NewValidBuilder();
            builder.SetCurrentUser(null);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(
                    nameof(RecordActionItemStatusViewModelBuilder.SetCurrentUser),
                    exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly populates fields that
        /// are from the item provided to <see cref="RecordActionItemStatusViewModelBuilder.SetRecordActionItem"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsActionItemProperties()
        {
            var domainModel = RecordActionItemModels.GetValidRecordActionItem();
            var builder = NewValidBuilder();

            builder.SetRecordActionItem(domainModel);
            var viewModel = builder.Build();

            Assert.AreEqual(domainModel.Id, viewModel.Id);
            Assert.AreEqual(domainModel.FormattedNumber, viewModel.FormattedNumber);
            Assert.AreEqual(domainModel.Action, viewModel.Action);
            Assert.AreEqual(domainModel.Deadline.ToString(), viewModel.Deadline);
            Assert.AreEqual(domainModel.SilentProcedure, viewModel.SilentProcedure);
            Assert.AreEqual(domainModel.Status, viewModel.Status);
            Assert.AreEqual(domainModel.MeetingRaisedAt.Id, viewModel.MeetingRaisedAtId);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly converts included
        /// actionees to a list of <see cref="ActioneeViewModel"/> in the view model.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsIncludedActionees()
        {
            // Gets the domain model and sets actionees to a blank list, to ensure no existing actionees interfere with
            // the test.
            var domainModel = RecordActionItemModels.GetValidRecordActionItem();
            domainModel.Actionees = new List<ActionItemActionee>();

            // Create a list of actionees we expect to be in the view model, and add them to the domain model.
            var expectedActionees = new DocumentOwner[]
            {
                DocumentOwnerModels.GetValidSupportStaff(),
                NationModels.GetValidNation()
            };
            foreach (var expectedActionee in expectedActionees)
            {
                domainModel.ExplictlyIncludeActionee(expectedActionee);
            }

            // Get the builder that will populate the view model.
            var builder = NewValidBuilder();

            // Build the view model.
            builder.SetRecordActionItem(domainModel);
            var viewModel = builder.Build();

            // Assert view model contains all the domain models.
            CollectionAssert.AreEqual(
                expectedActionees.Select(actioneeDomainModel => actioneeDomainModel.Id).ToList(),
                viewModel.IncludedActionees.Select(actioneeViewModel => actioneeViewModel.Id).ToList());
            CollectionAssert.AreEqual(
                expectedActionees.Select(actioneeDomainModel => actioneeDomainModel.Abbreviation).ToList(),
                viewModel.IncludedActionees.Select(actioneeViewModel => actioneeViewModel.Abbreviation).ToList());
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly converts exempt
        /// actionees to a list of <see cref="ActioneeViewModel"/> in the view model.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsExemptActionees()
        {
            // Gets the domain model and sets actionees to a blank list, to ensure no existing actionees interfere with
            // the test.
            var domainModel = RecordActionItemModels.GetValidRecordActionItem();
            domainModel.Actionees = new List<ActionItemActionee>();

            // Create a list of actionees we expect to be in the view model, and add them to the domain model.
            var expectedActionees = new DocumentOwner[]
            {
                DocumentOwnerModels.GetValidNatoBody(1),
                NationModels.GetValidNation(2)
            };
            foreach (var expectedActionee in expectedActionees)
            {
                domainModel.SelfExemptActionee(expectedActionee);
            }

            // Get the builder that will populate the view model.
            var builder = NewValidBuilder();

            // Build the view model.
            builder.SetRecordActionItem(domainModel);
            var viewModel = builder.Build();

            // Assert view model contains all the domain models.
            CollectionAssert.AreEqual(
                expectedActionees.Select(actioneeDomainModel => actioneeDomainModel.Id).ToList(),
                viewModel.ExemptActionees.Select(actioneeViewModel => actioneeViewModel.Id).ToList());
            CollectionAssert.AreEqual(
                expectedActionees.Select(actioneeDomainModel => actioneeDomainModel.Abbreviation).ToList(),
                viewModel.ExemptActionees.Select(actioneeViewModel => actioneeViewModel.Abbreviation).ToList());
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="RecordActionItemStatusViewModel.CanRespond"/> if the user can respond.
        /// </summary>
        [TestMethod]
        public void Build_CanRespond_SetsCanRespondTrue()
        {
            var builder = NewValidBuilder();

            var viewModel = builder
                .SetCurrentUser(UserModels.GetValidUser())
                .SetRecordActionItem(RecordActionItemModels.GetValidRecordActionItem())
                .Build();

            Assert.IsTrue(viewModel.CanRespond);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="RecordActionItemStatusViewModel.CanRespond"/> if the user can not respond.
        /// </summary>
        [TestMethod]
        public void Build_UserWithoutPermission_SetsCanRespondFalse()
        {
            // Create a permission checker that always returns false, so the user does not have permission to respond.
            var mockPermissionChecker = new Mock<IPermissionChecker>();
            mockPermissionChecker
                .Setup(permissionChecker => permissionChecker.HasPermission(
                    It.IsAny<Account>(),
                    It.IsAny<Permission>()))
                .Returns(false);

            // Create builder using above permission checker.
            var builder = new RecordActionItemStatusViewModelBuilder(mockPermissionChecker.Object);

            // Build the view model.
            var viewModel = builder
                .SetRecordActionItem(RecordActionItemModels.GetValidRecordActionItem())
                .SetCurrentUser(UserModels.GetValidUser())
                .Build();

            // Assert property is set correctly.
            Assert.IsFalse(viewModel.CanRespond);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="RecordActionItemStatusViewModel.CanRespond"/> to false if the user's participating entity is not
        /// an included actionee.
        /// </summary>
        [TestMethod]
        public void Build_UserActioneeNotIncluded_SetsCanRespondFalse()
        {
            // Create the builder and action item that will be used in the test.
            var builder = NewValidBuilder();
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Reset actionees to ensure only actionee added below exists.
            actionItem.Actionees = new List<ActionItemActionee>();

            // Get a user to use in the test, and exempt that users entity from the action item.
            var exemptUser = UserModels.GetValidUser();
            actionItem.SelfExemptActionee(exemptUser.GetParticipatingEntity());

            // Build the view model.
            var viewModel = builder
                .SetCurrentUser(exemptUser)
                .SetRecordActionItem(actionItem)
                .Build();

            // Assert CanRespond is false.
            Assert.IsFalse(viewModel.CanRespond);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="RecordActionItemStatusViewModel.CanRespond"/> if the item is not accepting responses.
        /// </summary>
        [TestMethod]
        public void Build_ItemNotAcceptingResponses_SetsCanRespondFalse()
        {
            var builder = NewValidBuilder();

            // Create an action item and set it to closed (this marks it as not accepting responses).
            var closedActionItem = RecordActionItemModels.GetValidRecordActionItem();
            closedActionItem.Status = Domain.Models.Enums.ActionItemStatus.Closed;

            var viewModel = builder
                .SetCurrentUser(UserModels.GetValidUser())
                .SetRecordActionItem(closedActionItem)
                .Build();

            Assert.IsFalse(viewModel.CanRespond);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="RecordActionItemStatusViewModel.ResponsesReceived"/> to an empty list if there are no responses.
        /// </summary>
        [TestMethod]
        public void Build_ItemHasNoResponses_NotNull()
        {
            var builder = NewValidBuilder();

            // Get a valid item and clear its responses.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            actionItem.ActionItemResponses = null;

            // Build the view model using the item created above.
            var viewModel = builder
                .SetCurrentUser(UserModels.GetValidUser())
                .SetRecordActionItem(actionItem)
                .Build();

            // Assert the response is in the view model.
            Assert.IsNotNull(viewModel.ResponsesReceived);
        }

        /// <summary>
        /// Ensures that <see cref="RecordActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="RecordActionItemStatusViewModel.ResponsesReceived"/> if the item has existing responses.
        /// </summary>
        [TestMethod]
        public void Build_ItemHasResponses_SetsResponses()
        {
            var builder = NewValidBuilder();

            // Get a valid item and clear its responses so only added test responses are tested.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            actionItem.ActionItemResponses = new List<ActionItemResponse>();

            // Create and add the response we expect to be in the model.
            var expectedResponse = new ActionItemResponse
            {
                User = UserModels.GetValidUser(),
                Revision = RevisionModels.GetValidRevision(),
                IntroducedAtMeeting = MeetingModels.GetValidMeeting(),
                RecordActionItem = actionItem
            };
            actionItem.ActionItemResponses.Add(expectedResponse);

            // Build the view model using the item created above.
            var viewModel = builder
                .SetCurrentUser(UserModels.GetValidUser())
                .SetRecordActionItem(actionItem)
                .Build();

            // Assert the response is in the view model.
            CollectionAssert.Contains(viewModel.ResponsesReceived.ToList(), expectedResponse);
        }

        /// <summary>
        /// Gets a builder in a valid state to call <see cref="RecordActionItemStatusViewModelBuilder.Build"/>.
        /// </summary>
        /// <returns>Valid builder that has been set up.</returns>
        private static RecordActionItemStatusViewModelBuilder NewValidBuilder()
        {
            // Create permission checker service that will be used by the builder. Set all users to have permission for
            // testing.
            var mockPermissionChecker = new Mock<IPermissionChecker>();
            mockPermissionChecker
                .Setup(permissionChecker => permissionChecker.HasPermission(
                    It.IsAny<Account>(),
                    It.IsAny<Permission>()))
                .Returns(true);

            // Create builder using above permission checker service.
            var validBuilder = new RecordActionItemStatusViewModelBuilder(mockPermissionChecker.Object);

            // Set the builder up.
            validBuilder.SetRecordActionItem(RecordActionItemModels.GetValidRecordActionItem());
            validBuilder.SetCurrentUser(UserModels.GetValidUser());

            return validBuilder;
        }
    }
}
