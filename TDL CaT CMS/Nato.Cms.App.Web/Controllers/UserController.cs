using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.App.Web.Models.OfficeSymbols;
using Nato.Cms.App.Web.Models.RequestAccess;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.App.Web.Services.ListBuilderService;
using Nato.Cms.App.Web.Services.UserServices;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Domain.Services.UserSessionService.Interfaces;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using Group = Nato.Cms.Domain.Models.Group;
using User = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with <see cref="User"/> actions and views.
    /// </summary>
    public class UserController : StandardMvcControllerBase<UserDetailsViewModel, User>
    {
        /// <summary>
        /// The TempData key for the success of an approval/activation of a pending <see cref="Account"/>.
        /// </summary>
        public const string TempDataPendingAccountApprovalSuccessKey = "AccountApprovalActivationSuccess";

        /// <summary>
        /// The TempData key for the error message for the approval/activation of a pending <see cref="Account"/>.
        /// </summary>
        public const string TempDataPendingAccountApprovalErrorKey = "AccountApprovalActivationError";

        /// <summary>
        /// The TempData key for the rejection of a rejection of a pending <see cref="Account"/>.
        /// </summary>
        public const string TempDataPendingAccountRejectionSuccessKey = "AccountRejectionSuccess";

        /// <summary>
        /// The length of the creation token.
        /// </summary>
        private const int CreationTokenLength = 24;

        /// <summary>
        /// Service for working with ASP.NET membership.
        /// </summary>
        private readonly IMembershipService _membershipService;

        /// <summary>
        /// URL service for resolving URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Mail handler for sending emails.
        /// </summary>
        private readonly IMailHandler _mailHandler;

        /// <summary>
        /// SharePoint service for communicating with SharePoint.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Access request factory for generating work flows.
        /// </summary>
        private readonly AccessRequestWorkflowFactory _accessRequestWorkflowFactory;

        /// <summary>
        /// Service for interaction with <see cref="UserSession"/> entities.
        /// </summary>
        private readonly IUserSessionService _userSessionService;

        /// <summary>
        /// Service for interaction with <see cref="User"/> entities.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// Service for managing updates to <see cref="User"/> entities.
        /// </summary>
        private readonly IUpdateUserService _updateUserService;

        /// <summary>
        /// Service for building select lists
        /// </summary>
        private readonly IListBuilderService _listBuilderService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="membershipService">Service to access ASP.NET membership data.</param>
        /// <param name="urlService">Service to create system specific URLs.</param>
        /// <param name="mailHandler">Service for sending messages to <see cref="User"/>s.</param>
        /// <param name="sharePointWebService">Service for communicating with SharePoint.</param>
        /// <param name="userSessionService">Service for interaction with <see cref="UserSession"/> entities.</param>
        /// <param name="userService">Service for interaction with <see cref="User"/> entities.</param>
        /// <param name="updateUserService">Service for managing updates to <see cref="User"/> entities.</param>
        /// <param name="listBuilderService">Service for building select lists.</param>
        public UserController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IUrlService urlService,
            IMailHandler mailHandler,
            ISharePointWebService sharePointWebService,
            IUserSessionService userSessionService,
            IUserService userService,
            IUpdateUserService updateUserService,
            IListBuilderService listBuilderService)
            : base(logger, unitOfWork)
        {
            _membershipService = membershipService
                ?? throw new ArgumentNullException(nameof(membershipService), "Cannot be null");
            _urlService = urlService
                ?? throw new ArgumentNullException(nameof(urlService), "Cannot be null");
            _mailHandler = mailHandler
                ?? throw new ArgumentNullException(nameof(mailHandler), "Cannot be null");
            _sharePointWebService = sharePointWebService
                ?? throw new ArgumentNullException(nameof(sharePointWebService), "Cannot be null");
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _accessRequestWorkflowFactory = new AccessRequestWorkflowFactory(unitOfWork, urlService, mailHandler);
            _userSessionService = userSessionService
                ?? throw new ArgumentNullException(nameof(userSessionService), "Cannot be null");
            _userService = userService
                ?? throw new ArgumentNullException(nameof(userService), "Cannot be null");
            _updateUserService = updateUserService
                ?? throw new ArgumentNullException(nameof(updateUserService), "Cannot be null");
            _listBuilderService = listBuilderService
                ?? throw new ArgumentNullException(nameof(listBuilderService), "Cannot be null");
        }

        /// <summary>
        /// Changes the email action notification setting for the specified account
        /// </summary>
        /// <param name="id">Account Id</param>
        /// <param name="value">Value for the setting</param>
        /// <returns>JSON with result of operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult ChangeEmailActionNotificationSettingForAccount(int id, bool value)
        {
            JsonResult result;

            if (GetCurrentUser().Accounts.Any(account => account.Id == id) == false)
            {
                var error = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You do not have permission to view this page."
                };

                result = error.ErrorJsonResult;
            }
            else
            {
                var accountRepository = UnitOfWork.GetRepository<Account>();
                var account = accountRepository.Get(id);
                account.ReceiveEmailActionNotifications = value;
                accountRepository.Save(account);
                result = Json(account.ReceiveEmailActionNotifications);
            }

            return result;
        }

        /// <summary>
        /// Changes the email information notification setting for the specified account
        /// </summary>
        /// <param name="id">Account Id</param>
        /// <param name="value">Value for the setting</param>
        /// <returns>JSON with result of operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult ChangeEmailInformationNotificationSettingForAccount(int id, bool value)
        {
            JsonResult result;

            if (GetCurrentUser().Accounts.Any(account => account.Id == id) == false)
            {
                var error = new ErrorAlertView
                {
                    Title = "Access Denied",
                    Message = "You do not have permission to view this page."
                };

                result = error.ErrorJsonResult;
            }
            else
            {
                var accountRepository = UnitOfWork.GetRepository<Account>();
                var account = accountRepository.Get(id);
                account.ReceiveEmailInformationNotifications = value;
                accountRepository.Save(account);
                result = Json(account.ReceiveEmailInformationNotifications);
            }

            return result;
        }

        /// <summary>
        /// View to change the logged in users password.
        /// </summary>
        /// <returns>View with a change password form.</returns>
        [HttpGet]
        public ActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        /// <summary>
        /// Handles a request to change the logged in users password.
        /// </summary>
        /// <param name="viewModel">The old/new password the user wants.</param>
        /// <returns>Change password view with success or error message.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ChangePasswordViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var membershipUser = _membershipService.GetUser(GetCurrentUser().AspNetMembershipId);
                _membershipService.ChangePassword(membershipUser, viewModel.CurrentPassword, viewModel.NewPassword);
                viewModel.ChangePasswordSuccess = true;
            }

            return View(viewModel);
        }

        /// <summary>
        /// Gets a view to create an account using an emailed creation token.
        /// </summary>
        /// <param name="token">The creation token from the email sent to the user.</param>
        /// <returns>View with form to create account.</returns>
        [HttpGet]
        [AllowAnonymous]
        [RequireNotAuthenticated]
        public ActionResult CreateFromEmailVerification(string token)
        {
            var result = default(ActionResult);

            // Check we have a valid token format.
            if (CheckCreationTokenFormat(token) == false)
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            else
            {
                // Check a user exists with the provided token.
                var creatingUser = GetRepository<User>()
                    .Get(user => user.CreationToken == token)
                    .SingleOrDefault();
                if (creatingUser == null)
                {
                    result = HttpNotFound();
                }
                else
                {
                    // Setup default view.
                    var model = new CreateAccountViewModel
                    {
                        CreationToken = token,
                        UserName = creatingUser.Email
                    };
                    result = View("CreateFromEmailVerification", model);

                    // Does an extranet account already exist for the user?
                    var existingUser = _membershipService.GetUser(creatingUser.Email);
                    if (existingUser != null)
                    {
                        try
                        {
                            var membershipUserHelper = new MembershipUserHelper(GetRepository<User>(), _membershipService, creatingUser);
                            membershipUserHelper.AssociateToExistingUser();

                            // TODO: Use actual site permissions once groups/roles are ready instead of adding to whole site as a owner.
                            SharePointAdmin.AddUserToSiteAsOwner(creatingUser.Email);

                            TempData["CreateAccountSuccess"] = true;
                            result = RedirectToAction("LogIn", "User");
                        }
                        catch (Exception ex)
                        {
                            Logger.LogUnhandledException(ex);
                            ModelState.AddModelError(string.Empty, ex.Message);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Process a request to create an account from an emailed creation token
        /// </summary>
        /// <param name="model">The data submitted from the user.</param>
        /// <returns>Redirect to LogIn page with message on success. View with errors on failure.</returns>
        [HttpPost]
        [AllowAnonymous]
        [RequireNotAuthenticated]
        [ValidateAntiForgeryToken]
        public ActionResult CreateFromEmailVerification(CreateAccountViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var userVerifying = GetRepository<User>()
                        .Get(user => user.CreationToken == model.CreationToken)
                        .SingleOrDefault();

                    if (userVerifying != null)
                    {
                        var membershipUserHelper = new MembershipUserHelper(GetRepository<User>(), _membershipService, userVerifying);
                        membershipUserHelper.CreateUser(model.NewPassword);

                        // TODO: Use actual site permissions once groups/roles are ready instead of adding to whole site as a owner.
                        SharePointAdmin.AddUserToSiteAsOwner(userVerifying.Email);
                    }

                    TempData["CreateAccountSuccess"] = true;
                    result = RedirectToAction("LogIn", "User");
                }
                catch (Exception ex)
                {
                    Logger.LogUnhandledException(ex);
                    ModelState.AddModelError(string.Empty, ex.Message);
                    result = View("CreateFromEmailVerification", model);
                }
            }
            else
            {
                result = View("CreateFromEmailVerification", model);
            }

            return result;
        }

        /// <summary>
        /// Shows the details of the passed user.
        /// </summary>
        /// <param name="id">Database ID of the user to get the details for.</param>
        /// <returns>View containing the users details.</returns>
        [HttpGet]
        public ActionResult Details(int id)
        {
            ActionResult result;

            try
            {
                var user = GetRepository<User>().Get(id);

                var viewModel = new UserDetailsInfoViewModel(user);

                var activeGroups = GetRepository<Account>().Get(
                    account =>
                        account.User.Id == user.Id
                        && account.Status == AccountStatus.Activated);
                viewModel.Accounts = activeGroups.ToList();

                var currentUser = GetCurrentUser();
                viewModel.CurrentUser = currentUser;

                if (currentUser.Id == viewModel.Id || currentUser.SuperUser)
                {
                    viewModel.IsCurrentUser = true;
                    ViewBag.ShowEditButton = true;
                }

                result = View("Details", viewModel);
            }
            catch (EntityNotFoundException)
            {
                var error = new ErrorAlertView
                {
                    Title = "User not found",
                    Message = "The requested user could not be found."
                };

                result = error.ErrorViewResult;
            }
            catch (UnauthorizedAccessException)
            {
                var error = new ErrorAlertView
                {
                    Title = "Unauthorised",
                    Message = "You do not have the correct role to view this users details."
                };

                result = error.ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Loads the Index view containing a list of Users.
        /// </summary>
        /// <returns>View containing User page.</returns>
        [RequireSuperUserOrIsNatoSupportStaff]
        public ActionResult Index()
        {
            var users = GetRepository<User>()
                .Get()
                .Select(user => new UserRowViewModel(user));

            var viewModel = new UserViewModel(users)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View("Index", viewModel);
        }

        /// <summary>
        /// Get log on page
        /// </summary>
        /// <returns>A log on view.</returns>
        [AllowAnonymous]
        public ActionResult LogIn()
        {
            var result = default(ActionResult);

            if (HttpContext.User.Identity.IsAuthenticated)
            {
                // User is already logged in, redirect them instead of showing login page.
                result = GetRedirectAuthenticatedUserResult();
            }
            else
            {
                if (Convert.ToBoolean(TempData["requestAccessSuccess"]))
                {
                    ViewBag.RequestAccessSuccess = true;
                }

                if (Convert.ToBoolean(TempData["CreateAccountSuccess"]))
                {
                    ViewBag.CreateAccountSuccess = true;
                }

                result = View(new LogInViewModel());
            }

            return result;
        }

        /// <summary>
        /// Process a log on request
        /// </summary>
        /// <param name="model">The user details to authenticate with</param>
        /// <param name="returnUrl">The address to redirect to on success</param>
        /// <returns>Log on form on error, redirect otherwise</returns>
        [HttpPost]
        [AllowAnonymous]
        [RequireNotAuthenticated]
        [ValidateAntiForgeryToken]
        public ActionResult LogIn(LogInViewModel model, string returnUrl)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var sharePointFactory = new SharePointContextFactory(model.UserName, model.Password, Logger);
                    var sharePointAuthCookie = sharePointFactory.GetAuthCookie();
                    var sharePointContext = sharePointFactory.GetSharePointContext();

                    var sharePointUser = sharePointContext.Web.CurrentUser;
                    sharePointContext.Load(sharePointUser, user => user.UserId);
                    sharePointContext.ExecuteQuery();

                    if (!UserExistsInCmsDb(sharePointUser.UserId.NameId.ToLower()))
                    {
                        Logger.Warn(
                            string.Format(
                                "User {0} exists in SharePoint but does not exist in the CMS database.",
                                model.UserName));
                        ModelState.AddModelError(string.Empty, "Incorrect user name or password.");
                        return View(model);
                    }

                    // New manual cookie
                    CreateAuthCookie(model.UserName);
                    Session.Add(SharePointHelper.COOKIE_SESSION_VARIABLE, sharePointAuthCookie);

                    result = GetRedirectAuthenticatedUserResult();
                }
                catch (ServerException)
                {
                    // If we got this far, something failed, redisplay form
                    ModelState.AddModelError(string.Empty, "Incorrect user name or password.");
                    result = View(model);
                }
                catch (ClientRequestException)
                {
                    var error = new ErrorAlertView
                    {
                        Title = "Server Error",
                        Message = "The Sharepoint server is not available",
                        Description = "Please try again later. If the error persists over a long period of time please contact the NHQC3S CMS Administrator."
                    };

                    result = error.ErrorViewResult;
                }
            }

            return result;
        }

        /// <summary>
        /// Log a user off
        /// </summary>
        /// <returns>Redirect to log on page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOut()
        {
            RemoveCurrentUserSession();
            FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Cookies.Add(new System.Web.HttpCookie("ASP.NET_SessionId", string.Empty));

            return RedirectToAction("LogIn", "User");
        }

        /// <summary>
        /// Gets a list of pending group accounts that the currently logged in user can accept/deny.
        /// </summary>
        /// <returns>View containing list of pending accounts.</returns>
        [GroupSideBar("id")]
        public ActionResult Pending()
        {
            var currentUser = GetCurrentUser();

            var groupsWithHoDRole = currentUser.GetGroupsWithRole(AccountRole.HeadOfDelegation);
            var pendingHoDAccounts = GetAccountsInGroupsWithStatus(
                groupsWithHoDRole,
                AccountStatus.AwaitingApproval,
                currentUser.GetUserOwner());

            var groupsWithManagerRole = currentUser.GetGroupsWithRole(AccountRole.GroupManager);
            var pendingManagerAccounts = GetAccountsInGroupsWithStatus(
                groupsWithManagerRole,
                AccountStatus.AwaitingActivation);

            var pendingSuperUserActivations = GetPendingSuperUserActivations(currentUser);

            var viewModelBuilder = new PendingAccountsViewModelBuilder(UnitOfWork);
            var model = viewModelBuilder
                .WithHodAccounts(pendingHoDAccounts)
                .WithManagerAccounts(pendingManagerAccounts)
                .WithSuperUserAccounts(pendingSuperUserActivations)
                .Build();

            return View("Pending", model);
        }

        /// <summary>
        /// Processes a pending user using the action selected.
        /// </summary>
        /// <param name="model">Model of what to do to which user.</param>
        /// <returns>Redirect to Pending view with result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Pending(PendingAccountActionViewModel model)
        {
            var result = default(ActionResult);

            // Handle the request.
            HandlePendingAccountRequest(model);

            // Redirect to the pending page, showing the temp data messages.
            result = RedirectToAction("Pending", "User");
            return result;
        }

        /// <summary>
        /// Returns the confirmation modal for the operation requested.
        /// </summary>
        /// <param name="model">
        /// The view model containing the requested <see cref="Account"/> details,
        /// and the action being performed.
        /// </param>
        /// <returns>A view result containing the confirmation modal, or an error.</returns>
        [HttpPost]
        public PartialViewResult AccessRequestConfirmationModal(PendingAccountActionViewModel model)
        {
            var result = default(PartialViewResult);
            Response.StatusCode = 400;

            if (ModelState.IsValid)
            {
                var account = GetRepository<Account>().Get(model.AccountId);

                var viewModel = new AccountApprovalConfirmationModel(account, model.ActualRole, model.Action);
                result = PartialView("_AccessRequestConfirmationModal", viewModel);
                Response.StatusCode = 200;
            }
            else
            {
                var error = new ErrorAlertView
                {
                    Title = "Invalid Request",
                    Message = "The request provided was invalid."
                };
                result = error.ErrorPartialViewResult;
            }

            return result;
        }

        /// <summary>
        /// Handles the activation/approval of a pending <see cref="Account"/>.
        /// </summary>
        /// <param name="model">The model containing details of the account approval/activation request.</param>
        /// <returns>An action result for the activiation/approval process.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AccessRequestConfirmationAjax(PendingAccountActionViewModel model)
        {
            // Handle the pending account request.
            HandlePendingAccountRequest(model);

            // Errors are handled either via the Exception Filter or TempData,
            // Which is shown via redirect.
            return default(ActionResult);
        }

        /// <summary>
        /// Gets a form to reject a pending account.
        /// </summary>
        /// <param name="id">The ID of the account to reject.</param>
        /// <returns>View with a reject form.</returns>
        [HttpGet]
        public ActionResult PendingReject(int id)
        {
            var targetAccount = GetRepository<Account>().Get(id);

            var workflow = _accessRequestWorkflowFactory.GetWorkflowForAccount(targetAccount);
            workflow.CheckIsRejectable();

            var model = new AccountRejectionViewModel
            {
                Account = targetAccount,
                AccountId = targetAccount.Id
            };

            return View("PendingReject", model);
        }

        /// <summary>
        /// Processes a request to reject a pending account.
        /// </summary>
        /// <param name="model">Form data to be processed.</param>
        /// <returns>Redirect to Pending if OK, view with error otherwise.</returns>
        [HttpPost]
        public ActionResult PendingReject(AccountRejectionViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                using (var transaction = GetRepository<Account>().BeginTransaction())
                {
                    try
                    {
                        var targetAccount = GetRepository<Account>().Get(model.AccountId);
                        var workflow = _accessRequestWorkflowFactory.GetWorkflowForAccount(targetAccount);

                        workflow.Reject(GetCurrentUser(), model.Reason);
                        transaction.Commit();

                        TempData[TempDataPendingAccountRejectionSuccessKey] = true;
                        result = RedirectToAction("Pending");
                    }
                    catch (Exception exception)
                    {
                        transaction.Rollback();
                        LogExceptionAndAddToModelStateError(exception);

                        var targetAccount = GetRepository<Account>().Get(model.AccountId);
                        var errorViewModel = new AccountRejectionViewModel
                        {
                            Account = targetAccount,
                            AccountId = targetAccount.Id
                        };
                        result = View("PendingReject", errorViewModel);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Processes the update form to change a users details.
        /// </summary>
        /// <param name="model">View model containing the data from the form.</param>
        /// <returns>Redirect to the users detail page with message if successful, update form with errors otherwise.</returns>
        [HttpPost]
        [RequireCurrentOrSuperUser("Id", ResolverIdSource.UserId)]
        public override ActionResult Update(UserDetailsViewModel model)
        {
            // _updateUserService.
            var result = default(ActionResult);
            var userRepository = GetRepository<User>();
            var user = userRepository.Get(model.Id);
            var updateRequest = model.ToUpdateRequest(user);

            var validationResult = new UserDetailsValidator(model, UnitOfWork).Validate();

            if (ModelState.IsValid && validationResult.IsValid)
            {
                try
                {
                    user = _updateUserService.UpdateUser(GetCurrentUser(), model);
                    // user = UpdateUser(user, model);
                   // userRepository.Save(user);

                    TempData["UpdateSuccess"] = true;
                    result = RedirectToAction("Details", "User", new { id = model.Id });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    var errorViewModel = GetModelWithPopulatedSelectLists(model);
                    result = View("Update", errorViewModel);
                }
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "One or more fields have errors. Correct them and send the request again.");
                AddValidationResultErrorsToModelState(validationResult);
                result = PrepareUpdateView(model);
            }

            return result;
        }

        /// <summary>
        /// Gets a form to update a user's details.
        /// </summary>
        /// <param name="id">Database ID of <see cref="User"/> to update.</param>
        /// <returns>Form to update the user's details.</returns>
        [HttpGet]
        [RequireCurrentOrSuperUser("id", ResolverIdSource.UserId)]
        public override ActionResult Update(int id)
        {
            _userService.Get(id);
            return base.Update(id);
        }

        /// <summary>
        /// Checks the user status.
        /// </summary>
        /// <param name="id">Database ID of the user to get the details for.</param>
        /// <param name="resendCreationEmail">Whether to resend a user's creation token email.</param>
        /// <returns>View containing the users details.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult CheckUserStatus(int id, bool resendCreationEmail = false)
        {
            ActionResult result;

            try
            {
                var user = GetRepository<User>().Get(id);
                var viewModel = new CheckUserStatusViewModel(id, user.Email);

                // Has the user clicked the creation link?
                if (string.IsNullOrWhiteSpace(user.CreationToken) == false)
                {
                    viewModel.HasNoCreationToken = false;

                    // Send user creation email.
                    if (resendCreationEmail)
                    {
                        var creationLink = _urlService.GetAbsoluteUrl("User", "CreateFromEmailVerification", new { token = user.CreationToken });
                        var email = _mailHandler.NewMailMessageFromSystem(user.Email, user.AdditionalEmail);
                        email.Subject = "Activate CMS Account";
                        email.Body = string.Format(
                            "Your request for access has been activated. " +
                            "You can finish creating your account using the following link: {0}",
                            creationLink);
                        _mailHandler.SendMessage(email);

                        viewModel.CreationEmailResent = true;
                    }
                }
                else
                {
                    // Check that they have ASP.NET Memebership set (IE: they have an associated extranet account).
                    if (user.AspNetMembershipId == null)
                    {
                        viewModel.HasExtranetAccount = false;
                    }
                    else
                    {
                        // Fetch the extranet user details.
                        viewModel.ExtranetUser = _membershipService.GetUser(user.AspNetMembershipId);

                        // Check SharePoint site users.
                        if (_sharePointWebService.CheckSiteUser(user.Email) == false)
                        {
                            viewModel.IsInSharePointSiteUsers = false;

                            // Autofix!
                            _sharePointWebService.AddSiteUser(user.Email);
                        }

                        // Check SharePoint owner group.
                        if (_sharePointWebService.CheckOwnerGroup(user.Email) == false)
                        {
                            viewModel.IsInSharePointOwnerGroup = false;

                            // Autofix!
                            _sharePointWebService.AddOwnerGroup(user.Email);
                        }
                    }
                }

                result = View("CheckUserStatus", viewModel);
            }
            catch (EntityNotFoundException)
            {
                var error = new ErrorAlertView
                {
                    Title = "User not found",
                    Message = "The requested user could not be found."
                };

                result = error.ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Method for getting the confirm user details modal for those requesting access to the system.
        /// </summary>
        /// <param name="model">The model to build the return model with.</param>
        /// <returns>The confirm user details modal.</returns>
        [HttpGet]
        public ActionResult UpdateUserConfirmation(UserDetailsViewModel userDetailsViewModel)
        {
            var returnResult = default(ActionResult);

            /*
            var builder = new ConfirmUserDetailsViewModelBuilder(
            _nationService,
            _natoRankTitleService,
                _natoAgencyService,
                _supportStaffService,
                _multinationalOrganisationService,
                _natoBodyService);
            var viewModel = builder
                .WithViewModel(model)
                .Build();
            */
            var viewModel = _updateUserService.GetUpdatedUserDetails(GetCurrentUser(), userDetailsViewModel);
            returnResult = PartialView("~/Views/User/_UpdateUserConfirmationModal.cshtml", viewModel);

            return returnResult;
        }

        /// <summary>
        /// Convert a UserViewModel to a User entity for database interactions.
        /// </summary>
        /// <param name="viewModel">The view model to convert to a domain model.</param>
        /// <returns>Domain model of the passed UserViewModel.</returns>
        protected override User ConvertToDomainModel(UserDetailsViewModel viewModel)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Converts a User entity from the DB to a UserViewModel object.
        /// </summary>
        /// <param name="entity">The user entity from the DB to convert.</param>
        /// <returns>View model of the User entity.</returns>
        protected override UserDetailsViewModel ConvertToViewModel(User entity)
        {
            return new UserDetailsViewModel(entity, GetCurrentUser());
        }

        /// <summary>
        /// Prepares a redirect action following successful deletion of an entity in the data store.
        /// </summary>
        /// <param name="model">Model that can be used in the redirect.</param>
        /// <returns>Redirect to route action.</returns>
        /// <remarks>Users cannot be deleted, this is not implemented.</remarks>
        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(UserDetailsViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Prepares a view for deleting an entity using the supplied view model.
        /// </summary>
        /// <param name="model">The model to use in the view.</param>
        /// <returns>The prepared view.</returns>
        /// <remarks>Users cannot be deleted, this is not implemented.</remarks>
        protected override ActionResult PrepareDeleteView(UserDetailsViewModel model)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Runs on successful New action. Redirect user to Index.
        /// </summary>
        /// <param name="model">The model to use to generate any views.</param>
        /// <returns>Redirect to index.</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(UserDetailsViewModel model)
        {
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Runs before returning the New view. Populates the select lists with DB data.
        /// </summary>
        /// <param name="model">The view model to populate the view with.</param>
        /// <returns>View of the New page.</returns>
        protected override ActionResult PrepareNewView(UserDetailsViewModel model)
        {
            var viewModel = GetModelWithPopulatedSelectLists(model);
            return View(viewModel);
        }

        /// <summary>
        /// Runs on successful Update action. Redirect user to Index.
        /// </summary>
        /// <param name="model">The model to use to generate any views.</param>
        /// <returns>Redirect to index.</returns>
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(UserDetailsViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Runs before returning the Update view. Populates select lists with DB data.
        /// </summary>
        /// <param name="model">The view model that should be used to generate the view.</param>
        /// <returns>View of the update page.</returns>
        protected override ActionResult PrepareUpdateView(UserDetailsViewModel model)
        {
            ActionResult result;

            var user = GetRepository<User>().Get(model.Id);

            if (user == null)
            {
                result = HttpNotFound();
            }
            else
            {
                var viewModel = new UserDetailsViewModel(user, GetCurrentUser());
                viewModel = GetModelWithPopulatedSelectLists(viewModel);
                viewModel.EligibleForSuperUser = user.IsNatoSupportStaff();
                result = View("Update", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Checks to see if the passed creation token is in a correct format.
        /// </summary>
        /// <param name="token">The token to check.</param>
        /// <returns>True if token is in a valid format, false otherwise.</returns>
        private static bool CheckCreationTokenFormat(string token)
        {
            return token != null && token.Length == CreationTokenLength;
        }

        /// <summary>
        /// Gets a list of accounts in a group with the passed status.
        /// </summary>
        /// <param name="group">The groups the accounts should match.</param>
        /// <param name="status">The status the accounts have.</param>
        /// <param name="participatingEntity">The participating entity of the users to return. If null users of all entities will be returned.</param>
        /// <returns>List of accounts matching passed parameters.</returns>
        private List<Account> GetAccountsInGroupsWithStatus(
            IEnumerable<Group> group,
            AccountStatus status,
            DocumentOwner participatingEntity = null)
        {
            var accounts = GetRepository<Account>().Get().Where(
                account =>
                    group.Contains(account.Group)
                    && account.Status == status);

            if (participatingEntity != null)
            {
                accounts = accounts.Where(
                    account =>
                        Equals(account.User.GetUserOwner(), participatingEntity));
            }

            return accounts.ToList();
        }

        /// <summary>
        /// Adds errors within a AccessRequestValidationResult to the controllers ModelState.
        /// </summary>
        /// <param name="result">The validation result containing errors to add to the ModelState.</param>
        private void AddValidationResultErrorsToModelState(AccessRequestValidationResult result)
        {
            foreach (var error in result.GlobalErrors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            foreach (var error in result.InvalidFields)
            {
                ModelState.AddModelError(error.Key, error.Value);
            }
        }

        /// <summary>
        /// Gets the RequestAccess view model with the SelectLists filled with database data.
        /// </summary>
        /// <param name="model">The view model containing SelectLists to populate.</param>
        /// <returns>AccessRequestViewModel with populated SelectLists.</returns>
        private UserDetailsViewModel GetModelWithPopulatedSelectLists(UserDetailsViewModel model)
        {
            var nations = GetRepository<Nation>().Get().OrderBy(nation => nation.Name);
            model.Titles = GetRepository<NatoRankTitle>().GetByRankOrTitle(RankTitle.Title).ToSelectList();
            model.Ranks = GetRepository<NatoRankTitle>().GetByRankOrTitle(RankTitle.Rank).ToSelectList();
            model.NatoGrades = GetRepository<NatoRankTitle>().GetByRankOrTitle(RankTitle.NatoGrade).ToSelectList();
            model.Nationalities = _listBuilderService.GetNationalities();
            model.Delegations = _listBuilderService.GetDelegations();
            model.Countries = new SelectList(nations, "Id", "Name");

            model.MilitaryServices = new SelectList(GetRepository<MilitaryService>().Get().OrderBy(service => service.Name), "Id", "Name");

            var user = GetRepository<User>().Get(model.Id);

            if (user.OrganisationId != null)
            {
                model.OfficeSymbols = GetOfficeSymbolSelectListForOrganisation(user.OrganisationId.Value);
            }

            return model;
        }

        /// <summary>
        /// Gets the list of symbols to use for an organisation.
        /// </summary>
        /// <param name="organisationId">ID of the NATO organisation the user is a part of.</param>
        /// <returns>List of symbols associated with the users organisation.</returns>
        private SelectList GetOfficeSymbolSelectListForOrganisation(int organisationId)
        {
            // User is part of a NATO organisation, populate office symbols.
            var officeSymbols = new List<OfficeSymbol>();

            if (organisationId == (int)NatoOrganisations.NHQC3S)
            {
                // User is part of NHQC3S, get office symbols that are assigned to NHQC3S.
                officeSymbols.AddRange(UnitOfWork.GetRepository<OfficeSymbol>()
                    .Get(officeSymbol => officeSymbol.IncludesNhqc3s));
            }
            else
            {
                // User is part of a non-NHQC3S NATO organisation, get the organisation from the data store.
                var associatedOrganisation = GetRepository<NatoWorkingStructure>().Get(organisationId);

                if (associatedOrganisation is NatoBody)
                {
                    // User is part of a NATO body, get office symbols associated with the body.
                    var natoBody = associatedOrganisation as NatoBody;
                    officeSymbols = natoBody.OfficeSymbols.ToList();
                }
                else if (associatedOrganisation is NatoAgency)
                {
                    // User is part of a NATO agency, get office symbols associated with the agency.
                    var natoAgency = associatedOrganisation as NatoAgency;
                    officeSymbols = natoAgency.OfficeSymbols.ToList();
                }
                else
                {
                    // User's organisation is not a NATO organisation. This shouldn't happen so throw.
                    throw new NonNatoOrganisationException(associatedOrganisation);
                }
            }

            return new SelectList(officeSymbols, "Id", "Name");
        }

        /// <summary>
        /// Gets a list of pending accounts that the passed super user can activate.
        /// </summary>
        /// <param name="currentUser">The super user who can activate the requests.</param>
        /// <returns>List of accounts that are pending activation.</returns>
        private List<Account> GetPendingSuperUserActivations(User currentUser)
        {
            var pendingSuperUserActivations = new List<Account>();

            // If user is super user, get any users applying for groups that do not
            // have an existing group manager to activate them.
            if (currentUser.SuperUser)
            {
                pendingSuperUserActivations.AddRange(
                    GetRepository<Account>().Get()
                        .Where(
                            account =>
                                account.User.AssociatedBody is SupportStaff
                                && account.Role == AccountRole.GroupManager
                                && account.Status == AccountStatus.AwaitingActivation
                                && account.Group.HasActiveGroupManager() == false));
            }

            return pendingSuperUserActivations;
        }

        /// <summary>
        /// Gets the RankTitleId from RankId or TitleId, depending on which was selected.
        /// </summary>
        /// <param name="model">Request Access data to get the ID from.</param>
        /// <returns>The RankTitleId from the passed view model.</returns>
        private int GetRankTitleId(UserDetailsViewModel model)
        {
            var rankTitleId = default(int);

            if (model.RankId != null)
            {
                rankTitleId = model.RankId.Value;
            }
            else
            {
                rankTitleId = model.TitleId.Value;
            }

            return rankTitleId;
        }

        /// <summary>
        /// Updates the variables in the passed User using data within the passed User view model.
        /// </summary>
        /// <param name="user">The User to update.</param>
        /// <param name="model">The view model containing the new data for the user.</param>
        /// <returns>Updated <see cref="User"/> model.</returns>
        private User UpdateUser(User user, UserDetailsViewModel model)
        {
            var nationality = GetRepository<Nation>().Get(model.NationId);
            user.Nationality = nationality;

            if (model.Status == Statuses.National)
            {
                var delegation = GetRepository<Nation>().Get(model.DelegationId.Value);
                user.Delegation = delegation;
            }


            if (model.SuperUser &&
                user.IsNatoSupportStaff() == false)
            {
                throw new InvalidSuperUserException("Only NHQC3S Support Staff can be super users.");
            }

            var rankOrTitle = GetRepository<NatoRankTitle>().Get(GetRankTitleId(model));

            var natoGrade = default(NatoRankTitle);
            if (model.NatoGradeId.HasValue)
            {
                natoGrade = GetRepository<NatoRankTitle>().Get(model.NatoGradeId.Value);
            }

            if (model.SubStatus == SubStatuses.Military)
            {
                var militaryService = model.MilitaryServiceId != null
                    ? GetRepository<MilitaryService>().Get(model.MilitaryServiceId.Value)
                    : null;
                user.MilitaryService = militaryService;
            }
            else
            {
                user.MilitaryService = null;
            }

            var country = GetRepository<Nation>().Get(model.CountryId);

            user.Status = model.Status.Value;
            user.SubStatus = model.SubStatus;

            user.NatoRankTitle = rankOrTitle;
            user.NatoGrade = natoGrade;
            user.LastName = model.LastName;
            user.FirstName = model.FirstName;

            if (user.OrganisationId != null)
            {
                user.Organisation = user.AssociatedBody.Name;

                // Assign current office symbol to a variable to force EF to lazy load the object.
                // If this is not done the navigation property doesn't actually update when saved.
                var currentOfficeSymbol = user.OfficeSymbol;
                user.OfficeSymbol = (model.OfficeSymbolId.HasValue)
                    ? UnitOfWork.GetRepository<OfficeSymbol>().Get(model.OfficeSymbolId.Value)
                    : null;
            }
            else
            {
                user.Organisation = model.Organisation;
            }

            user.Position = model.Position;

            user.AdditionalEmail = model.AdditionalEmail;
            user.NsnDsn = model.NsnDsn;
            user.Phone = model.Phone;
            user.Fax = model.Fax;

            user.AddressLine1 = model.AddressLine1;
            user.AddressLine2 = model.AddressLine2;
            user.AddressLine3 = model.AddressLine3;
            user.City = model.City;
            user.State = model.State;
            user.ZipCode = model.ZipCode;
            user.Country = country;

            // Only super users can update the status of another super user.
            var currentUser = GetCurrentUser();
            if (currentUser.SuperUser && currentUser.Id != user.Id)
            {
                user.SuperUser = model.SuperUser;
            }

            return user;
        }

        /// <summary>
        /// Checks to see if a user exists in the CMS database.
        /// </summary>
        /// <param name="email">The email address of the user to look for.</param>
        /// <returns>True if user exists, false otherwise</returns>
        private bool UserExistsInCmsDb(string email)
        {
            const int ONE_USER = 1;
            return GetRepository<User>().Get(user => user.Email.ToLower() == email.ToLower()).Count() == ONE_USER;
        }

        /// <summary>
        /// Gets the correct result to redirect an authenticated user, based on the existence of a return URL.
        /// </summary>
        /// <returns>Redirect result to use for an authenticated user.</returns>
        private ActionResult GetRedirectAuthenticatedUserResult()
        {
            var result = default(ActionResult);
            var returnUrl = Request.QueryString["returnUrl"];

            if (Url.IsLocalUrl(returnUrl))
            {
                result = Redirect(returnUrl);
            }
            else
            {
                result = RedirectToAction("Index", "Home");
            }

            return result;
        }

        /// <summary>
        /// Handle a pending <see cref="Account"/> approval/activation request.
        /// </summary>
        /// <param name="model">The model containing an <see cref="Account"/> approval/activation request.</param>
        /// <remarks>
        /// The success of the approval operation is stored in the <see cref="TempDataPendingAccountApprovalSuccessKey"/>
        /// Temporary Data entry.
        /// </remarks>
        private void HandlePendingAccountRequest(PendingAccountActionViewModel model)
        {
            // Temporary data indicating whether the operation was successful.
            // This is necessary as the method triggers a redirection elsewhere.
            TempData[TempDataPendingAccountApprovalSuccessKey] = false;

            if (ModelState.IsValid)
            {
                var targetAccount = GetRepository<Account>().Get(model.AccountId);
                var workflow = _accessRequestWorkflowFactory.GetWorkflowForAccount(targetAccount);

                var currentUser = GetCurrentUser();

                using (var transaction = GetRepository<Account>().BeginTransaction())
                {
                    try
                    {
                        switch (model.Action)
                        {
                            case AccountApprovalActionType.Approve:
                                workflow.Approve(currentUser, model.ActualRole);
                                break;
                            case AccountApprovalActionType.Activate:
                                workflow.Activate(currentUser, model.ActualRole);
                                break;
                            default:
                                throw new InvalidEnumArgumentException(nameof(model.Action), (int)model.Action, typeof(AccountApprovalActionType));
                        }

                        transaction.Commit();
                        TempData[TempDataPendingAccountApprovalSuccessKey] = true;
                    }
                    catch (SmtpException exception)
                    {
                        transaction.Rollback();

                        Logger.Fatal(exception.Message);
                        TempData[TempDataPendingAccountApprovalErrorKey] = "Unable to send email. If problems persist contact system support.";
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            else
            {
                TempData[TempDataPendingAccountApprovalErrorKey] = "Actual User Type is required.";
            }
        }

        /// <summary>
        /// Creates a <see cref="HttpCookie"/> for authentication.
        /// </summary>
        /// <param name="userName"><see cref="User.Email"/> to create the <see cref="HttpCookie"/> for.</param>
        private void CreateAuthCookie(string userName)
        {
            var user = GetUserFromDb(userName);
            var userSessionId = CreateUserSession(user);
            var dateIssued = DateTime.Now;
            var ticket = new FormsAuthenticationTicket(1, user.Email, dateIssued, dateIssued.Add(FormsAuthentication.Timeout), false, userSessionId.ToString());
            var cookie = new HttpCookie(
                FormsAuthentication.FormsCookieName,
                FormsAuthentication.Encrypt(ticket))
            {
                Expires = ticket.Expiration,
                HttpOnly = true
            };

            if (FormsAuthentication.CookieDomain != null)
            {
                cookie.Domain = FormsAuthentication.CookieDomain;
            }

            cookie.Path = FormsAuthentication.FormsCookiePath;
            Response.Cookies.Add(cookie);
        }

        /// <summary>
        /// Creates new <see cref="UserSession"/> for given <see cref="User"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to create <see cref="UserSession"/> for.</param>
        /// <returns>UserSessionId</returns>
        private int CreateUserSession(User user)
        {
            var dateIssued = DateTime.Now;
            var userSession = new UserSession()
            {
                User = user,
                CreatedDate = dateIssued,
                UpdatedDate = dateIssued
            };

            _userSessionService.Save(userSession);
            return userSession.Id;
        }

        /// <summary>
        /// Gets <see cref="User"/> for given username.
        /// </summary>
        /// <param name="userName"><see cref="User.Email"/> to get the <see cref="User"/> from database.</param>
        /// <returns><see cref="User"/> for given <see cref="User.Email"/>.</returns>
        private User GetUserFromDb(string userName)
        {
            var user = _userService.GetAll()
                .Where(userQuery => userQuery.Email == userName)
                .Single();
            return user;
        }

        /// <summary>
        /// Removed <see cref="UserSession"/> for current <see cref="User"/>.
        /// </summary>
        private void RemoveCurrentUserSession()
        {
            var identity = User.Identity as FormsIdentity;
            var sessionId = int.Parse(identity.Ticket.UserData);
            _userSessionService.Delete(sessionId);
        }
    }
}
