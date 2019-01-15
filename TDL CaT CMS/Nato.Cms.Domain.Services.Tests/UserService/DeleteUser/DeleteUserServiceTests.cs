using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.UserService.DeleteUser
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserService"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserServiceTests
    {
        /// <summary>
        /// Mock <see cref="UnitOfWork"/> for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Mock <see cref="IImsDocumentService"/> for use in tests.
        /// </summary>
        private Mock<IImsDocumentService> _mockImsDocumentService;

        /// <summary>
        /// Mock <see cref="IAccountService"/> for use in tests.
        /// </summary>
        private Mock<IAccountService> _mockAccountService;

        /// <summary>
        /// Mock <see cref="IMembershipService"/> for use in tests.
        /// </summary>
        private Mock<IMembershipService> _mockMembershipService;

        /// <summary>
        /// Mock <see cref="IUserService"/> for use in tests.
        /// </summary>
        private Mock<IUserService> _mockUserService;

        /// <summary>
        /// Mock <see cref="IDeleteUserRequestValidator"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserRequestValidator> _mockDeleteUserRequestValidator;

        /// <summary>
        /// Mock <see cref="IPermissionChecker"/> for use in tests.
        /// </summary>
        private Mock<IPermissionChecker> _mockPermissionChecker;

        /// <summary>
        /// Mock <see cref="INotificationService"/> for use in tests.
        /// </summary>
        private Mock<INotificationService> _mockNotificationService;

        /// <summary>
        /// Mock <see cref="IDocumentCollaborationService"/> for use in tests.
        /// </summary>
        private Mock<IDocumentCollaborationService> _mockDocumentCollaborationService;

        /// <summary>
        /// Mock <see cref="IMeetingService"/> for use in tests.
        /// </summary>
        private Mock<IMeetingService> _mockMeetingService;

        /// <summary>
        /// Mock <see cref="IMeetingAttendeeService"/> for use in tests.
        /// </summary>
        private Mock<IMeetingAttendeeService> _mockMeetingAttendeeService;

        /// <summary>
        /// Mock <see cref="IDeleteUserGlobalRoleRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserGlobalRoleRequestBuilder> _mockGlobalRoleRequestBuilder;

        /// <summary>
        /// Mock <see cref="IDeleteUserDocumentOriginatorRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserDocumentOriginatorRequestBuilder> _mockDocumentOriginatorRequestBuilder;

        /// <summary>
        /// Mock <see cref="IDeleteUserHeadOfBranchRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserHeadOfBranchRequestBuilder> _mockHeadOfBranchRequestBuilder;

        /// <summary>
        /// Mock <see cref="IDeleteUserLastGroupManagerRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserLastGroupManagerRequestBuilder> _mockLastGroupManagerRequestBuilder;

        /// <summary>
        /// Mock <see cref="IDeleteUserLastHeadOfDelegationRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserLastHeadOfDelegationRequestBuilder> _mockLastHeadOfDelegationRequestBuilder;

        /// <summary>
        /// Mock <see cref="IDeleteUserDocumentCheckedOutRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserDocumentCheckedOutRequestBuilder> _mockDocumentCheckedOutRequestBuilder;

        /// <summary>
        /// Mock <see cref="IDeleteUserMeetingAttendeeRequestBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserMeetingAttendeeRequestBuilder> _mockMeetingAttendeeRequestBuilder;

        /// <summary>
        /// A mock <see cref="IDeleteUserOriginatorOfCollaborationBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserOriginatorOfCollaborationBuilder> _mockOriginatorOfCollaborationRequestBuilder;

        /// <summary>
        /// Mock <see cref="=IGroupService"/> for use in tests.
        /// </summary>
        private Mock<IGroupService> _mockGroupService;

        /// <summary>
        /// Mock <see cref="ICalendarService"/> for use in tests.
        /// </summary>
        private Mock<ICalendarService> _mockCalendarService;

        /// <summary>
        /// Mock <see cref="IArchivedUserDetailsService"/> for use in tests.
        /// </summary>
        private Mock<IArchivedUserDetailsService> _mockArchivedUserDetailsService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockUnitOfWork = new Mock<UnitOfWork>();
            _mockImsDocumentService = new Mock<IImsDocumentService>();
            _mockAccountService = new Mock<IAccountService>();
            _mockMembershipService = new Mock<IMembershipService>();
            _mockUserService = new Mock<IUserService>();
            _mockDeleteUserRequestValidator = new Mock<IDeleteUserRequestValidator>();
            _mockPermissionChecker = new Mock<IPermissionChecker>();
            _mockNotificationService = new Mock<INotificationService>();
            _mockDocumentCollaborationService = new Mock<IDocumentCollaborationService>();
            _mockGroupService = new Mock<IGroupService>();
            _mockCalendarService = new Mock<ICalendarService>();
            _mockMeetingService = new Mock<IMeetingService>();
            _mockMeetingAttendeeService = new Mock<IMeetingAttendeeService>();
            _mockArchivedUserDetailsService = new Mock<IArchivedUserDetailsService>();

            _mockGlobalRoleRequestBuilder = new Mock<IDeleteUserGlobalRoleRequestBuilder>();
            _mockDocumentOriginatorRequestBuilder = new Mock<IDeleteUserDocumentOriginatorRequestBuilder>();
            _mockHeadOfBranchRequestBuilder = new Mock<IDeleteUserHeadOfBranchRequestBuilder>();
            _mockLastGroupManagerRequestBuilder = new Mock<IDeleteUserLastGroupManagerRequestBuilder>();
            _mockLastHeadOfDelegationRequestBuilder = new Mock<IDeleteUserLastHeadOfDelegationRequestBuilder>();
            _mockDocumentCheckedOutRequestBuilder = new Mock<IDeleteUserDocumentCheckedOutRequestBuilder>();
            _mockMeetingAttendeeRequestBuilder = new Mock<IDeleteUserMeetingAttendeeRequestBuilder>();
            _mockOriginatorOfCollaborationRequestBuilder = new Mock<IDeleteUserOriginatorOfCollaborationBuilder>();

            var mockReviewLineRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<DgwmWorkflowReviewLine>, DgwmWorkflowReviewLine>(new List<DgwmWorkflowReviewLine>()
            {
                DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(1),
                DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(2),
                DgwmWorkflowModels.GetValidDgwmWorkflowReviewLine(3)
            });
            _mockUnitOfWork.RegisterMockRepository(mockReviewLineRepo.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    null,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IImsDocumentService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIImsDocumentService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    null,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocumentService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IAccountService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIAccountService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    null,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("accountService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IMembershipService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIMembershipService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    null,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("membershipService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IUserService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIUserService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    null,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("userService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserRequestValidator"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserRequestValidator_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    null,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("deleteUserRequestValidator", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IPermissionChecker"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIPermissionChecker_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    null,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("permissionChecker", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="INotificationService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullINotificationService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    null,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("notificationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDocumentCollaborationService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDocumentCollaborationService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    null,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentCollaborationService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDocumentCollaborationService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIGroupService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    null,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("groupService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="ICalendarService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullICalendarService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    null,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("calendarService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IMeetingService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIMeetingService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    null,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("meetingService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IMeetingAttendeeService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIMeetingAttendeeService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    null,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("meetingAttendeeService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IArchivedUserDetailsService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIArchivedUserDetailsService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    null,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("archivedUserDetailsService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserGlobalRoleRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserGlobalRoleHolderRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    null,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("globalRoleRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserDocumentOriginatorRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserDocumentOriginatorRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    null,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentOriginatorRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserHeadOfBranchRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserHeadOfBranchRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    null,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("headOfBranchRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserLastGroupManagerRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserLastGroupManagerRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    null,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("lastGroupManagerRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserLastHeadOfDelegationRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserLastHeadOfDelegationRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    null,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("lastHeadOfDelegationRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserDocumentCheckedOutRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserDocumentCheckedOutRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    null,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentCheckedOutRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserMeetingAttendeeRequestBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserMeetingAttendeeRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    null,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("meetingAttendeeRequestBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="DeleteUserService"/>, given a null <see cref="IDeleteUserOriginatorOfCollaborationBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullIDeleteUserOriginatorOfCollaborationRequestBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var service = new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("originatorOfCollaborationBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.GetOriginatorUserDocuments(User)"/> given a <see cref="User"/> that is not the <see cref="ImsDocument.OriginatingUser"/> of any <see cref="ImsDocument"/>s, it returns no <see cref="ImsDocument"/>s.
        /// </summary>
        [TestMethod]
        public void GetOriginatorUserDocuments_GivenUserThatIsNotAnOriginator_ReturnsNoDocuments()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var serviceToTest = GetInstantiatedService();
            var documents = serviceToTest.GetOriginatorUserDocuments(user);
            Assert.AreEqual(0, documents.Count());
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.GetOriginatorUserDocuments(User)"/> given a null <see cref="User"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GetOriginatorUserDocuments_GivenNull_ThrowsArgumentNullException()
        {
            var serviceToTest = GetInstantiatedService();
            try
            {
                serviceToTest.GetOriginatorUserDocuments(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.GetUsersForNewDocumentOriginator(ImsDocument, User)"/> given a valid <see cref="ImsDocument"/> and <see cref="User"/>. It returns <see cref="User"/>s to be selected for the new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        [TestMethod]
        public void GetUsersForNewDocumentOriginator_GivenDocumentAndUser_ReturnsUsers()
        {
            var document = DocumentModels.GetValidImsmDocument(1);
            var oldOriginator = UserModels.GetValidUserWithAccount(50);

            var users = new List<User>();
            for (int i = 0; i < 10; i++)
            {
                var user = UserModels.GetValidUserWithAccount(i + 1);
                user.AssociatedBody = document.Originator;
                users.Add(user);
            }

            _mockUserService.Setup(s => s.GetAll(false)).Returns(users.AsQueryable());
            _mockPermissionChecker.Setup(p => p.RoleHasPermission(PermissionRole.GroupManager, It.IsAny<Permission>()))
                .Returns(true);

            var serviceToTest = GetInstantiatedService();
            var usersForNewDocumentOriginator = serviceToTest.GetUsersForNewDocumentOriginator(document, oldOriginator);

            Assert.IsNotNull(usersForNewDocumentOriginator);
            Assert.AreEqual(10, usersForNewDocumentOriginator.Count);
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.GetUsersForNewDocumentOriginator(ImsDocument, User)"/>, given a null <see cref="ImsDocument"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GetUsersForNewDocumentOriginator_GivenNullImsDocument_ThrowsArgumentNullException()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            try
            {
                var serviceToTest = GetInstantiatedService();
                serviceToTest.GetUsersForNewDocumentOriginator(null, user);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocument", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.GetUsersForNewDocumentOriginator(ImsDocument, User)"/>, given a null <see cref="User"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GetUsersForNewDocumentOriginator_GivenNullUser_ThrowsArgumentNullException()
        {
            var document = DocumentModels.GetValidImsmDocument(1);
            try
            {
                var serviceToTest = GetInstantiatedService();
                serviceToTest.GetUsersForNewDocumentOriginator(document, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.AssignNewDocumentOriginatorUser(ImsDocument, User)"/>, given an <see cref="ImsDocument"/> and <see cref="User"/>. It assigns the given <see cref="User"/> to the <see cref="ImsDocument"/> as the new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        [TestMethod]
        public void AssignNewDocumentOriginatorUser_GivenDocumentAndUser_AssignsNewUserToDocument()
        {
            var document = DocumentModels.GetValidImsmDocument(1);
            var newOriginator = UserModels.GetValidUserWithAccount(50);
            newOriginator.AssociatedBody = document.Originator;

            var users = new List<User>();
            users.Add(newOriginator);
            for (int i = 0; i < 10; i++)
            {
                var user = UserModels.GetValidUserWithAccount(i + 1);
                user.AssociatedBody = document.Originator;
                users.Add(user);
            }

            _mockUserService.Setup(s => s.GetAll(false)).Returns(users.AsQueryable());
            _mockPermissionChecker.Setup(p => p.RoleHasPermission(PermissionRole.GroupManager, It.IsAny<Permission>()))
                .Returns(true);

            var serviceToTest = GetInstantiatedService();
            serviceToTest.AssignNewDocumentOriginatorUser(document, newOriginator);

            document.OriginatingUser = newOriginator;

            _mockImsDocumentService.Verify(s => s.Save(document), Times.Once, "Save was not called with the new originator assigned to the document");

            _mockNotificationService.Verify(
                s => s.SendNotification(
                newOriginator,
                document.Group,
                Notification.Categories.Action,
                $"You have been assigned to the document: {document.DocumentNumber}, as the new originator",
                "Documents",
                "Document",
                document.Id),
                Times.Once,
                "Notification was not sent to the new originator");
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.AssignNewDocumentOriginatorUser(ImsDocument, User)"/> given a <see cref="User"/> that is not valid to be the new <see cref="ImsDocument.OriginatingUser"/>, it throws an <see cref="InvalidUserAssignedException"/>.
        /// </summary>
        [TestMethod]
        public void AssignNewDocumentOriginatorUser_GivenUserThatIsNotValid_ThrowsInvalidUserAssignedException()
        {
            var document = DocumentModels.GetValidImsmDocument(1);
            var invalidUser = UserModels.GetValidUserWithAccount(50);

            var users = new List<User>();
            for (int i = 0; i < 10; i++)
            {
                var user = UserModels.GetValidUserWithAccount(i + 1);
                user.AssociatedBody = document.Originator;
                users.Add(user);
            }

            _mockUserService.Setup(s => s.GetAll(false)).Returns(users.AsQueryable());
            _mockPermissionChecker.Setup(p => p.RoleHasPermission(PermissionRole.GroupManager, It.IsAny<Permission>()))
                .Returns(true);

            var serviceToTest = GetInstantiatedService();

            try
            {
                serviceToTest.AssignNewDocumentOriginatorUser(document, invalidUser);
                Assert.Fail($"{nameof(InvalidUserAssignedException)} was not thrown");
            }
            catch (InvalidUserAssignedException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.AssignNewDocumentOriginatorUser(ImsDocument, User)"/> given a null <see cref="ImsDocument"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AssignNewDocumentOriginatorUser_GivenNullDocument_ThrowsArgumentNullException()
        {
            var serviceToTest = GetInstantiatedService();
            var user = UserModels.GetValidUserWithAccount();
            try
            {
                serviceToTest.AssignNewDocumentOriginatorUser(null, user);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("imsDocument", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.AssignNewDocumentOriginatorUser(ImsDocument, User)"/> given a null <see cref="User"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AssignNewDocumentOriginatorUser_GivenNullUser_ThrowsArgumentNullException()
        {
            var serviceToTest = GetInstantiatedService();
            var document = DocumentModels.GetValidImsmDocument();
            try
            {
                serviceToTest.AssignNewDocumentOriginatorUser(document, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the <see cref="DeleteUserService.AssignNewGroupManagerUser(Group, User, User)"/> given null <see cref="Group"/>, it thrown an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void AssignNewGroupManager_GivenNullGroup_ThrowsArgumentNullException()
        {
            var serviceToTest = GetInstantiatedService();
            try
            {
                var newUser = UserModels.GetValidUser(1);
                var oldUser = UserModels.GetValidUser(2);
                serviceToTest.AssignNewGroupManagerUser(null, oldUser, newUser);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("group", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling the <see cref="DeleteUserService.AssignNewGroupManagerUser(Group, User, User)"/>, given correct parameters, it reassigns group manager role to new user.
        /// </summary>
        [TestMethod]
        public void AssignNewGroupManager_GivenCorrectParameters_AssignsNewGroupManager()
        {
            var serviceToTest = GetInstantiatedService();
            var oldUser = UserModels.GetValidUserWithAccount(10);
            var newUser = UserModels.GetValidUser(11);
            var group = new Group("test group");
            var account = AccountModels.CreateUserAccountLinkedToGroup(group, AccountRole.GroupManager, oldUser.Id);

            serviceToTest.AssignNewGroupManagerUser(group, oldUser, newUser);
            _mockAccountService.Verify(s => s.Delete(account), Times.Once, "Delete was not called with the old account");
            _mockAccountService.Verify(s => s.Save(It.IsAny<Account>()), Times.Once, "Save was not called with the new account");
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.DeleteUser(User)"/> given a <see cref="User"/>, it deletes the <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void DeleteUser_GivenUser_DeletesUser()
        {
            var serviceToTest = GetInstantiatedService();
            var user = UserModels.GetValidUserWithAccount();

            serviceToTest.DeleteUser(user);

            user.SetArchivedEmail();
            _mockAccountService.Verify(s => s.DeleteAll(user), Times.Once, "The user's accounts were not deleted");
            user.Accounts = new List<Account>();
            _mockUserService.Verify(s => s.Archive(user, true), Times.Once, "The user was not archived.");
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.DeleteUser(User)"/>, it creates an <see cref="ArchivedUserDetails"/> entity for the deleted <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void DeleteUser_GivenUser_CreatesArchivedUserDetails()
        {
            var serviceToTest = GetInstantiatedService();
            var user = UserModels.GetValidUserWithAccount();

            serviceToTest.DeleteUser(user);
            _mockArchivedUserDetailsService.Verify(s => s.StoreArchivedUserDetails(user), Times.Once, "Archived user details entity was not created.");
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserService.DeleteUser(User)"/> given null, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void DeleteUser_GivenNull_ThrowsArgumentNullException()
        {
            var serviceToTest = GetInstantiatedService();
            try
            {
                serviceToTest.DeleteUser(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("userToDelete", ex.ParamName);
            }
        }

        /// <summary>
        /// Instantiates and returns the service to test.
        /// </summary>
        /// <returns>An instantiated service.</returns>
        /// <remarks>Allows the user to setup the mocks which will be used to instantiate the service.</remarks>
        private DeleteUserService GetInstantiatedService()
        {
            return new DeleteUserService(
                    _mockUnitOfWork.Object,
                    _mockImsDocumentService.Object,
                    _mockAccountService.Object,
                    _mockMembershipService.Object,
                    _mockUserService.Object,
                    _mockDeleteUserRequestValidator.Object,
                    _mockPermissionChecker.Object,
                    _mockNotificationService.Object,
                    _mockDocumentCollaborationService.Object,
                    _mockGroupService.Object,
                    _mockCalendarService.Object,
                    _mockMeetingService.Object,
                    _mockMeetingAttendeeService.Object,
                    _mockArchivedUserDetailsService.Object,
                    _mockGlobalRoleRequestBuilder.Object,
                    _mockDocumentOriginatorRequestBuilder.Object,
                    _mockHeadOfBranchRequestBuilder.Object,
                    _mockLastGroupManagerRequestBuilder.Object,
                    _mockLastHeadOfDelegationRequestBuilder.Object,
                    _mockDocumentCheckedOutRequestBuilder.Object,
                    _mockMeetingAttendeeRequestBuilder.Object,
                    _mockOriginatorOfCollaborationRequestBuilder.Object);
        }
    }
}