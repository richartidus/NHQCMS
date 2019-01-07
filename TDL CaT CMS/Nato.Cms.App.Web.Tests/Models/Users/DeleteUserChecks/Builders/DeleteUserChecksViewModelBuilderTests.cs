using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserChecksViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserChecksViewModelBuilderTests
    {
        /// <summary>
        /// A mock <see cref="IDeleteUserGlobalRoleHolderViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserGlobalRoleHolderViewModelBuilder> _mockGlobalRoleHolderBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserDocumentOriginatorViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserDocumentOriginatorViewModelBuilder> _mockDocumentOriginatorBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserHeadOfBranchViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserHeadOfBranchViewModelBuilder> _mockHeadOfBranchModelBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserLastGroupManagerViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserLastGroupManagerViewModelBuilder> _mockLastGroupManagerModelBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserLastHeadOfDelegationViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserLastHeadOfDelegationViewModelBuilder> _mockLastHeadOfDelegationModelBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserCalendarEventsViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserCalendarEventsViewModelBuilder> _mockCalendarEventsModelBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserMeetingAttendeeViewModelBuilder"/> for user in tests.
        /// </summary>
        private Mock<IDeleteUserMeetingAttendeeViewModelBuilder> _mockMeetingAttendeeModelBuilder;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockGlobalRoleHolderBuilder = new Mock<IDeleteUserGlobalRoleHolderViewModelBuilder>();
            _mockDocumentOriginatorBuilder = new Mock<IDeleteUserDocumentOriginatorViewModelBuilder>();
            _mockHeadOfBranchModelBuilder = new Mock<IDeleteUserHeadOfBranchViewModelBuilder>();
            _mockLastGroupManagerModelBuilder = new Mock<IDeleteUserLastGroupManagerViewModelBuilder>();
            _mockLastHeadOfDelegationModelBuilder = new Mock<IDeleteUserLastHeadOfDelegationViewModelBuilder>();
            _mockCalendarEventsModelBuilder = new Mock<IDeleteUserCalendarEventsViewModelBuilder>();
            _mockMeetingAttendeeModelBuilder = new Mock<IDeleteUserMeetingAttendeeViewModelBuilder>();

            _mockGlobalRoleHolderBuilder.CallBase = true;
            _mockDocumentOriginatorBuilder.CallBase = true;

            _mockGlobalRoleHolderBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockGlobalRoleHolderBuilder.Object);
            _mockGlobalRoleHolderBuilder.Setup(b => b.SetDomainModel(It.IsAny<DeleteUserGlobalRoleRequest>())).Returns(_mockGlobalRoleHolderBuilder.Object);
            _mockDocumentOriginatorBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockDocumentOriginatorBuilder.Object);
            _mockDocumentOriginatorBuilder.Setup(b => b.SetDomainModel(It.IsAny<DeleteUserDocumentOriginatorRequest>())).Returns(_mockDocumentOriginatorBuilder.Object);
            _mockHeadOfBranchModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockHeadOfBranchModelBuilder.Object);
            _mockHeadOfBranchModelBuilder.Setup(b => b.SetDomainModel(It.IsAny<DeleteUserHeadOfBranchRequest>())).Returns(_mockHeadOfBranchModelBuilder.Object);
            _mockLastGroupManagerModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockLastGroupManagerModelBuilder.Object);
            _mockLastGroupManagerModelBuilder.Setup(b => b.SetDomainModel(It.IsAny<DeleteUserLastGroupManagerRequest>())).Returns(_mockLastGroupManagerModelBuilder.Object);
            _mockLastHeadOfDelegationModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockLastHeadOfDelegationModelBuilder.Object);
            _mockLastHeadOfDelegationModelBuilder.Setup(b => b.SetDomainModel(It.IsAny<DeleteUserLastHeadOfDelegationRequest>())).Returns(_mockLastHeadOfDelegationModelBuilder.Object);
            _mockCalendarEventsModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockCalendarEventsModelBuilder.Object);
            _mockMeetingAttendeeModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockMeetingAttendeeModelBuilder.Object);
            _mockMeetingAttendeeModelBuilder.Setup(b => b.SetDomainModel(It.IsAny<DeleteUserMeetingAttendeeRequest>())).Returns(_mockMeetingAttendeeModelBuilder.Object);
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserGlobalRoleHolderViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserGlobalRoleHolderViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(null, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchModelBuilder.Object, _mockLastGroupManagerModelBuilder.Object, _mockLastHeadOfDelegationModelBuilder.Object, _mockCalendarEventsModelBuilder.Object, _mockMeetingAttendeeModelBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("globalRoleHolderViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserDocumentOriginatorViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserDocumentOriginatorViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(_mockGlobalRoleHolderBuilder.Object, null, _mockHeadOfBranchModelBuilder.Object, _mockLastGroupManagerModelBuilder.Object, _mockLastHeadOfDelegationModelBuilder.Object, _mockCalendarEventsModelBuilder.Object, _mockMeetingAttendeeModelBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentOriginatorViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserHeadOfBranchViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullHeadOfBranchViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(_mockGlobalRoleHolderBuilder.Object, _mockDocumentOriginatorBuilder.Object, null, _mockLastGroupManagerModelBuilder.Object, _mockLastHeadOfDelegationModelBuilder.Object, _mockCalendarEventsModelBuilder.Object, _mockMeetingAttendeeModelBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("headOfBranchViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserLastGroupManagerViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullLastGroupManagerViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(_mockGlobalRoleHolderBuilder.Object, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchModelBuilder.Object, null, _mockLastHeadOfDelegationModelBuilder.Object, _mockCalendarEventsModelBuilder.Object, _mockMeetingAttendeeModelBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("lastGroupManagerViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserLastHeadOfDelegationViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullLastHeadOfDelegationViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(_mockGlobalRoleHolderBuilder.Object, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchModelBuilder.Object, _mockLastGroupManagerModelBuilder.Object, null, _mockCalendarEventsModelBuilder.Object, _mockMeetingAttendeeModelBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("lastHeadOfDelegationViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserCalendarEventsViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullCalendarEventsViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(_mockGlobalRoleHolderBuilder.Object, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchModelBuilder.Object, _mockLastGroupManagerModelBuilder.Object, _mockLastHeadOfDelegationModelBuilder.Object, null, _mockMeetingAttendeeModelBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("calendarEventsViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserMeetingAttendeeRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullMeetingAttendeeViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(_mockGlobalRoleHolderBuilder.Object, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchModelBuilder.Object, _mockLastGroupManagerModelBuilder.Object, _mockLastHeadOfDelegationModelBuilder.Object, _mockCalendarEventsModelBuilder.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("meetingAttendeeViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> without setting the <see cref="DeleteUserRequest"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDomainModel_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> and setting the <see cref="DeleteUserRequest"/>, it builds the <see cref="DeleteUserChecksViewModel"/> using the details from the <see cref="DeleteUserRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingDomainModel_BuildsViewModelUsingDomainModel()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var domainModel = DeleteUserModels.GetDeleteUserRequest();
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDomainModel(domainModel)
                .Build();

            Assert.AreEqual(domainModel.GlobalRoleCheck.IsDirector, viewModel.GlobalRoleHolderViewModel.IsDirector);
            Assert.AreEqual(domainModel.GlobalRoleCheck.IsDeputyDirector, viewModel.GlobalRoleHolderViewModel.IsDeputyDirector);
            Assert.AreEqual(domainModel.GlobalRoleCheck.IsNationalCoViceChairman, viewModel.GlobalRoleHolderViewModel.IsNationalCoViceChairman);
            Assert.AreEqual(domainModel.GlobalRoleCheck.IsDgims, viewModel.GlobalRoleHolderViewModel.IsDgims);
            Assert.AreEqual(domainModel.GlobalRoleCheck.IsLastiHubPublishingMember, viewModel.GlobalRoleHolderViewModel.IsLastiHubPublishingMember);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> given an invalid <see cref="User"/>, it returns an invalid <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenInvalidUser_BuildsInvalidViewModel()
        {
            _mockGlobalRoleHolderBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetGlobalRoleHolderViewModel(false));
            _mockDocumentOriginatorBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetDocumentOriginatorViewModel(false));
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.IsTrue(viewModel.GlobalRoleHolderViewModel.IsDirector);
            Assert.IsTrue(viewModel.GlobalRoleHolderViewModel.IsDeputyDirector);
            Assert.IsTrue(viewModel.GlobalRoleHolderViewModel.IsNationalCoViceChairman);
            Assert.IsTrue(viewModel.GlobalRoleHolderViewModel.IsDgims);
            Assert.IsTrue(viewModel.GlobalRoleHolderViewModel.IsLastiHubPublishingMember);
            Assert.IsTrue(viewModel.GlobalRoleHolderViewModel.RequiresAction);
            Assert.AreEqual(5, viewModel.GlobalRoleHolderViewModel.ActionsRequired);
            Assert.AreEqual(3, viewModel.DocumentOriginatorViewModel.Documents.Count());
            Assert.AreEqual(3, viewModel.DocumentOriginatorViewModel.ActionsRequired);
            Assert.AreEqual(user.Id, viewModel.UserId);
            Assert.AreEqual(user.Id, viewModel.GlobalRoleHolderViewModel.UserId);
            Assert.AreEqual(user.Id, viewModel.DocumentOriginatorViewModel.UserId);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> given a valid <see cref="User"/>, it returns a valid <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenValidUser_BuildsValidViewModel()
        {
            _mockGlobalRoleHolderBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetGlobalRoleHolderViewModel());
            _mockDocumentOriginatorBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetDocumentOriginatorViewModel());
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.IsFalse(viewModel.GlobalRoleHolderViewModel.IsDirector);
            Assert.IsFalse(viewModel.GlobalRoleHolderViewModel.IsDeputyDirector);
            Assert.IsFalse(viewModel.GlobalRoleHolderViewModel.IsNationalCoViceChairman);
            Assert.IsFalse(viewModel.GlobalRoleHolderViewModel.IsDgims);
            Assert.IsFalse(viewModel.GlobalRoleHolderViewModel.IsLastiHubPublishingMember);
            Assert.IsFalse(viewModel.GlobalRoleHolderViewModel.RequiresAction);
            Assert.AreEqual(0, viewModel.GlobalRoleHolderViewModel.ActionsRequired);
            Assert.AreEqual(0, viewModel.DocumentOriginatorViewModel.Documents.Count());
            Assert.AreEqual(0, viewModel.DocumentOriginatorViewModel.ActionsRequired);
            Assert.AreEqual(user.Id, viewModel.UserId);
            Assert.AreEqual(user.Id, viewModel.GlobalRoleHolderViewModel.UserId);
            Assert.AreEqual(user.Id, viewModel.DocumentOriginatorViewModel.UserId);
        }

        /// <summary>
        /// Method for instantiating and returning the <see cref="DeleteUserChecksViewModelBuilder"/>.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserChecksViewModelBuilder"/>.</returns>
        private DeleteUserChecksViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserChecksViewModelBuilder(
                _mockGlobalRoleHolderBuilder.Object,
                _mockDocumentOriginatorBuilder.Object,
                _mockHeadOfBranchModelBuilder.Object,
                _mockLastGroupManagerModelBuilder.Object,
                _mockLastHeadOfDelegationModelBuilder.Object,
                _mockCalendarEventsModelBuilder.Object,
                _mockMeetingAttendeeModelBuilder.Object);
        }
    }
}
