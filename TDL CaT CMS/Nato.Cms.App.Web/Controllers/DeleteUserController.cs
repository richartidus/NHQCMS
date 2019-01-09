using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;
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
        /// Builder for building a <see cref="AssignNewUserViewModel"/> to assign a <see cref="User"/> to a <see cref="CmsGlobalRole"/>.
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
        /// Service for interaction with <see cref="CmsGlobalRole"/> entities.
        /// </summary>
        private readonly ICmsGlobalRoleService _cmsGlobalRoleService;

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
        /// Service for interaction with document revisions in the sharepoint.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service for interaction with <see cref="Document"/> entities.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentCheckedOutViewModel"/>.
        /// </summary>
        private readonly IDeleteUserDocumentCheckedOutViewModelBuilder _documentCheckedOutViewModelBuilder;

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
        /// The validator to ensure that the user can be deleted.
        /// </summary>
        private readonly IDeleteUserRequestValidator _deleteUserValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        /// <param name="cmsGlobalRoleService">Service for interaction with <see cref="CmsGlobalRole"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="assignNewGlobalRoleHolderViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new global role holder.</param>
        /// <param name="assignNewDocumentOriginatorViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new document originator.</param>
        /// <param name="assignNewHeadOfBranchViewModelBuilder">Builder for building an <see cref="AssignNewUserViewModel"/> to assign a new head of branch.</param>
        /// <param name="branchService">Service for interaction with <see cref="Branch"/> entitites.</param>
        /// <param name="deleteUserService">Service for deleting a <see cref="User"/>.</param>
        /// <param name="documentRevisionService">Service for interaction with document revisions in the sharepoint.</param>
        /// <param name="documentService">Service for interaction with <see cref="Document"/> entities.</param>
        /// <param name="globalRoleHolderViewModelBuilder">Builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.</param>
        /// <param name="documentOriginatorViewModelBuilder">Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.</param>
        /// <param name="headOfBranchViewModelBuilder">Builder for building a <see cref="DeleteUserHeadOfBranchViewModel"/>.</param>
        /// <param name="documentCheckedOutViewModelBuilder">Builder for building a <see cref="DeleteUserDocumentCheckedOutViewModel"/>.</param>
        /// <param name="deleteUserValidator">The validator to ensure that the user can be deleted.</param>
        public DeleteUserController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUserService userService,
            ICmsGlobalRoleService cmsGlobalRoleService,
            IImsDocumentService imsDocumentService,
            IAssignNewGlobalRoleHolderViewModelBuilder assignNewGlobalRoleHolderViewModelBuilder,
            IAssignNewDocumentOriginatorViewModelBuilder assignNewDocumentOriginatorViewModelBuilder,
            IAssignNewHeadOfBranchViewModelBuilder assignNewHeadOfBranchViewModelBuilder,
            IBranchService branchService,
            IDeleteUserService deleteUserService,
            IDocumentRevisionService documentRevisionService,
            IDocumentService documentService,
            IDeleteUserGlobalRoleHolderViewModelBuilder globalRoleHolderViewModelBuilder,
            IDeleteUserDocumentOriginatorViewModelBuilder documentOriginatorViewModelBuilder,
            IDeleteUserHeadOfBranchViewModelBuilder headOfBranchViewModelBuilder,
            IDeleteUserDocumentCheckedOutViewModelBuilder documentCheckedOutViewModelBuilder,
            IDeleteUserRequestValidator deleteUserValidator)
            : base(logger, unitOfWork)
        {
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _cmsGlobalRoleService = cmsGlobalRoleService
                ?? throw new ArgumentNullException(nameof(cmsGlobalRoleService), "Cannot be null");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
            _assignNewGlobalRoleUserViewModelBuilder = assignNewGlobalRoleHolderViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewGlobalRoleHolderViewModelBuilder), "Cannot be null");
            _assignNewDocumentOriginatorUserViewModelBuilder = assignNewDocumentOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewDocumentOriginatorViewModelBuilder), "Cannot be null");
            _deleteUserService = deleteUserService
                ?? throw new ArgumentNullException(nameof(deleteUserService), "Cannot be null");
            _branchService = branchService
                ?? throw new ArgumentNullException(nameof(branchService), "Cannot be null");
            _assignNewHeadOfBranchViewModelBuilder = assignNewHeadOfBranchViewModelBuilder
                ?? throw new ArgumentNullException(nameof(assignNewHeadOfBranchViewModelBuilder), "Cannot be null");
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException(nameof(documentRevisionService), "Cannot be null");
            _documentService = documentService
                ?? throw new ArgumentNullException(nameof(documentService), "Cannot be null");
            _globalRoleHolderViewModelBuilder = globalRoleHolderViewModelBuilder
                ?? throw new ArgumentNullException(nameof(globalRoleHolderViewModelBuilder), "Cannot be null");
            _documentOriginatorViewModelBuilder = documentOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentOriginatorViewModelBuilder), "Cannot be null");
            _headOfBranchViewModelBuilder = headOfBranchViewModelBuilder
                ?? throw new ArgumentNullException(nameof(headOfBranchViewModelBuilder), "Cannot be null");
            _documentCheckedOutViewModelBuilder = documentCheckedOutViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentCheckedOutViewModelBuilder), "Cannot be null");
            _deleteUserValidator = deleteUserValidator
                ?? throw new ArgumentNullException(nameof(deleteUserValidator), "Cannot be null");
        }

        /// <summary>
        /// Method for getting the DeleteUserChecksModal.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>The delete <see cref="User"/> checks modal.</returns>
        [HttpGet]
        public ActionResult DeleteUserChecks(int id)
        {
            var userToDelete = _userService.Get(id);

            return PartialView("~/Views/User/_DeleteUserChecksModal.cshtml", new DeleteUserChecksViewModel(userToDelete));
        }

        /// <summary>
        /// Method for getting the global role holder panel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The global role holder panel.</returns>
        [HttpGet]
        public ActionResult GetGlobalRolePanel(int userId)
        {
            var user = _userService.Get(userId);
            var viewModel = _globalRoleHolderViewModelBuilder
                .SetUser(user)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_GlobalRolePanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the document originator panel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The document originator panel.</returns>
        [HttpGet]
        public ActionResult GetDocumentOriginatorPanel(int userId)
        {
            var user = _userService.Get(userId);
            var viewModel = _documentOriginatorViewModelBuilder
                .SetUser(user)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_DocumentOriginatorPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the head of branch panel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The head of branch panel.</returns>
        [HttpGet]
        public ActionResult GetHeadOfBranchPanel(int userId)
        {
            var user = _userService.Get(userId);
            var viewModel = _headOfBranchViewModelBuilder
                .SetUser(user)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_HeadOfBranchPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the document checked out panel.
        /// </summary>
        /// <param name="userId">The Id of the <see cref="User"/> being deleted.</param>
        /// <returns>The document checked out panel.</returns>
        [HttpGet]
        public ActionResult GetDocumentCheckedOutPanel(int userId)
        {
            var user = _userService.Get(userId);
            var viewModel = _documentCheckedOutViewModelBuilder
                .SetUser(user)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_DocumentCheckedOutPanel.cshtml", viewModel);
        }

        /// <summary>
        /// Method for getting the ForceDiscardModal to force a discard on a checked out document.
        /// </summary>
        /// <param name="id">The Id of the document that is having their check out discarded.</param>
        /// <returns>The modal contents.</returns>
        [HttpGet]
        public ActionResult ForceDiscardCheckOut(int id)
        {
            var returnResult = default(ActionResult);
            var document = UnitOfWork.GetRepository<Document>().Get(id);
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
        /// Method for forcing a discard on a checked out <see cref="Document"/>.
        /// </summary>
        /// <param name="documentId">The Id of the document to discard the check out for.</param>
        /// <param name="userId">The Id of the user that the document is checked out.</param>
        /// <returns>The delete user checks modal.</returns>
        [HttpGet]
        public ActionResult ForceCheckOutDocument(int documentId, int userId)
        {
            var returnResult = default(ActionResult);
            var document = _documentService.Get(documentId);
            if (_documentRevisionService.DraftCheckedOut(document.GetLatestCreatedRevision()))
            {
                _documentRevisionService.DraftCheckOutForceDiscard(document.GetLatestCreatedRevision());
                var userToDelete = _userService.Get(userId);
                returnResult = PartialView("~/Views/User/_DeleteUserChecksModal.cshtml", new DeleteUserChecksViewModel(userToDelete));
            }
            else
            {
                returnResult = GetErrorAlertView("Document is not checked out");
            }

            return returnResult;
        }

        /// <summary>
        /// Gets the confirm delete modal for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to delete.</param>
        /// <returns>A partial view.</returns>
        [HttpGet]
        public ActionResult ConfirmDeleteUser(int id)
        {
            var userToDelete = _userService.Get(id);
            var viewModel = new DeleteUserViewModel(userToDelete);

            return PartialView("~/Views/User/_ConfirmDeleteUserModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for deleting a <see cref="User"/>.
        /// </summary>
        /// <param name="viewModel">The viewModel to get the <see cref="User"/> details from.</param>
        /// <returns>ActionResult.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult DeleteUser(DeleteUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            if (ModelState.IsValid)
            {
                var userToDelete = _userService.Get(viewModel.UserId.Value);
                if (userToDelete != GetCurrentUser() &&
                    _deleteUserService.CanUserBeDeleted(userToDelete))
                {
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

            }
            else
            {
                Response.StatusCode = 400;
                returnResult = GetErrorAlertView($"Unable to delete {viewModel.UserName}.");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the AssignNewGlobalRoleHolderModal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> being deleted.</param>
        /// <param name="context">The context in which to reassign the global role holder.</param>
        /// <returns>Modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewGlobalRoleUser(int id, AssignNewUserContext context)
        {
            if (context.IsNewGlobalRole() == false)
            {
                throw new InvalidOperationException("The context must be a type of New CmsGlobalRole");
            }

            var user = _userService.Get(id);
            var viewModel = _assignNewGlobalRoleUserViewModelBuilder
                .SetUserBeingDeleted(user)
                .SetBuildContext(context)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewGlobalRoleHolderModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> to a <see cref="CmsGlobalRole"/>.
        /// </summary>
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewGlobalRoleUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var userToAssign = _userService.Get(viewModel.NewUserId.Value);

            if (ModelState.IsValid)
            {
                if (viewModel.Context.Value.IsNewGlobalRole())
                {
                    _cmsGlobalRoleService.AssignNewGlobalRole(userToAssign, viewModel.Context.Value.ToGlobalRole());
                }

                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting AssignNewHeadOfBranchModal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="id">The id of the <see cref="Branch"/> to assign a new head for.</param>
        /// <returns>Modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewBranchHeadUser(int id)
        {
            var branch = _branchService.Get(id, true);
            var viewModel = _assignNewHeadOfBranchViewModelBuilder
                .SetUserBeingDeleted(branch.BranchHead)
                .SetBranch(branch)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewHeadOfBranchModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> as a new <see cref="Branch.BranchHead"/>.
        /// </summary>
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewHeadOfBranchUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var userToAssign = _userService.Get(viewModel.NewUserId.Value);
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
        /// Method for getting the AssignNewDocumentOriginatorModal to assign a new <see cref="User"/> based on the context.
        /// </summary>
        /// <param name="id">The Id of the <see cref="ImsDocument"/> to assign a new originator for.</param>
        /// <returns>Modal contents.</returns>
        [HttpGet]
        public ActionResult AssignNewDocumentOriginatorUser(int id)
        {
            var document = _imsDocumentService.Get(id);
            var viewModel = _assignNewDocumentOriginatorUserViewModelBuilder
                .SetUserBeingDeleted(document.OriginatingUser)
                .SetDocument(document)
                .Build();

            return PartialView("~/Views/User/DeleteUserChecks/_AssignNewDocumentOriginatorModal.cshtml", viewModel);
        }

        /// <summary>
        /// Method for assigning a new <see cref="User"/> to a document as an originator.
        /// </summary>
        /// <param name="viewModel">The view model to get the new <see cref="User"/> details from.</param>
        /// <returns>Delete <see cref="User"/> checks modal.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult AssignNewDocumentOriginatorUser(AssignNewUserViewModel viewModel)
        {
            var returnResult = default(ActionResult);
            var userToAssign = _userService.Get(viewModel.NewUserId.Value);
            var document = _imsDocumentService.Get(viewModel.ContextId);

            if (ModelState.IsValid)
            {
                if (viewModel.Context.Value == AssignNewUserContext.NewDocumentOriginator)
                {
                    _deleteUserService.AssignNewDocumentOriginatorUser(document, userToAssign);
                }

                returnResult = DeleteUserChecks(viewModel.UserId.Value);
            }
            else
            {
                returnResult = GetErrorAlertView("Unable to assign new user");
            }

            return returnResult;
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