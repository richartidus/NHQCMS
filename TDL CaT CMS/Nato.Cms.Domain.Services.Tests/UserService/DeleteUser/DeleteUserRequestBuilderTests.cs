using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserRequestBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserRequestBuilderTests
    {
        /// <summary>
        /// The <see cref="DeleteUserRequestBuilder"/> to test.
        /// </summary>
        private DeleteUserRequestBuilder _builderToTest;

        /// <summary>
        /// A mock <see cref="IDeleteUserGlobalRoleRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserGlobalRoleRequestBuilder> _mockGlobalRoleBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserDocumentOriginatorRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserDocumentOriginatorRequestBuilder> _mockDocumentOriginatorBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserHeadOfBranchRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserHeadOfBranchRequestBuilder> _mockHeadOfBranchBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserLastGroupManagerRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserLastGroupManagerRequestBuilder> _mockLastGroupManagerBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserLastHeadOfDelegationRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserLastHeadOfDelegationRequestBuilder> _mockLastHeadOfDelegationBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserMeetingAttendeeRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserMeetingAttendeeRequestBuilder> _mockMeetingAttendeeRequestBuilder;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockGlobalRoleBuilder = new Mock<IDeleteUserGlobalRoleRequestBuilder>();
            _mockDocumentOriginatorBuilder = new Mock<IDeleteUserDocumentOriginatorRequestBuilder>();
            _mockHeadOfBranchBuilder = new Mock<IDeleteUserHeadOfBranchRequestBuilder>();
            _mockLastGroupManagerBuilder = new Mock<IDeleteUserLastGroupManagerRequestBuilder>();
            _mockLastHeadOfDelegationBuilder = new Mock<IDeleteUserLastHeadOfDelegationRequestBuilder>();
            _mockMeetingAttendeeRequestBuilder = new Mock<IDeleteUserMeetingAttendeeRequestBuilder>();
            _mockGlobalRoleBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockGlobalRoleBuilder.Object);
            _mockGlobalRoleBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetGlobalRoleRequest());
            _mockDocumentOriginatorBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockDocumentOriginatorBuilder.Object);
            _mockDocumentOriginatorBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetDocumentOriginatorRequest());
            _mockHeadOfBranchBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockHeadOfBranchBuilder.Object);
            _mockHeadOfBranchBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetHeadOfBranchRequest());
            _mockLastGroupManagerBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockLastGroupManagerBuilder.Object);
            _mockLastGroupManagerBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetLastGroupManagerRequest());
            _mockLastHeadOfDelegationBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockLastHeadOfDelegationBuilder.Object);
            _mockLastHeadOfDelegationBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetLastHeadOfDelegationRequest());
            _mockMeetingAttendeeRequestBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockMeetingAttendeeRequestBuilder.Object);
            _mockMeetingAttendeeRequestBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetMeetingAttendeeRequest());

            _builderToTest = new DeleteUserRequestBuilder(_mockGlobalRoleBuilder.Object, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchBuilder.Object, _mockLastGroupManagerBuilder.Object, _mockLastHeadOfDelegationBuilder.Object, _mockMeetingAttendeeRequestBuilder.Object);
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserRequestBuilder"/> and give it a null <see cref="IDeleteUserGlobalRoleRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserGlobalRoleRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserRequestBuilder(null, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchBuilder.Object, _mockLastGroupManagerBuilder.Object, _mockLastHeadOfDelegationBuilder.Object, _mockMeetingAttendeeRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("globalRoleRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserRequestBuilder"/> and give it a null <see cref="IDeleteUserDocumentOriginatorRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserDocumentOriginatorRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserRequestBuilder(_mockGlobalRoleBuilder.Object, null, _mockHeadOfBranchBuilder.Object, _mockLastGroupManagerBuilder.Object, _mockLastHeadOfDelegationBuilder.Object, _mockMeetingAttendeeRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentOriginatorRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="DeleteUserRequestBuilder"/> and give it null <see cref="IDeleteUserHeadOfBranchRequestBuilder"/> it throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserHeadOfBranchRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserRequestBuilder(_mockGlobalRoleBuilder.Object, _mockDocumentOriginatorBuilder.Object, null, _mockLastGroupManagerBuilder.Object, _mockLastHeadOfDelegationBuilder.Object, _mockMeetingAttendeeRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserHeadOfBranchRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="DeleteUserRequestBuilder"/> and give it null <see cref="IDeleteUserLastGroupManagerRequestBuilder"/> it throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserLastGroupManagerRequestBuild_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserRequestBuilder(_mockGlobalRoleBuilder.Object, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchBuilder.Object, null, _mockLastHeadOfDelegationBuilder.Object, _mockMeetingAttendeeRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserLastGroupManagerRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="DeleteUserRequestBuilder"/> and give it null <see cref="IDeleteUserLastHeadOfDelegationRequestBuilder"/> it throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserLastHeadOfDelegationRequestBuild_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserRequestBuilder(_mockGlobalRoleBuilder.Object, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchBuilder.Object,  _mockLastGroupManagerBuilder.Object, null, _mockMeetingAttendeeRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserLastHeadOfDelegationRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="DeleteUserRequestBuilder"/> and give it null <see cref="IDeleteUserMeetingAttendeeRequestBuilder"/> it throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullDeleteUserMeetingAttendeeRequestBuild_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserRequestBuilder(_mockGlobalRoleBuilder.Object, _mockDocumentOriginatorBuilder.Object, _mockHeadOfBranchBuilder.Object, _mockLastGroupManagerBuilder.Object, _mockLastHeadOfDelegationBuilder.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserMeetingAttendeeRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="DeleteUserRequestBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var deleteUserRequest = _builderToTest
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserRequestBuilder.Build"/> and setting the <see cref="User"/>, the <see cref="User"/> gets set.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var deleteUserRequest = _builderToTest
                .SetUser(user)
                .Build();

            Assert.AreEqual(user, deleteUserRequest.User);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserRequestBuilder.Build"/>, the builder also builds the <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_BuildsGlobalRoleCheck()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var deleteUserRequest = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsNotNull(deleteUserRequest.GlobalRoleCheck);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserRequestBuilder.Build"/>, the builder also builds the <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_BuildsDocumentOriginatorCheck()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var deleteUserRequest = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsNotNull(deleteUserRequest.DocumentOriginatorCheck);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserRequestBuilder.Build"/>, the builder also builds the <see cref="DeleteUserHeadOfBranchRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_BuildHeadOfBranchCheck()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var deleteUserRequest = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsNotNull(deleteUserRequest.HeadOfBranchCheck);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserRequestBuilder.Build"/>, the builder also builds the <see cref="DeleteUserLastGroupManagerRequest"/>.
        /// </summary>
        [TestMethod]
        public void Build_BuildLastGroupManagerCheck()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var deleteUserRequest = _builderToTest
                .SetUser(user)
                .Build();

            Assert.IsNotNull(deleteUserRequest.LastGroupManagerCheck);
        }
    }
}
