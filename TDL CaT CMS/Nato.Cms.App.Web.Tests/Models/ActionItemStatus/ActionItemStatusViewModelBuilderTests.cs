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
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.App.Web.Tests.Models.ActionItemStatus
{
    /// <summary>
    /// Unit tests for <see cref="ActionItemStatusViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class ActionItemStatusViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that the constructor of <see cref="ActionItemStatusViewModelBuilder"/> throws if a null
        /// <see cref="PermissionChecker"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullPermissionChecker_Throws()
        {
            try
            {
                new ActionItemStatusViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("permissionChecker", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> throws if
        /// <see cref="ActionItemStatusViewModelBuilder.SetActionItem"/> has been set to null.
        /// </summary>
        [TestMethod]
        public void Build_ActionItemNull_Throws()
        {
            var builder = NewValidBuilder();
            builder.SetActionItem(null);

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(
                    nameof(ActionItemStatusViewModelBuilder.SetActionItem),
                    exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> throws if
        /// <see cref="ActionItemStatusViewModelBuilder.SetCurrentUser"/> has been set to null.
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
                    nameof(ActionItemStatusViewModelBuilder.SetCurrentUser),
                    exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly populates fields that
        /// are from the item provided to <see cref="ActionItemStatusViewModelBuilder.SetActionItem"/>.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsActionItemProperties()
        {
            var domainModel = RecordActionItemModels.GetValidRecordActionItem();
            var builder = NewValidBuilder();

            builder.SetActionItem(domainModel);
            var viewModel = builder.Build();

            Assert.AreEqual(domainModel.Id, viewModel.Id);
            Assert.AreEqual(domainModel.FormattedNumber, viewModel.FormattedNumber);
            Assert.AreEqual(domainModel.Description, viewModel.Description);
            Assert.AreEqual(domainModel.Deadline, viewModel.Deadline);
            Assert.AreEqual(domainModel.SilenceProcedure, viewModel.SilenceProcedure);
            Assert.AreEqual(domainModel.State, viewModel.State);
            Assert.AreEqual(domainModel.Meeting.Id, viewModel.MeetingId);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly converts included
        /// actionees to a list of <see cref="ActioneeViewModel"/> in the view model.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsIncludedActionees()
        {
            // Get the domain model.
            var domainModel = RecordActionItemModels.GetValidRecordActionItem();

            // Testing explicit actionees, so include all needs to be false.
            domainModel.IncludeAllActionees = false;

            // Create a list of actionees we expect to be in the view model, and add them to the domain model.
            var expectedActionees = new DocumentOwner[]
            {
                NationModels.GetValidNation(),
                DocumentOwnerModels.GetValidSupportStaff()
            };
            foreach (var expectedActionee in expectedActionees)
            {
                domainModel.ExplictlyIncludeActionee(expectedActionee);
            }

            // Get the builder that will populate the view model.
            var builder = NewValidBuilder();

            // Build the view model.
            builder.SetActionItem(domainModel);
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
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly converts exempt
        /// actionees to a list of <see cref="ActioneeViewModel"/> in the view model.
        /// </summary>
        [TestMethod]
        public void Build_Valid_SetsExemptActionees()
        {
            // Get the domain model.
            var domainModel = RecordActionItemModels.GetValidRecordActionItem();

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
            builder.SetActionItem(domainModel);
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
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="ActionItemStatusViewModel.CanRespond"/> if the user can respond.
        /// </summary>
        [TestMethod]
        public void Build_CanRespond_SetsCanRespondTrue()
        {
            var builder = NewValidBuilder();

            // Gets the action item and sets include all actionees to true, making it so the user can respond.
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();
            actionItem.IncludeAllActionees = true;

            var viewModel = builder
                .SetCurrentUser(CreateUserWithAccountAndGroup())
                .SetActionItem(actionItem)
                .Build();

            Assert.IsTrue(viewModel.CanRespond);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="ActionItemStatusViewModel.CanRespond"/> if the user can not respond.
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
            var builder = new ActionItemStatusViewModelBuilder(mockPermissionChecker.Object);

            // Build the view model.
            var viewModel = builder
                .SetActionItem(RecordActionItemModels.GetValidRecordActionItem())
                .SetCurrentUser(CreateUserWithAccountAndGroup())
                .Build();

            // Assert property is set correctly.
            Assert.IsFalse(viewModel.CanRespond);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="ActionItemStatusViewModel.CanRespond"/> to false if the user's participating entity is not
        /// an included actionee.
        /// </summary>
        [TestMethod]
        public void Build_UserActioneeNotIncluded_SetsCanRespondFalse()
        {
            // Create the builder and action item that will be used in the test.
            var builder = NewValidBuilder();
            var actionItem = RecordActionItemModels.GetValidRecordActionItem();

            // Get a user to use in the test, and exempt that users entity from the action item.
            var exemptUser = CreateUserWithAccountAndGroup();
            actionItem.SelfExemptActionee(exemptUser.GetParticipatingEntity());

            // Build the view model.
            var viewModel = builder
                .SetCurrentUser(exemptUser)
                .SetActionItem(actionItem)
                .Build();

            // Assert CanRespond is false.
            Assert.IsFalse(viewModel.CanRespond);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="ActionItemStatusViewModel.CanRespond"/> if the item is not accepting responses.
        /// </summary>
        [TestMethod]
        public void Build_ItemNotAcceptingResponses_SetsCanRespondFalse()
        {
            var builder = NewValidBuilder();

            // Create an action item and set it to closed (this marks it as not accepting responses).
            var closedActionItem = RecordActionItemModels.GetValidRecordActionItem();
            closedActionItem.State = AgendaItemElementState.Closed;

            var viewModel = builder
                .SetCurrentUser(CreateUserWithAccountAndGroup())
                .SetActionItem(closedActionItem)
                .Build();

            Assert.IsFalse(viewModel.CanRespond);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="ActionItemStatusViewModel.MeetingsWithResponses"/> to an empty list if there are no responses.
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
                .SetCurrentUser(CreateUserWithAccountAndGroup())
                .SetActionItem(actionItem)
                .Build();

            // Assert the response is in the view model.
            Assert.IsNotNull(viewModel.MeetingsWithResponses);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItemStatusViewModelBuilder.Build"/> correctly sets
        /// <see cref="ActionItemStatusViewModel.MeetingsWithResponses"/> if the item has existing responses.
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
                CreatedBy = UserModels.GetValidUser(),
                Revision = RevisionModels.GetValidRevision(),
                ActionItem = actionItem
            };
            actionItem.ActionItemResponses.Add(expectedResponse);

            // Build the view model using the item created above.
            var viewModel = builder
                .SetCurrentUser(CreateUserWithAccountAndGroup())
                .SetActionItem(actionItem)
                .Build();

            // Assert the response is in the view model.
            CollectionAssert.Contains(viewModel.MeetingsWithResponses.First().Value, expectedResponse);
        }

        /// <summary>
        /// Gets a builder in a valid state to call <see cref="ActionItemStatusViewModelBuilder.Build"/>.
        /// </summary>
        /// <returns>Valid builder that has been set up.</returns>
        private static ActionItemStatusViewModelBuilder NewValidBuilder()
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
            var validBuilder = new ActionItemStatusViewModelBuilder(mockPermissionChecker.Object);

            // Set the builder up.
            validBuilder.SetActionItem(RecordActionItemModels.GetValidRecordActionItem());
            validBuilder.SetCurrentUser(CreateUserWithAccountAndGroup());

            return validBuilder;
        }

        /// <summary>
        /// Helper to generate user with accounts and groups.
        /// </summary>
        /// <returns>A populated user with accounts and groups.</returns>
        private static User CreateUserWithAccountAndGroup()
        {
            return UserModels.GetValidUser(1, new[] { AccountModels.CreateUserAccountLinkedToGroup(GroupModels.GetValidGroup()) });
        }
    }
}
