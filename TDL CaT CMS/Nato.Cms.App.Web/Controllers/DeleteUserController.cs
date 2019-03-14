using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for deleting a <see cref="User"/>.
    /// </summary>
    [RequireSuperUser]
    public class DeleteUserController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Service for interaction with <see cref="Group"/> entities.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> to a <see cref="Nhqc3sGlobalRole"/>.
        /// </summary>
        private readonly IAssignNewGlobalRoleHolderViewModelBuilder _assignNewGlobalRoleUserViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> as the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        private readonly IAssignNewDocumentOriginatorViewModelBuilder _assignNewDocumentOriginatorUserViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> as the <see cref="Branch.BranchHead"/>.
        /// </summary>
        private readonly IAssignNewHeadOfBranchViewModelBuilder _assignNewHeadOfBranchViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign new <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        private readonly IAssignNewGroupManagerViewModelBuilder _assignNewGroupManagerViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign new <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        private readonly IAssignNewHeadOfDelegationViewModelBuilder _assignNewHeadOfDelegationViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        private readonly IAssignNewCollaborationOriginatorViewModelBuilder _assignNewCollaborationOriginatorViewModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="Nhqc3sGlobalRole"/> entities.
        /// </summary>
        private readonly INhqc3sGlobalRoleService _nhqc3sGlobalRoleService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Service for deleting a <see cref="User"/>.
        /// </summary>
        private readonly IDeleteUserService _deleteUserService;

        /// <summary>
        /// Service for interaction with <see cref="Branch"/> entities.
        /// </summary>
        private readonly IBranchService _branchService;

        /// <summary>
        /// Service for interaction with <see cref="Document.Revisions"/> in the sharepoint.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service for interaction with <see cref="Document"/> entities.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// Service for interaction with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
        /// </summary>
        private readonly IDeleteUserGlobalRoleHolderViewModelBuilder _globalRoleHolderViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.
        /// </summary>
        private readonly IDeleteUserDocumentOriginatorViewModelBuilder _documentOriginatorViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserHeadOfBranchViewModel"/>.
        /// </summary>
        private readonly IDeleteUserHeadOfBranchViewModelBuilder _headOfBranchViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastGroupManagerViewModel"/>.
        /// </summary>
        private readonly IDeleteUserLastGroupManagerViewModelBuilder _lastGroupManagerViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.
        /// </summary>
        private readonly IDeleteUserLastHeadOfDelegationViewModelBuilder _lastHeadOfDelegationViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentCheckedOutViewModel"/>.
        /// </summary>
        private readonly IDeleteUserDocumentCheckedOutViewModelBuilder _documentCheckedOutViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        private readonly IDeleteUserMeetingAttendeeViewModelBuilder _meetingAttendeeViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentReviewerViewModel"/>.
        /// </summary>
        private readonly IDeleteUserDocumentReviewerViewModelBuilder _documentReviewerViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        private readonly IDeleteUserChecksViewModelBuilder _deleteUserChecksViewModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="DgwmWorkflow"/> entities.
        /// </summary>
        private readonly IDgwmWorkflowService _workflowService;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserCollaborationOriginatorViewModel"/>.
        /// </summary>
        private readonly IDeleteUserCollaborationOriginatorViewModelBuilder _collaborationOriginatorViewModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        /// <param name="groupService">Service for interaction with <see cref="Group"/> entities.</param>
        /// <param name="nhqc3sGlobalRoleService">Service for interaction with <see cref="Nhqc3sGlobalRole"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="assignNewGlobalRoleHolderViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="Nhqc3sGlobalRole"/>.</param>
        /// <param name="assignNewDocumentOriginatorViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="ImsDocument.OriginatingUser"/>.</param>
        /// <param name="assignNewHeadOfBranchViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="Branch.BranchHead"/>.</param>
        /// <param name="assignNewGroupManagerViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="AccountRole.GroupManager"/>.</param>
        /// <param name="assignNewHeadOfDelegationViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="AccountRole.HeadOfDelegation"/>.</param>
        /// <param name="assignNewCollaborationOriginatorViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new <see cref="DocumentCollaboration.OriginatorUser"/>.</param>
        /// <param name="branchService">Service for interaction with <see cref="Branch"/> entitites.</param>
        /// <param name="deleteUserService">Service for deleting a <see cref="User"/>.</param>
        /// <param name="documentRevisionService">Service for interaction with <see cref="Document.Revisions"/> in the sharepoint.</param>
        /// <param name="documentService">Service for interaction with <see cref="Document"/> entities.</param>
        /// <param name="documentCollaborationService">Service for interaction with <see cref="DocumentCollaboration"/> entities.</param>
        /// <param name="globalRoleHolderViewModelBuilder">Builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.</param>
        /// <param name="documentOriginatorViewModelBuilder">Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.</param>
        /// <param name="headOfBranchViewModelBuilder">Builder for building a <see cref="DeleteUserHeadOfBranchViewModel"/>.</param>
        /// <param name="lastGroupManagerViewModelBuilder">Builder for building a <see cref="DeleteUserLastGroupManagerViewModel"/>.</param>
        /// <param name="lastHeadOfDelegationViewModelBuilder">Builder for building a <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.</param>
        /// <param name="documentCheckedOutViewModelBuilder">Builder for building a <see cref="DeleteUserDocumentCheckedOutViewModel"/>.</param>
        /// <param name="meetingAttendeeViewModelBuilder">Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.</param>
        /// <param name="documentReviewerViewModelBuilder">Builder for building a <see cref="DeleteUserDocumentReviewerViewModel"/>.</param>
        /// <param name="deleteUserChecksViewModelBuilder">Builder for building a <see cref="DeleteUserChecksViewModel"/>.</param>
        /// <param name="workflowService">Service for interaction with <see cref="DgwmWorkflow"/> entities.</param>
        /// <param name="collaborationOriginatorViewModelBuilder">Builder for building a <see cref="DeleteUserCollaborationOriginatorViewModel"/>.</param>
        public DeleteUserController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUserService userService,
            IGroupService groupService,
            INhqc3sGlobalRoleService nhqc3sGlobalRoleService,
            IImsDocumentService imsDocumentService,
            IAssignNewGlobalRoleHolderViewModelBuilder assignNewGlobalRoleHolderViewModelBuilder,
            IAssignNewDocumentOriginatorViewModelBuilder assignNewDocumentOriginatorViewModelBuilder,
            IAssignNewHeadOfBranchViewModelBuilder assignNewHeadOfBranchViewModelBuilder,
            IAssignNewGroupManagerViewModelBuilder assignNewGroupManagerViewModelBuilder,
            IAssignNewHeadOfDelegationViewModelBuilder assignNewHeadOfDelegationViewModelBuilder,
            IAssignNewCollaborationOriginatorViewModelBuilder assignNewCollaborationOriginatorViewModelBuilder,
            IBranchService branchService,
            IDeleteUserService deleteUserService,
            IDocumentRevisionService documentRevisionService,
            IDocumentService documentService,
            IDocumentCollaborationService documentCollaborationService,
            IDeleteUserGlobalRoleHolderViewModelBuilder globalRoleHolderViewModelBuilder,
            IDeleteUserDocumentOriginatorViewModelBuilder documentOriginatorViewModelBuilder,
            IDeleteUserHeadOfBranchViewModelBuilder headOfBranchViewModelBuilder,
            IDeleteUserLastGroupManagerViewModelBuilder lastGroupManagerViewModelBuilder,
            IDeleteUserLastHeadOfDelegationViewModelBuilder lastHeadOfDelegationViewModelBuilder,
            IDeleteUserDocumentCheckedOutViewModelBuilder documentCheckedOutViewModelBuilder,
            IDeleteUserMeetingAttendeeViewModelBuilder meetingAttendeeViewModelBuilder,
            IDeleteUserDocumentReviewerViewModelBuilder documentReviewerViewModelBuilder,
            IDeleteUserChecksViewModelBuilder deleteUserChecksViewModelBuilder,
            IDgwmWorkflowService workflowService,
            IDeleteUserCollaborationOriginatorViewModelBuilder collaborationOriginatorViewModelBuilder)
            : base(logger, unitOfWork)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(groupService), "Cannot be null");
            _nhqc3sGlobalRoleService = nhqc3sGlobalRoleService
                ?? throw new ArgumentNullException(nameof(nhqc3sGlobalRoleService), "Cannot be null");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
            _assignNewGlobalRoleUserViewModelBuilder = assignNewGlobalRoleHolderViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewGlobalRoleHolderViewModelBuilder), "Cannot be null");
            _assignNewDocumentOriginatorUserViewModelBuilder = assignNewDocumentOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewDocumentOriginatorViewModelBuilder), "Cannot be null");
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
            _assignNewHeadOfDelegationViewModelBuilder = assignNewHeadOfDelegationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewHeadOfDelegationViewModelBuilder), "Cannot be null");
            _branchService = branchService
                ?? throw new ArgumentNullException(nameof(branchService), "Cannot be null");
            _assignNewHeadOfBranchViewModelBuilder = assignNewHeadOfBranchViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewHeadOfBranchViewModelBuilder), "Cannot be null");
            _assignNewGroupManagerViewModelBuilder = assignNewGroupManagerViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewGroupManagerViewModelBuilder), "Cannot be null");
            _assignNewCollaborationOriginatorViewModelBuilder = assignNewCollaborationOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewCollaborationOriginatorViewModelBuilder), "Cannot be null");
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException(nameof(documentRevisionService), "Cannot be null");
            _documentService = documentService
                ?? throw new ArgumentNullException(nameof(documentService), "Cannot be null");
            _collaborationService = documentCollaborationService
                ?? throw new ArgumentNullException(nameof(documentCollaborationService), "Cannot be null");
            _globalRoleHolderViewModelBuilder = globalRoleHolderViewModelBuilder
                ?? throw new ArgumentNullException(nameof(globalRoleHolderViewModelBuilder), "Cannot be null");
            _documentOriginatorViewModelBuilder = documentOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentOriginatorViewModelBuilder), "Cannot be null");
            _headOfBranchViewModelBuilder = headOfBranchViewModelBuilder
                ?? throw new ArgumentNullException(nameof(headOfBranchViewModelBuilder), "Cannot be null");
            _lastGroupManagerViewModelBuilder = lastGroupManagerViewModelBuilder
                ?? throw new ArgumentNullException(nameof(lastGroupManagerViewModelBuilder), "Cannot be null");
            _lastHeadOfDelegationViewModelBuilder = lastHeadOfDelegationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(lastHeadOfDelegationViewModelBuilder), "Cannot be null");
            _documentCheckedOutViewModelBuilder = documentCheckedOutViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentCheckedOutViewModelBuilder), "Cannot be null");
            _meetingAttendeeViewModelBuilder = meetingAttendeeViewModelBuilder
                ?? throw new ArgumentNullException(nameof(meetingAttendeeViewModelBuilder), "Cannot be null");
            _documentReviewerViewModelBuilder = documentReviewerViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentReviewerViewModelBuilder), "Cannot be null");
            _deleteUserChecksViewModelBuilder = deleteUserChecksViewModelBuilder
                ?? throw new ArgumentNullException(nameof(deleteUserChecksViewModelBuilder), "Cannot be null");
            _workflowService = workflowService
                ?? throw new ArgumentNullException(nameof(workflowService), "Cannot be null");
            _collaborationOriginatorViewModelBuilder = collaborationOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(collaborationOriginatorViewModelBuilder), "Cannot be null");
        }

        /// <summary>
        /// Method for getting the _DeleteUserChecksModal.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult DeleteUserChecks(int userId)
        {
            var userToDelete = _userService.Get(userId);
            var meetingAttendeeDomainModel = _deleteUserService.GetMeetingAttendeeRequest(userToDelete);
            var documentReviewerDomainModel = _deleteUserService.GetDocumentReviewerRequest(userToDelete);
            documentReviewerDomainModel.ReviewLines = documentReviewerDomainModel
                .ReviewLines
                .Exclude(DgwmWorkflowReviewLineState.Reviewing)
                .Exclude(DgwmReviewerType.Originator)
                .ExcludeGlobalRoleReviewers();
            var viewModel = _deleteUserChecksViewModelBuilder
                .SetUser(userToDelete)
                .SetMeetingAttendeeDomainModel(meetingAttendeeDomainModel)
                .SetDocumentReviewerDomainModel(documentReviewerDomainModel)
                .Build();

            return PartialView("~/Views/User/_DeleteUserChecksModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the _GlobalRoleHolderPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public async Task<ActionResult> GetGlobalRolePanel(int userId)
        {
            await Task.Delay(100);
            var returnResult = default(ActionResult);
            while (Response.IsClientConnected)
            {
                var user = _userService.Get(userId);
                var domainModel = _deleteUserService.GetGlobalRoleRequest(user);
                var viewModel = _globalRoleHolderViewModelBuilder
                    .SetUser(user)
                    .SetDomainModel(domainModel)
                    .Build();
                returnResult = PartialView("~/Views/User/DeleteUserChecks/_GlobalRolePanel.cshtml", viewModel);
                break;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _DocumentOriginatorPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public async Task<ActionResult> GetDocumentOriginatorPanel(int userId)
        {
            await Task.Delay(100);
            var returnResult = default(ActionResult);
            while (Response.IsClientConnected)
            {
                var user = _userService.Get(userId);
                var domainModel = _deleteUserService.GetDocumentOriginatorRequest(user);
                var viewModel = _documentOriginatorViewModelBuilder
                    .SetUser(user)
                    .SetDomainModel(domainModel)
                    .Build();
                returnResult = PartialView("~/Views/User/DeleteUserChecks/_DocumentOriginatorPanel.cshtml", viewModel);
                break;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _HeadOfBranchPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public async Task<ActionResult> GetHeadOfBranchPanel(int userId)
        {
            await Task.Delay(100);
            var returnResult = default(ActionResult);
            while (Response.IsClientConnected)
            {
                var user = _userService.Get(userId);
                var domainModel = _deleteUserService.GetHeadOfBranchRequest(user);
                var viewModel = _headOfBranchViewModelBuilder
                    .SetUser(user)
                    .SetDomainModel(domainModel)
                    .Build();
                returnResult = PartialView("~/Views/User/DeleteUserChecks/_HeadOfBranchPanel.cshtml", viewModel);
                break;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _LastGroupManagerPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public async Task<ActionResult> GetLastGroupManagerPanel(int userId)
        {
            await Task.Delay(100);
            var returnResult = default(ActionResult);
            while (Response.IsClientConnected)
            {
                var user = _userService.Get(userId);
                var domainModel = _deleteUserService.GetLastGroupManagerRequest(user);
                var viewModel = _lastGroupManagerViewModelBuilder
                    .SetUser(user)
                    .SetDomainModel(domainModel)
                    .Build();
                returnResult = PartialView("~/Views/user/DeleteUserChecks/_LastGroupManagerPanel.cshtml", viewModel);
                break;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _LastHeadOfDelegationPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public async Task<ActionResult> GetLastHeadOfDelegationPanel(int userId)
        {
            await Task.Delay(100);
            var returnResult = default(ActionResult);
            while (Response.IsClientConnected)
            {
                var user = _userService.Get(userId);
                var domainModel = _deleteUserService.GetLastHeadOfDelegationRequest(user);
                var viewModel = _lastHeadOfDelegationViewModelBuilder
                    .SetUser(user)
                    .SetDomainModel(domainModel)
                    .Build();
                returnResult = PartialView("~/Views/user/DeleteUserChecks/_LastHeadOfDelegationPanel.cshtml", viewModel);
                break;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _DocumentCheckedOutPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public async Task<ActionResult> GetDocumentCheckedOutPanel(int userId)
        {
            await Task.Delay(2000);
            var returnResult = default(ActionResult);
            while (Response.IsClientConnected)
            {
                var user = _userService.Get(userId);
                var domainModel = _deleteUserService.GetDocumentCheckedOutRequest(user);
                var viewModel = _documentCheckedOutViewModelBuilder
                    .SetUser(user)
                    .SetDomainModel(domainModel)
                    .Build();
                returnResult = PartialView("~/Views/User/DeleteUserChecks/_DocumentCheckedOutPanel.cshtml", viewModel);
                break;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _CurrentReviewerPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public async Task<ActionResult> GetCurrentReviewerPanel(int userId)
        {
            await Task.Delay(100);
            var returnResult = default(ActionResult);
            while (Response.IsClientConnected)
            {
                var user = _userService.Get(userId);
                var domainModel = _deleteUserService.GetDocumentReviewerRequest(user);
                domainModel.ReviewLines = domainModel.ReviewLines.Only(DgwmWorkflowReviewLineState.Reviewing);
                var viewModel = _documentReviewerViewModelBuilder
                    .SetDomainModel(domainModel)
                    .Build();
                returnResult = PartialView("~/Views/User/DeleteUserChecks/_CurrentReviewerPanel.cshtml", viewModel);
                break;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _CollaborationOriginatorPanel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The panel contents.</returns>
        [HttpGet]
        public async Task<ActionResult> GetCollaborationOriginatorPanel(int userId)
        {
            await Task.Delay(100);
            var returnResult = default(ActionResult);
            while (Response.IsClientConnected)
            {
                var user = _userService.Get(userId);
                var domainModel = _deleteUserService.GetCollaborationOriginatorRequest(user);
                var viewModel = _collaborationOriginatorViewModelBuilder
                    .SetUser(user)
                    .SetDomainModel(domainModel)
                    .Build();
                returnResult = PartialView("~/Views/User/DeleteUserChecks/_CollaborationOriginatorPanel.cshtml", viewModel);
                break;
            }
            return returnResult;
        }

        /// <summary>
        /// Gets the confirm delete modal for deleting a <see cref="User"/>.
        /// Method for getting the _ForceDiscardModal to force a discard on a checked out <see cref="Document"/>.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="Document"/> that is having their check out discarded.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult ForceDiscardCheckOut(int documentId)
        {
            var returnResult = default(ActionResult);
            var document = UnitOfWork.GetRepository<Document>().Get(documentId);
            if (_documentRevisionService.DraftCheckedOut(document.GetLatestCreatedRevision()))
            {
                var viewModel = new DeleteUserDocumentCheckedOutItemViewModel(document)
                {
                    CheckedOutUserId = _documentRevisionService.DraftCheckedOutTo(document.GetLatestCreatedRevision()).Id
                };
                returnResult = PartialView("~/Views/User/DeleteUserChecks/_ForceDiscardModal.cshtml", viewModel);
            }
            else
            {
                Response.StatusCode = 400;
                returnResult = GetErrorAlertView("This document is not checked out");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _ForceDiscardAllModal to force a discard on a checked out <see cref="Document"/>.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> that has <see cref="ImsDocument"/>(s) checked out to them.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult ForceDiscardAllCheckedOut(int userId)
        {
            return PartialView("~/Views/User/DeleteUserChecks/_ForceDiscardAllModal.cshtml", userId);
        }

        /// <summary>
        /// Method for forcing a discard on a checked out <see cref="Document"/>.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="Document"/> to discard the check out for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> that the <see cref="Document"/> is checked out.</param>
        /// <returns>The _DeleteUserChecksModal.</returns>
        [HttpGet]
        public ActionResult ForceCheckOutDocument(int documentId, int userId)
        {
            var returnResult = default(ActionResult);
            var document = _documentService.Get(documentId);
            if (_documentRevisionService.DraftCheckedOut(document.GetLatestCreatedRevision()))
            {
                _documentRevisionService.DraftCheckOutForceDiscard(document.GetLatestCreatedRevision());
                var userToDelete = _userService.Get(userId);
                returnResult = DeleteUserChecks(userId);
            }
            else
            {
                returnResult = GetErrorAlertView("Document is not checked out");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for forcing a discard on a checked out <see cref="Document"/>.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> that the <see cref="Document"/> is checked out.</param>
        /// <returns>The _DeleteUserChecksModal.</returns>
        [HttpGet]
        public ActionResult ForceCheckOutAllDocuments(int userId)
        {
            var returnResult = default(ActionResult);
            var user = _userService.Get(userId);
            var documentCheckedOutRequest = _deleteUserService.GetDocumentCheckedOutRequest(user);
            foreach (var document in documentCheckedOutRequest.CheckedOutDocuments)
            {
                _documentRevisionService.DraftCheckOutForceDiscard(document.GetLatestCreatedRevision());
            }

            returnResult = DeleteUserChecks(userId);
            return returnResult;
        }

        /// <summary>
        /// Gets the _ConfirmDeleteUserModal for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult ConfirmDeleteUser(int userId)
        {
            var userToDelete = _userService.Get(userId);
            var viewModel = new DeleteUserViewModel(userToDelete);

            return PartialView("~/Views/User/_ConfirmDeleteUserModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="DeleteUserViewModel"/> to get the <see cref="User"/> details from.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult DeleteUser(DeleteUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            viewModel.EnsureNotNull(nameof(viewModel));
            if (ModelState.IsValid)
            {
                var userToDelete = _userService.Get(viewModel.UserId.Value);
                if (userToDelete != GetCurrentUser() &&
                    _deleteUserService.CanUserBeDeleted(userToDelete))
                {
                    RemoveAllDocumentReviewerLines(userToDelete);
                    _deleteUserService.DeleteUser(userToDelete);
                    ProvideFeedback(MessageType.Success, "Successfully deleted user");
                }
                else if (_deleteUserService.CanUserBeDeleted(userToDelete) == false)
                {
                    Response.StatusCode = 400;
                    returnResult = GetErrorAlertView("User cannot be deleted until all actions have been resolved");
                }
                else if (userToDelete.Id == GetCurrentUser().Id)
                {
                    Response.StatusCode = 400;
                    returnResult = GetErrorAlertView("Unable to delete own user");
                }
                else
                {
                    Response.StatusCode = 400;
                    returnResult = GetErrorAlertView("Unable to delete user");
                }
            }
            else
            {
                Response.StatusCode = 400;
                returnResult = GetErrorAlertView($"Unable to delete {viewModel.UserName}.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the remove dgwm reviewer modal.
        /// </summary>
        /// <param name="reviewLineId">The Id of the <see cref="DgwmWorkflowReviewLine"/> to remove.</param>
        /// <returns>The remove reviewer modal.</returns>
        [HttpGet]
        public ActionResult RemoveDgwmReviewerModal(int reviewLineId)
        {
            var reviewLine = _workflowService.GetReviewLine(reviewLineId);
            return PartialView("~/Views/User/DeleteUserChecks/_RemoveDgwmReviewer.cshtml", new DeleteUserDocumentReviewerItemViewModel(reviewLine));
        }

        /// <summary>
        /// Method for removing a <see cref="DgwmWorkflowReviewLine"/> from a <see cref="DgwmWorkflow"/>.
        /// </summary>
        /// <param name="reviewLineId">The Id of the <see cref="DgwmWorkflowReviewLine"/> to remove from the <see cref="DgwmWorkflow"/>.</param>
        /// <returns>Action result.</returns>
        [HttpGet]
        public ActionResult RemoveDgwmReviewer(int reviewLineId)
        {
            var returnResult = default(ActionResult);
            var reviewLine = _workflowService.GetReviewLine(reviewLineId);
            var userToDelete = reviewLine.Reviewer;
            _workflowService.RemoveReviewLineFromWorkflow(reviewLine);
            returnResult = DeleteUserChecks(userToDelete.Id);

            return returnResult;
        }

        /// <summary>
        /// Method for getting the remove all dgwm reviewer modal.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The remove all dgwm reviewers modal.</returns>
        [HttpGet]
        public ActionResult RemoveAllDgwmReviewLinesModal(int userId)
        {
            return PartialView("~/Views/User/DeleteUserChecks/_RemoveAllDgwmReviewer.cshtml", userId);
        }

        /// <summary>
        /// Method for removing all the <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="User"/> being deleted is the <see cref="DgwmWorkflowReviewLine.Reviewer"/>, this excludes <see cref="DgwmWorkflowReviewLineState.Reviewing"/> lines.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>Action result.</returns>
        [HttpGet]
        public ActionResult RemoveAllDgwmReviewLines(int userId)
        {
            var returnResult = default(ActionResult);
            var userToDelete = _userService.Get(userId);
            RemoveAllCurrentReviewerLines(userToDelete);
            returnResult = DeleteUserChecks(userId);

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _AssignNewGlobalRoleHolderPanel to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <param name="context">The context in which to reassign the <see cref="Nhqc3sGlobalRole"/> holder.</param>
        /// <returns>Modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewGlobalRoleUser(int userId, AssignNewUserContext context)
        {
            if (context.IsNewGlobalRole() == false)
            {
                throw new InvalidOperationException("The context must be a type of New Nhqc3sGlobalRole");
            }

            var user = _userService.Get(userId);
            var viewModel = _assignNewGlobalRoleUserViewModelBuilder
                .SetUserBeingDeleted(user)
                .SetBuildContext(context)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewGlobalRoleHolderModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> to a <see cref="Nhqc3sGlobalRole"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewGlobalRoleUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            viewModel.EnsureNotNull(nameof(viewModel));
            var userToAssign = _userService.Get(viewModel.NewUser.Id);

            if (ModelState.IsValid)
            {
                if (viewModel.Context.Value.IsNewGlobalRole() &&
                    userToAssign.IsNatoSupportStaff())
                {
                    _nhqc3sGlobalRoleService.AssignNewGlobalRole(userToAssign, viewModel.Context.Value.ToGlobalRole());
                    returnResult = DeleteUserChecks(viewModel.UserId.Value);
                }
                else
                {
                    returnResult = GetErrorAlertView("New user must be an NHQC3S user");
                }

            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting _AssignNewHeadOfBranchModal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="branchId">The Id of the <see cref="Branch"/> to assign a new <see cref="Branch.BranchHead"/> for.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewBranchHeadUser(int branchId)
        {
            var branch = _branchService.Get(branchId, true);
            var viewModel = _assignNewHeadOfBranchViewModelBuilder
                .SetUserBeingDeleted(branch.BranchHead)
                .SetBranch(branch)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewHeadOfBranchModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> as a new <see cref="Branch.BranchHead"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewHeadOfBranchUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            viewModel.EnsureNotNull(nameof(viewModel));
            var userToAssign = _userService.Get(viewModel.NewUser.Id);
            var branch = _branchService.Get(viewModel.ContextId);
            if (ModelState.IsValid)
            {
                branch.BranchHead = userToAssign;
                _branchService.Save(branch);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting _AssignNewGroupManagerModal to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> to assign a new <see cref="AccountRole.GroupManager"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewGroupManagerUser(int groupId, int userId)
        {
            var group = _groupService.Get(groupId, true);
            var user = _userService.Get(userId, false);
            var viewModel = _assignNewGroupManagerViewModelBuilder
                .SetUserBeingDeleted(user)
                .SetGroup(group)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewGroupManagerModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> as a new <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewGroupManagerUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            viewModel.EnsureNotNull(nameof(viewModel));
            if (ModelState.IsValid)
            {
                var oldManagerUser = _userService.Get(viewModel.UserId.Value);
                var newManagerUser = _userService.Get(viewModel.NewUser.Id);
                var group = _groupService.Get(viewModel.ContextId, true);
                _deleteUserService.AssignNewGroupManagerUser(group, oldManagerUser, newManagerUser);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting _AssignNewHeadOfDelegationModal to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="groupId">The Id of the <see cref="Group"/> to assign a new <see cref="AccountRole.HeadOfDelegation"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewHeadOfDelegationUser(int groupId, int userId)
        {
            var group = _groupService.Get(groupId, true);
            var user = _userService.Get(userId);
            var viewModel = _assignNewHeadOfDelegationViewModelBuilder
                .SetUserBeingDeleted(user)
                .SetGroup(group)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewHeadOfDelegationModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> as a new <see cref="AccountRole.HeadOfDelegation"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewHeadOfDelegationUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            viewModel.EnsureNotNull(nameof(viewModel));
            if (ModelState.IsValid)
            {
                var oldHeadOfDelegationUser = _userService.Get(viewModel.UserId.Value);
                var newHeadOfDelegationUser = _userService.Get(viewModel.NewUser.Id);
                var group = _groupService.Get(viewModel.ContextId, true);
                _deleteUserService.AssignNewHeadOfDelegationUser(group, oldHeadOfDelegationUser, newHeadOfDelegationUser);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _AssignNewDocumentOriginatorModal to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to assign a new <see cref="ImsDocument.OriginatingUser"/> for.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewDocumentOriginatorUser(int documentId)
        {
            var document = _imsDocumentService.Get(documentId);
            var viewModel = _assignNewDocumentOriginatorUserViewModelBuilder
                .SetUserBeingDeleted(document.OriginatingUser)
                .SetDocument(document)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewDocumentOriginatorModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the new <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewDocumentOriginatorUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            viewModel.EnsureNotNull(nameof(viewModel));
            var userToAssign = _userService.Get(viewModel.NewUser.Id);
            var document = _imsDocumentService.Get(viewModel.ContextId);

            if (ModelState.IsValid)
            {
                _deleteUserService.AssignNewDocumentOriginatorUser(document, userToAssign);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the _AssignNewCollaborationOriginatorModal to assign a new <see cref="User"/>.
        /// </summary>
        /// <param name="collaborationId">The Id of the <see cref="DocumentCollaboration"/> to assign a new <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        /// <param name="userId">The Id of the <see cref="User"/> who is current <see cref="DocumentCollaboration.OriginatorUser"/>.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewCollaborationOriginatorUser(int collaborationId, int userId)
        {
            var user = _userService.Get(userId);
            var collaboration = _collaborationService.Get(collaborationId);
            var viewModel = _assignNewCollaborationOriginatorViewModelBuilder
                .SetUser(user)
                .SetCollaboration(collaboration)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewCollaborationOriginatorModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning new <see cref="DocumentCollaboration.OriginatorUser"/>.
        /// </summary>
        /// <param name="viewModel">The <see cref="AssignNewUserViewModel"/> to get the <see cref="User"/> details from.</param>
        /// <returns>_DeleteUserChecksModal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewCollaborationOriginatorUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            viewModel.EnsureNotNull(nameof(viewModel));
            var userToAssign = _userService.Get(viewModel.NewUser.Id);
            var collaboration = _collaborationService.Get(viewModel.ContextId);

            if (ModelState.IsValid)
            {
                _deleteUserService.AssignNewCollaborationOriginatorUser(collaboration, userToAssign);
                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Searches the <see cref="User"/> table to find <see cref="User"/>(s) that match the search text.
        /// </summary>
        /// <param name="searchText">The search text to find the new <see cref="User"/> to assign.</param>
        /// <returns>The results of the search.</returns>
        [HttpPost]
        public JsonResult SearchForUser(string searchText)
        {
            var eligibleUsers = _userService.SearchUsers(searchText).ToList();

            var newUsers = eligibleUsers
                .ToList()
                .Select(
                    user => new
                    {
                        id = user.Id,
                        name = user.DisplayName
                    });

            return Json(newUsers, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Searches the <see cref="User"/> table to find Nhqc3s <see cref="User"/>(s) that match the search text.
        /// </summary>
        /// <param name="searchText">The search text to find the new Nhqc3s <see cref="User"/> to assign.</param>
        /// <returns>The results of the search.</returns>
        [HttpPost]
        public JsonResult SearchForNhqc3sUser(string searchText)
        {
            var eligibleUsers = _userService.SearchNhqc3sUsers(searchText).ToList();

            var newUsers = eligibleUsers
                .ToList()
                .Select(
                    user => new
                    {
                        id = user.Id,
                        name = user.DisplayName
                    });

            return Json(newUsers, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Method for removing all the <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="User"/> being deleted is the <see cref="DgwmWorkflowReviewLine.Reviewer"/>, this does not include <see cref="DgwmWorkflowReviewLineState.Reviewing"/> lines.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        private void RemoveAllDocumentReviewerLines(User user)
        {
            var documentReviewerRequest = _deleteUserService.GetDocumentReviewerRequest(user);
            _workflowService.RemoveAllReviewLinesFromWorkflow(documentReviewerRequest.ReviewLines.Exclude(DgwmWorkflowReviewLineState.Reviewing));
        }

        /// <summary>
        /// Method for removing all the <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="User"/> being deleted is the <see cref="DgwmWorkflowReviewLine.Reviewer"/>, this only includes <see cref="DgwmWorkflowReviewLineState.Reviewing"/> lines.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        private void RemoveAllCurrentReviewerLines(User user)
        {
            var documentReviewerRequest = _deleteUserService.GetDocumentReviewerRequest(user);
            _workflowService.RemoveAllReviewLinesFromWorkflow(documentReviewerRequest.ReviewLines.Only(DgwmWorkflowReviewLineState.Reviewing));
        }

        /// <summary>
        /// Method for getting the <see cref="ErrorAlertView"/> in the instances of errors occurring.
        /// </summary>
        /// <param name="message">The message to display in the error.</param>
        /// <param name="title">The error title.</param>
        /// <returns>The <see cref="ErrorAlertView"/> partial view result.</returns>
        private PartialViewResult GetErrorAlertView(
            string message,
            string title = "System Error")
        {
            Response.StatusCode = 400;
            var error = new ErrorAlertView
            {
                Title = title,
                Message = message
            };

            return error.ErrorPartialViewResult;
        }
    }
}