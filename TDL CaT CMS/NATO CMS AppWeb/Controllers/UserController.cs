using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.App.Web.Users.AspNet;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Services;
using Group = Nato.Cms.Models.Domain.Group;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with User actions and views.
    /// </summary>
    public class UserController : StandardMvcControllerBase<IUserRepository, UserViewModel, User, int>
    {
        /// <summary>
        /// The length of the creation token.
        /// </summary>
        private const int CREATION_TOKEN_LENGTH = 24;

        /// <summary>
        /// Repositories to use for DB access
        /// </summary>
        private readonly RepositoryFacade m_repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// MembershipService to use for working with ASP.NET memberships.
        /// </summary>
        private readonly IMembershipService m_membershipService = default(IMembershipService);

        /// <summary>
        /// ProfileService to use for working with ASP.NET profiles.
        /// </summary>
        private readonly IProfileService m_profileService = default(IProfileService);

        private IUrlService m_urlService = default(IUrlService);

        /// <summary>
        /// MailHandler to use to send mail messages.
        /// </summary>
        private IMailHandler m_mailHandler = default(IMailHandler);

        /// <summary>
        /// Logger to write messages to.
        /// </summary>
        private readonly ILogger m_logger = default(ILogger);

        /// <summary>
        /// Create a new AccountController and set repository members.
        /// </summary>
        /// <param name="repositoryFacade">Repositories to use for data access.</param>
        /// <param name="membershipService">Service to access ASP.NET membership data.</param>
        /// <param name="profileService">Service to access ASP.NET profile data.</param>
        public UserController(RepositoryFacade repositoryFacade, IMembershipService membershipService, IProfileService profileService, IUrlService urlService, IMailHandler mailHandler, ILogger logger)
            : base(repositoryFacade.UserRepository)
        {
            m_repositoryFacade = repositoryFacade;
            m_membershipService = membershipService;
            m_profileService = profileService;
            m_urlService = urlService;
            m_mailHandler = mailHandler;
            m_logger = logger;
        }

        /// <summary>
        /// Loads the Index view containing a list of Users.
        /// </summary>
        /// <returns>View containing User page.</returns>
        [RequireSuperUser]
        public ActionResult Index()
        {
            var users = PrimaryRepository.Get();
            return View("Index", users);
        }

        /// <summary>
        /// Get log on page
        /// </summary>
        /// <returns>A log on view.</returns>
        [AllowAnonymous]
        [RequireAnonymous]
        public ActionResult LogIn()
        {
            var model = new LogInViewModel();

            if (Convert.ToBoolean(TempData["requestAccessSuccess"]))
            {
                ViewBag.RequestAccessSuccess = true;
            }
            if (Convert.ToBoolean(TempData["CreateAccountSuccess"]))
            {
                ViewBag.CreateAccountSuccess = true;
            }

            return View(model);
        }

        /// <summary>
        /// Process a log on request
        /// </summary>
        /// <param name="model">The user details to authenticate with</param>
        /// <param name="returnUrl">The address to redirect to on success</param>
        /// <returns>Log on form on error, redirect otherwise</returns>
        [AllowAnonymous]
        [RequireAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogIn(LogInViewModel model, string returnUrl)
        {
            if (ModelState.IsValid && Membership.ValidateUser(model.UserName, model.Password))
            {
                var membershipUser = Membership.GetUser(model.UserName);
                if (!UserExistsInCmsDb(membershipUser.Email))
                {
                    ModelState.AddModelError("", "The provided credentials exists in SharePoint but do not exist in the CMS database.");
                    return View(model);
                }
                if (!UserHasCmsAccount(membershipUser.Email))
                {
                    ModelState.AddModelError("", "The provided credentials has no active group accounts.");
                    return View(model);
                }

                var spAuthCookie = SharePointHelper.GetAuthCookie(model.UserName, model.Password, m_logger);
                Session.Add(SharePointHelper.COOKIE_SESSION_VARIABLE, spAuthCookie);

                FormsAuthentication.SetAuthCookie(model.UserName, model.RememberMe);
                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            // If we got this far, something failed, redisplay form
            ModelState.AddModelError("", "Incorrect user name or password.");
            return View(model);
        }

        /// <summary>
        /// Log a user off
        /// </summary>
        /// <returns>Redirect to log on page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            Session.Clear();

            return RedirectToAction("LogIn", "User");
        }

        /// <summary>
        /// Gets a list of pending group accounts that the currently logged in user can accept/deny.
        /// </summary>
        /// <returns>View containing list of pending accounts.</returns>
        public ActionResult Pending()
        {
            var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);

            var groupsWithHoDRole = currentUser.GetGroupsWithRole(Account.Roles.HeadOfDelegation);
            var pendingHoDAccounts = GetAccountsInGroupsWithStatus(groupsWithHoDRole, Account.AccountStatus.AwaitingHoDApproval, currentUser.Nationality);

            var groupsWithManagerRole = currentUser.GetGroupsWithRole(Account.Roles.Manager);
            var pendingManagerAccounts = GetAccountsInGroupsWithStatus(groupsWithManagerRole, Account.AccountStatus.AwaitingManagerApproval);

            var pendingSupportStaffApprovals = GetPendingSupportStaff(currentUser);

            var model = new PendingAccountsViewModel(pendingHoDAccounts, pendingManagerAccounts, pendingSupportStaffApprovals);
            model.UserTypes = EnumHelper.GetSelectListWithOnlyAttributes<Account.Roles>(typeof(ShowOnRequestAccessPageAttribute));
            return View("Pending", model);
        }

        /// <summary>
        /// Gets a list of pending support staff that the passed user can activate.
        /// </summary>
        /// <param name="currentUser">The user who can activate the requests.</param>
        /// <returns>List of Support Staff manager accounts that are pending activation.</returns>
        private List<Account> GetPendingSupportStaff(SystemUser currentUser)
        {
            var pendingSupportStaffApprovals = new List<Account>();

            if (currentUser.AssociatedBody != null && !currentUser.SuperUser)
            {
                pendingSupportStaffApprovals.AddRange(m_repositoryFacade.AccountRepository.Get()
                    .Where(account =>
                        account.Status == Account.AccountStatus.AwaitingSupportStaffActivation
                        && account.User.AssociatedBody != null
                        && account.User.AssociatedBody.Id == currentUser.AssociatedBody.Id)
                    .ToList());
            }

            if (currentUser.SuperUser)
            {
                pendingSupportStaffApprovals.AddRange(m_repositoryFacade.AccountRepository.Get()
                    .Where(account =>
                        account.Status == Account.AccountStatus.AwaitingSupportStaffActivation
                        && account.User.AssociatedBody != null
                        && !(m_repositoryFacade.AccountRepository.Get()
                            .Where(acc =>
                                acc.Status == Account.AccountStatus.Activated
                                && acc.User.AssociatedBody != null
                                && acc.User.AssociatedBody.Id == account.User.AssociatedBody.Id)
                            .Select(acc => acc.User.AssociatedBody.Id)
                            .Any()
                        )
                    ));
            }

            return pendingSupportStaffApprovals;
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

            if (ModelState.IsValid)
            {
                var targetAccount = m_repositoryFacade.AccountRepository.Get(model.AccountId);

                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);

                if (targetAccount.Status == Account.AccountStatus.AwaitingHoDApproval
                    && currentUser.UserHasRoleInGroup(Account.Roles.HeadOfDelegation, targetAccount.Group)
                    && model.Action == PendingAccountActionViewModel.PendingAction.Approve)
                {
                    using (var transaction = m_repositoryFacade.AccountRepository.BeginTransaction())
                    {
                        try
                        {
                            targetAccount.Role = model.ActualRole;
                            targetAccount.ApprovedByHoD = true;
                            targetAccount.Status = Account.AccountStatus.AwaitingManagerApproval;
                            m_repositoryFacade.AccountRepository.Save(targetAccount);

                            var usersToNotify = GetGroupManagers(targetAccount.Group);
                            foreach (var userToNotify in usersToNotify)
                            {
                                NotificationService.CreateNotification(m_repositoryFacade.NotificationRepository, m_mailHandler, m_urlService,
                                userToNotify.CmsUser, Notification.Categories.Action,
                                String.Format("A Head of Delegation has approved {0} {1}'s access request for the group {2}. A manager must now approve or reject the access request.",
                                    targetAccount.User.FirstName, targetAccount.User.LastName, targetAccount.Group.Name),
                                "User", "Pending");
                            }

                            transaction.Commit();
                            TempData["ApprovalSuccess"] = true;
                        }
                        catch (Exception ex)
                        {
                            TempData["ApprovalError"] = ex.Message;
                            transaction.Rollback();
                        }
                    }
                }
                else if (targetAccount.Status == Account.AccountStatus.AwaitingManagerApproval
                         && currentUser.UserHasRoleInGroup(Account.Roles.Manager, targetAccount.Group)
                         && model.Action == PendingAccountActionViewModel.PendingAction.Approve)
                {
                    using (var transaction = m_repositoryFacade.AccountRepository.BeginTransaction())
                    {
                        try
                        {
                            targetAccount.ApprovedByManager = true;

                            if (targetAccount.ApprovedByHoD == false)
                            {
                                targetAccount.Role = model.ActualRole;
                            }

                            var systemUser = SystemUser.GetByUser(targetAccount.User, m_membershipService,
                                m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);

                            if (!systemUser.HasLoginCredentials())
                            {
                                var creationToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

                                systemUser.CmsUser.CreationToken = creationToken;
                                systemUser.SaveChanges();

                                var urlHelper = new UrlHelper(HttpContext.Request.RequestContext);
                                var creationLink = urlHelper.Action("CreateFromEmailVerification", "User", new { token = creationToken }, "https");

                                var email = m_mailHandler.NewMailMessageFromSystem(systemUser.Email, systemUser.AdditionalEmail);
                                email.Subject = "Activate CMS Account";
                                email.Body = String.Format(
                                    "Your request for access to the {0} group has been approved. You can finish creating your account using the following link: {1}",
                                    targetAccount.Group.Name, creationLink
                                );
                                m_mailHandler.SendMessage(email);

                                targetAccount.Status = Account.AccountStatus.AwaitingUserCreation;
                            }
                            else
                            {
                                NotificationService.CreateNotification(m_repositoryFacade.NotificationRepository, m_mailHandler, m_urlService,
                                systemUser.CmsUser, Notification.Categories.Information,
                                String.Format("Your request for access to the {0} group has been approved and activated. You can now access the group in the CMS.",
                                    targetAccount.Group.Name),
                                "Group", "Manage/" + targetAccount.GroupId);

                                targetAccount.Status = Account.AccountStatus.Activated;
                            }

                            m_repositoryFacade.AccountRepository.Save(targetAccount);
                            transaction.Commit();
                            TempData["ApprovalSuccess"] = true;
                        }
                        catch (Exception ex)
                        {
                            TempData["ApprovalError"] = ex.Message;
                            transaction.Rollback();
                        }
                    }
                }
                else if (GetPendingSupportStaff(currentUser).Contains(targetAccount))
                {
                    using (var transaction = m_repositoryFacade.AccountRepository.BeginTransaction())
                    {
                        try
                        {
                            targetAccount.ApprovedByManager = true;

                            var systemUser = SystemUser.GetByUser(targetAccount.User, m_membershipService,
                                m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);

                            if (!systemUser.HasLoginCredentials())
                            {
                                var creationToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

                                systemUser.CmsUser.CreationToken = creationToken;
                                systemUser.SaveChanges();

                                var urlHelper = new UrlHelper(HttpContext.Request.RequestContext);
                                var creationLink = urlHelper.Action("CreateFromEmailVerification", "User", new { token = creationToken }, "https");

                                var email = m_mailHandler.NewMailMessageFromSystem(systemUser.Email, systemUser.AdditionalEmail);
                                email.Subject = "Activate CMS Account";
                                email.Body = String.Format(
                                    "Your request for access to a support staff group has been activated. You can finish creating your account using the following link: {1}",
                                    targetAccount.Group.Name, creationLink
                                );
                                m_mailHandler.SendMessage(email);

                                targetAccount.Status = Account.AccountStatus.AwaitingUserCreation;
                            }
                            else
                            {
                                NotificationService.CreateNotification(m_repositoryFacade.NotificationRepository, m_mailHandler, m_urlService,
                                systemUser.CmsUser, Notification.Categories.Information,
                                String.Format("Your request for access to a support staff group has been activated. You can now access the group in the CMS.",
                                    targetAccount.Group.Name),
                                "Group", "Manage/" + targetAccount.GroupId);

                                targetAccount.Status = Account.AccountStatus.Activated;
                            }

                            m_repositoryFacade.AccountRepository.Save(targetAccount);
                            transaction.Commit();
                            TempData["ApprovalSuccess"] = true;
                        }
                        catch (Exception ex)
                        {
                            TempData["ApprovalError"] = ex.Message;
                            transaction.Rollback();
                        }
                    }
                }
            }
            else
            {
                TempData["ApprovalError"] = "Actual User Type is required.";
            }

            result = RedirectToAction("Pending", "User");
            return result;
        }

        /// <summary>
        /// Gets the RequestAccess view model with the SelectLists filled with database data.
        /// </summary>
        /// <param name="model">The view model containing SelectLists to populate.</param>
        /// <returns>AccessRequestViewModel with populated SelectLists.</returns>
        private UserViewModel GetModelWithPopulatedSelectLists(UserViewModel model)
        {
            model.Titles = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get()
                .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Title)
                .OrderBy(title => title.Name), "Id", "Name");
            model.Ranks = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get()
                .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Rank)
                .OrderBy(title => title.Name), "Id", "Name");

            model.Nations = new SelectList(m_repositoryFacade.ParticipatingEntityRepository.Get<Nation>().OrderBy(nation => nation.Name), "Id", "Name");

            return model;
        }

        /// <summary>
        /// Shows the details of the passed user.
        /// </summary>
        /// <param name="id">Database ID of the user to get the details for.</param>
        /// <returns>View containing the users details.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Details(int id)
        {
            ActionResult result;

            try
            {
                var user = m_repositoryFacade.UserRepository.Get(id);

                var viewModel = new UserViewModel
                {
                    AddressLine1 = user.AddressLine1,
                    AdditionalEmail = user.AdditionalEmail,
                    City = user.City,
                    CountryId = user.Country.Id,
                    Email = user.Email,
                    Fax = user.Fax,
                    FirstName = user.FirstName,
                    AddressLine2 = user.AddressLine2,
                    Id = user.Id,
                    LastName = user.LastName,
                    NationId = user.Nationality.Id,
                    NsnDsn = user.NsnDsn,
                    Organisation = user.Organisation,
                    Phone = user.Phone,
                    Position = user.Position,
                    RankId = user.NatoRankTitle.Id,
                    RankTitleId = user.NatoRankTitle.Id,
                    State = user.State,
                    Status = user.Status,
                    AddressLine3 = user.AddressLine3,
                    SubStatus = user.SubStatus,
                    TitleId = user.NatoRankTitle.Id,
                    ZipCode = user.ZipCode,
                    RankTitle = user.NatoRankTitle.Name,
                    Nationality = user.Nationality.Name
                };
                viewModel = GetModelWithPopulatedSelectLists(viewModel);

                var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);
                if (currentUser.CmsUser.Id == viewModel.Id)
                {
                    ViewBag.ShowEditButton = true;
                }

                result = View("Details", viewModel);
            }
            catch (EntityNotFoundException ex)
            {
                var error = new ErrorAlertView
                {
                    Title = "User not found",
                    Message = "The requested user could not be found.",
                    Description = ex.Message
                };

                result = error.ErrorViewResult;
            }

            return result;
        }

        /// <summary>
        /// Gets the RankTitleId from RankId or TitleId, depending on which was selected.
        /// </summary>
        /// <param name="model">Request Access data to get the ID from.</param>
        /// <returns>The RankTitleId from the passed view model.</returns>
        private int GetRankTitleId(UserViewModel model)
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
        /// Processes the update form to change a users details.
        /// </summary>
        /// <param name="model">View model containg the data from the form.</param>
        /// <returns>Redirect to the users detail page with message if successful, update form with errors otherwise.</returns>
        [HttpPost]
        [RequireUserIsCurrent("id")]
        public override ActionResult Update(UserViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var user = SystemUser.GetUserByCmsId(model.Id, m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);

                    //Prevent user from changing their own nationality by resetting it to their current nationality.
                    model.NationId = user.Nationality.Id;

                    user = UpdateUser(user, model);
                    user.SaveChanges();

                    TempData["UpdateSuccess"] = true;
                    result = RedirectToAction("Details", "User", new { id = model.Id });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    result = View("Update", model);
                }
            }
            else
            {
                result = View("Update", model);
            }

            return result;
        }

        /// <summary>
        /// Updates the variables in the passed SystemUser using data within the passed User view model.
        /// </summary>
        /// <param name="user">The SystemUser to update.</param>
        /// <param name="model">The view model containing the new data for the user.</param>
        private SystemUser UpdateUser(SystemUser user, UserViewModel model)
        {
            var rankTitleId = GetRankTitleId(model);
            var rankOrTitle = m_repositoryFacade.NatoRankTitleRepository.Get(rankTitleId);

            var nationality = m_repositoryFacade.ParticipatingEntityRepository.Get<Nation>(model.NationId);
            var country = m_repositoryFacade.ParticipatingEntityRepository.Get<Nation>(model.CountryId);

            user.Status = model.Status.Value;
            user.SubStatus = model.SubStatus;

            user.NatoRankTitle = rankOrTitle;
            user.LastName = model.LastName;
            user.FirstName = model.FirstName;
            user.Nationality = nationality;

            user.Organisation = model.Organisation;
            user.Position = model.Position;

            user.Email = model.Email;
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

            return user;
        }

        /// <summary>
        /// Gets a view to create an account using an emailed creation token.
        /// </summary>
        /// <param name="token">The creation token from the email sent to the user.</param>
        /// <returns>View with form to create account.</returns>
        [HttpGet]
        [AllowAnonymous]
        [RequireAnonymous]
        public ActionResult CreateFromEmailVerification(string token)
        {
            if (!CheckCreationTokenFormat(token))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var creatingUser = SystemUser.GetByCreationToken(token, m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);
            if (creatingUser == null)
            {
                return HttpNotFound();
            }

            var model = new CreateAccountViewModel
            {
                CreationToken = token,
                UserName = MembershipUserHelper.GetUniqueUsername(creatingUser.LastName, creatingUser.FirstName, m_membershipService)
            };

            return View("CreateFromEmailVerification", model);
        }

        /// <summary>
        /// Proccess a request to create an account from an emailed creation token
        /// </summary>
        /// <param name="model">The data submitted from the user.</param>
        /// <returns>Redirect to LogIn page with message on success. View with errors on failure.</returns>
        [HttpPost]
        [AllowAnonymous]
        [RequireAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult CreateFromEmailVerification(CreateAccountViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var systemUser = SystemUser.GetByCreationToken(model.CreationToken, m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);
                    systemUser.CreateMembershipUser(model.NewPassword, m_membershipService, m_profileService);

                    //TODO: Use actual site permissions once groups/roles are ready instead of adding to whole site as a owner.
                    SharePointAdmin.AddUserToSiteAsOwner(systemUser.UserName);

                    TempData["CreateAccountSuccess"] = true;
                    result = RedirectToAction("LogIn", "User");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                    result = View("CreateFromEmailVerification", model);
                }
            }
            else
            {
                result = View("CreateFromEmailVerification", model);
            }

            return result;
        }

        [HttpGet]
        [RequireUserIsCurrent("id")]
        public override ActionResult Update(int id)
        {
            return base.Update(id);
        }

        /// <summary>
        /// Gets a form to reject a pending account.
        /// </summary>
        /// <param name="id">The ID of the account to reject.</param>
        /// <returns>View with a reject form.</returns>
        [HttpGet]
        public ActionResult PendingReject(int id)
        {
            var result = default(ActionResult);

            var account = m_repositoryFacade.AccountRepository.Get(id);

            if (account == null)
            {
                result = HttpNotFound();
            }
            else if (!CurrentUserCanApproveOrRejectAccount(account) || !AccountIsAwaitingApproval(account))
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            else
            {
                var model = new AccountRejectionViewModel
                {
                    Account = account,
                    AccountId = account.Id
                };

                result = View("PendingReject", model);
            }

            return result;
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
                using (var transaction = m_repositoryFacade.AccountRepository.BeginTransaction())
                {
                    try
                    {
                        var account = m_repositoryFacade.AccountRepository.Get(model.AccountId);
                        model.Account = account;

                        if (account == null)
                        {
                            throw new EntityNotFoundException();
                        }

                        if (!CurrentUserCanApproveOrRejectAccount(account) || !AccountIsAwaitingApproval(account))
                        {
                            throw new UnauthorizedAccessException("Current user cannot reject this account.");
                        }

                        var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);

                        var accountRejection = new AccountRejection
                        {
                            Account = account,
                            Reason = model.Reason,
                            Rejector = currentUser.CmsUser,
                            RejectorRole = currentUser.GetRoleInGroup(account.Group)
                        };
                        m_repositoryFacade.AccountRejectionRepository.Save(accountRejection);

                        account.Status = Account.AccountStatus.Rejected;
                        account.AccountRejection = accountRejection;
                        m_repositoryFacade.AccountRepository.Save(account);

                        var email = m_mailHandler.NewMailMessageFromSystem(account.User.Email, account.User.AdditionalEmail);
                        email.Subject = "CMS Account Rejected";
                        email.Body = String.Format(
                            "Your request for access to the {0} group has been rejected by a group {1}. The reason was:" + Environment.NewLine + "{2}",
                            account.Group.Name, accountRejection.RejectorRole, accountRejection.Reason
                        );
                        m_mailHandler.SendMessage(email);

                        transaction.Commit();

                        TempData["RejectionSuccess"] = true;
                        result = RedirectToAction("Pending");
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Checks to see if the currently logged in user has permission to approve or reject the passed account.
        /// </summary>
        /// <param name="account">The account to check.</param>
        /// <returns>True if user can approve/reject account, false otherwise.</returns>
        private bool CurrentUserCanApproveOrRejectAccount(Account account)
        {
            var canApproveRejectAccount = false;

            var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);

            if (account.Status == Account.AccountStatus.AwaitingHoDApproval
                && currentUser.UserHasRoleInGroup(Account.Roles.HeadOfDelegation, account.Group))
            {
                canApproveRejectAccount = true;
            }
            else if (account.Status == Account.AccountStatus.AwaitingManagerApproval
                && currentUser.UserHasRoleInGroup(Account.Roles.Manager, account.Group))
            {
                canApproveRejectAccount = true;
            }
            else if (GetPendingSupportStaff(currentUser).Contains(account))
            {
                canApproveRejectAccount = true;
            }

            return canApproveRejectAccount;
        }

        /// <summary>
        /// Checks to see if the passed account is awaiting approval from a HoD or Manager.
        /// </summary>
        /// <param name="account">The account to check.</param>
        /// <returns>True if the account is awaiting approval, false otherwise.</returns>
        private bool AccountIsAwaitingApproval(Account account)
        {
            var awaitingApproval = default(bool);

            switch (account.Status)
            {
                case Account.AccountStatus.AwaitingHoDApproval:
                case Account.AccountStatus.AwaitingManagerApproval:
                case Account.AccountStatus.AwaitingSupportStaffActivation:
                    awaitingApproval = true;
                    break;
                default:
                    awaitingApproval = false;
                    break;
            }

            return awaitingApproval;
        }

        /// <summary>
        /// Checks to see if the passed creation token is in a correct format.
        /// </summary>
        /// <param name="token">The token to check.</param>
        /// <returns>True if token is in a valid format, false otherwise.</returns>
        private static bool CheckCreationTokenFormat(string token)
        {
            return token != null && token.Length == CREATION_TOKEN_LENGTH;
        }

        /// <summary>
        /// Converts a User entity object from the database to a UserDetailsViewModel.
        /// </summary>
        /// <param name="entity">The user entity from the database.</param>
        /// <returns>UserDetailsViewModel from passed entity.</returns>
        private UserViewModel ConvertToDetailsViewModel(User entity)
        {
            var groupAccounts = m_repositoryFacade.AccountRepository.Get().Where(account => Equals(account.User, entity))
                .Select(account => new AccountViewModel
                {
                    Id = account.Id,
                    Group = account.Group.Name,
                    Status = account.Status,
                    Role = account.Role,
                    ApprovedByHeadOfDelegation = account.ApprovedByHoD,
                    ApprovedByManager = account.ApprovedByManager
                });

            var detailsViewModel = new UserViewModel
            {
                Id = entity.Id,
                RankTitle = entity.NatoRankTitle.Name,
                LastName = entity.LastName,
                FirstName = entity.FirstName,
                NsnDsn = entity.NsnDsn,
                Organisation = entity.Organisation,
                Position = entity.Position,
                Email = entity.Email,
                AdditionalEmail = entity.AdditionalEmail,
                Phone = entity.Phone,
                Fax = entity.Fax,
                Nationality = entity.Nationality.Name,
                AddressLine1 = entity.AddressLine1,
                AddressLine2 = entity.AddressLine2,
                AddressLine3 = entity.AddressLine3,
                City = entity.City,
                State = entity.State,
                ZipCode = entity.ZipCode,
                CountryId = entity.Country.Id
            };

            return detailsViewModel;
        }

        /// <summary>
        /// Convert a UserViewModel to a User entity for database interactions.
        /// </summary>
        /// <param name="viewModel">The view model to convert to a domain model.</param>
        /// <returns>Domain model of the passed UserViewModel.</returns>
        protected override User ConvertToDomainModel(UserViewModel viewModel)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Converts a User entity from the DB to a UserViewModel object.
        /// </summary>
        /// <param name="entity">The user entity from the DB to convert.</param>
        /// <returns>View model of the User entity.</returns>
        protected override UserViewModel ConvertToViewModel(User entity)
        {
            var rankId = default(int);
            var titleId = default(int);

            if (entity.NatoRankTitle.RankOrTitle == NatoRankTitle.RankTitle.Rank)
            {
                rankId = entity.NatoRankTitle.Id;
            }
            else
            {
                titleId = entity.NatoRankTitle.Id;
            }

            var viewModel = new UserViewModel
            {
                Id = entity.Id,

                FirstName = entity.FirstName,
                LastName = entity.LastName,

                RankId = rankId,
                TitleId = titleId,

                NationId = entity.Nationality.Id,

                NsnDsn = entity.NsnDsn,

                Organisation = entity.Organisation,
                Position = entity.Position,

                Email = entity.Email,
                AdditionalEmail = entity.AdditionalEmail,

                Phone = entity.Phone,
                Fax = entity.Fax,

                AddressLine1 = entity.AddressLine1,
                AddressLine2 = entity.AddressLine2,
                AddressLine3 = entity.AddressLine3,
                City = entity.City,
                State = entity.State,
                ZipCode = entity.ZipCode,
                CountryId = entity.Country.Id
            };

            return viewModel;
        }

        /// <summary>
        /// Gets a list of accounts in a group with the passed status.
        /// </summary>
        /// <param name="group">The groups the accounts should match.</param>
        /// <param name="status">The status the accounts have.</param>
        /// <param name="nationality">The nationality of the users to return. If null users of all nationalities will be returned.</param>
        /// <returns>List of accounts matching passed parameters.</returns>
        private List<Account> GetAccountsInGroupsWithStatus(IEnumerable<Group> group, Account.AccountStatus status, Nation nationality = null)
        {
            var accounts = m_repositoryFacade.AccountRepository.Get().Where(account =>
                group.Contains(account.Group)
                && account.Status == status);

            if (nationality != null)
            {
                accounts = accounts.Where(account =>
                    Equals(account.User.Nationality, nationality));
            }

            return accounts.ToList();
        }

        /// <summary>
        /// Gets the managers of the passed group.
        /// </summary>
        /// <param name="group">The group to get managers for.</param>
        /// <returns>List of SystemUsers for group managers.</returns>
        private List<SystemUser> GetGroupManagers(Group group)
        {
            var groupManagerAccounts = m_repositoryFacade.AccountRepository.Get().Where(account =>
                account.Role == Account.Roles.Manager
                && Equals(account.Group, group)
                && account.Status == Account.AccountStatus.Activated);

            var managerList = ConvertAccountEnumToSystemUserList(groupManagerAccounts);
            return managerList;
        }

        /// <summary>
        /// Converts an IEnumerable of Account to a List of SystemUser.
        /// </summary>
        /// <param name="accounts">The accounts to convert.</param>
        /// <returns>List of SystemUser accounts.</returns>
        private List<SystemUser> ConvertAccountEnumToSystemUserList(IEnumerable<Account> accounts)
        {
            var userList = new List<SystemUser>();

            foreach (var account in accounts)
            {
                var systemUser = SystemUser.GetByUser(account.User, m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);
                userList.Add(systemUser);
            }

            return userList;
        }

        /// <summary>
        /// Gets the Head of Delegation of the passed nation within the passed group.
        /// </summary>
        /// <param name="group">The group the nation belongs to.</param>
        /// <param name="nation">The nation the HoD belongs to.</param>
        /// <returns>SystemUser containing the HoDs account or null if HoD is not found.</returns>
        private List<SystemUser> GetGroupNationHoD(Group group, Nation nation)
        {
            var accountsOfHoD = m_repositoryFacade.AccountRepository.Get().Where(account =>
                account.Role == Account.Roles.HeadOfDelegation
                && Equals(account.Group, group)
                && Equals(account.User.Nationality, nation)
                && account.Status == Account.AccountStatus.Activated);

            var listOfHoD = ConvertAccountEnumToSystemUserList(accountsOfHoD);
            return listOfHoD;
        }

        /// <summary>
        /// Runs on successful New action. Redirect user to Index.
        /// </summary>
        /// <param name="model">The model to use to generate any views.</param>
        /// <returns>Redirect to index.</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(UserViewModel model)
        {
            return RedirectToAction("Login");
        }

        /// <summary>
        /// Runs before returning the New view. Populates the select lists with DB data.
        /// </summary>
        /// <param name="model">The view model to populate the view with.</param>
        /// <returns>View of the New page.</returns>
        protected override ActionResult PrepareNewView(UserViewModel model)
        {
            model = GetModelWithPopulatedSelectLists(model);
            return View(model);
        }

        /// <summary>
        /// Runs on successful Update action. Redirect user to Index.
        /// </summary>
        /// <param name="model">The model to use to generate any views.</param>
        /// <returns>Redirect to index.</returns>
        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(UserViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Runs before returning the Update view. Populates select lists with DB data.
        /// </summary>
        /// <param name="model">The view model that should be used to generate the view.</param>
        /// <returns>View of the update page.</returns>
        protected override ActionResult PrepareUpdateView(UserViewModel model)
        {
            ActionResult result;

            var user = m_repositoryFacade.UserRepository.Get(model.Id);

            if (user == null)
            {
                result = HttpNotFound();
            }
            else
            {
                var viewModel = new UserViewModel
                {
                    AddressLine1 = user.AddressLine1,
                    AdditionalEmail = user.AdditionalEmail,
                    City = user.City,
                    CountryId = user.Country.Id,
                    Email = user.Email,
                    Fax = user.Fax,
                    FirstName = user.FirstName,
                    AddressLine2 = user.AddressLine2,
                    Id = user.Id,
                    LastName = user.LastName,
                    NationId = user.Nationality.Id,
                    NsnDsn = user.NsnDsn,
                    Organisation = user.Organisation,
                    Phone = user.Phone,
                    Position = user.Position,
                    RankId = user.NatoRankTitle.Id,
                    RankTitleId = user.NatoRankTitle.Id,
                    State = user.State,
                    Status = user.Status,
                    AddressLine3 = user.AddressLine3,
                    SubStatus = user.SubStatus,
                    TitleId = user.NatoRankTitle.Id,
                    ZipCode = user.ZipCode
                };
                viewModel = GetModelWithPopulatedSelectLists(viewModel);
                result = View("Update", viewModel);
            }

            return result;
        }

        /// <summary>
        /// Checks to see if a user exists in the CMS database.
        /// </summary>
        /// <param name="email">The email address of the user to look for.</param>
        /// <returns>True if user exists, false otherwise</returns>
        private bool UserExistsInCmsDb(string email)
        {
            const int ONE_USER = 1;
            return m_repositoryFacade.UserRepository.Get().Count(user => user.Email == email) == ONE_USER;
        }

        /// <summary>
        /// Checks to make sure the passed email has at least one active group account.
        /// </summary>
        /// <param name="email">The email address to look for.</param>
        /// <returns>True if the user has at least one active account, false otherwise.</returns>
        private bool UserHasCmsAccount(string email)
        {
            const int ONE_ACCOUNT = 1;

            var targetUser = m_repositoryFacade.UserRepository.Get().First(user => user.Email == email);
            var userAccountCount = m_repositoryFacade.AccountRepository.Get()
                    .Count(account => account.Status == Account.AccountStatus.Activated && Equals(account.User, targetUser));

            return userAccountCount >= ONE_ACCOUNT;
        }

        protected override ActionResult PrepareDeleteView(UserViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override RedirectToRouteResult PrepareDeleteActionSuccessRedirect(UserViewModel model)
        {
            throw new NotImplementedException();
        }
    }
}