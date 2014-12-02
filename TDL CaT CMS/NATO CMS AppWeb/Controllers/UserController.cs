using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.App.Web.Users.AspNet;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Web.Security;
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

        /// <summary>
        /// Create a new AccountController and set repository members.
        /// </summary>
        /// <param name="repositoryFacade">Repositories to use for data access.</param>
        /// <param name="membershipService">Service to access ASP.NET membership data.</param>
        /// <param name="profileService">Service to access ASP.NET profile data.</param>
        public UserController(RepositoryFacade repositoryFacade, IMembershipService membershipService, IProfileService profileService)
            : base(repositoryFacade.UserRepository)
        {
            m_repositoryFacade = repositoryFacade;
            m_membershipService = membershipService;
            m_profileService = profileService;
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

                var spAuthCookie = SharePointHelper.GetAuthCookie(model.UserName, model.Password);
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
        /// Get the registration form for a new user.
        /// </summary>
        /// <returns>View containing registration form.</returns>
        [AllowAnonymous]
        [RequireAnonymous]
        [HttpGet]
        public ActionResult RequestAccess()
        {
            var model = GetModelWithPopulatedSelectLists(new UserViewModel());

            return View(model);
        }

        /// <summary>
        /// Processes a request access form.
        /// </summary>
        /// <param name="model">View model to process.</param>
        /// <returns>Redirect to index on success with TempData. Reload RequestAccess view on failure.</returns>
        [AllowAnonymous]
        [RequireAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RequestAccess(UserViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                using (var transaction = m_repositoryFacade.UserRepository.BeginTransaction())
                {
                    try
                    {
                        var requestingUserEntity = ConvertToDomainModel(model);
                        m_repositoryFacade.UserRepository.Save(requestingUserEntity);

                        var requestedGroup = m_repositoryFacade.GroupRepository.Get(model.GroupId);

                        var usersToNotify = GetGroupNationHoD(requestedGroup, requestingUserEntity.Nationality);
                        var requestedAccountStatus = Account.AccountStatus.AwaitingHoDApproval;

                        if (!usersToNotify.Any())
                        {
                            //The selected nation doesn't have a HoD in this group. Bypass and go straight to managers.
                            usersToNotify = GetGroupManagers(requestedGroup);
                            requestedAccountStatus = Account.AccountStatus.AwaitingManagerApproval;

                            if (!usersToNotify.Any())
                            {
                                //No HoDs or Managers were found
                                throw new Exception("No Head of Delegate or Managers were found for the selected group and nationality.");
                            }
                        }

                        if (!EnumHelper.CheckIfAttributeExistsOnValue<Account.Roles>(model.UserType, typeof(ShowOnRequestAccessPageAttribute)))
                        {
                            throw new Exception("Selected user type is not available when requesting access.");
                        }

                        var requestedAccount = new Account
                        {
                            User = requestingUserEntity,
                            Group = requestedGroup,
                            Status = requestedAccountStatus,
                            Role = model.UserType
                        };
                        m_repositoryFacade.AccountRepository.Save(requestedAccount);

                        foreach (var userToNotify in usersToNotify)
                        {
                            NotificationHelper.CreateNotification(m_repositoryFacade.NotificationRepository,
                                userToNotify.CmsUser,
                                String.Format("A new access request for the group {0} has been submitted by {1} {2}.",
                                    requestedGroup.Name, model.FirstName, model.LastName),
                                "User", "Pending");
                        }

                        transaction.Commit();
                        TempData["requestAccessSuccess"] = true;

                        view = PrepareNewActionSuccessRedirect(model);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        view = PrepareNewView(model);
                        ModelState.AddModelError("", ex.Message);
                    }
                }
            }
            else
            {
                view = PrepareNewView(model);
            }

            return view;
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

            var model = new PendingAccountsViewModel(pendingHoDAccounts, pendingManagerAccounts);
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
                            targetAccount.ApprovedByHoD = true;
                            targetAccount.Status = Account.AccountStatus.AwaitingManagerApproval;
                            m_repositoryFacade.AccountRepository.Save(targetAccount);

                            var usersToNotify = GetGroupManagers(targetAccount.Group);
                            foreach (var userToNotify in usersToNotify)
                            {
                                NotificationHelper.CreateNotification(m_repositoryFacade.NotificationRepository,
                                userToNotify.CmsUser,
                                String.Format("A Head of Delegation has approved {0} {1}'s access request for the group {2}. A manager must now approve or reject the access request.",
                                    targetAccount.User.FirstName, targetAccount.User.LastName, targetAccount.Group.Name),
                                "User", "Pending");
                            }

                            transaction.Commit();
                            TempData["ApprovalSuccess"] = true;
                        }
                        catch (Exception ex)
                        {
                            TempData["ApprovalErrorMessage"] = ex.Message;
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

                            var systemUser = SystemUser.GetByUser(targetAccount.User, m_membershipService,
                                m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);

                            if (!systemUser.HasLoginCredentials())
                            {
                                var creationToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                                
                                systemUser.CmsUser.CreationToken = creationToken;
                                systemUser.SaveChanges();

                                var urlHelper = new UrlHelper(HttpContext.Request.RequestContext);
                                var creationLink = urlHelper.Action("CreateFromEmailVerification", "User", new { token = creationToken }, "https");

                                var email = EmailHelper.NewMailMessageFromSystem(systemUser.Email, systemUser.AdditionalEmail);
                                email.Subject = "Activate CMS Account";
                                email.Body = String.Format(
                                    "Your request for access to the {0} group has been approved. You can finish creating your account using the following link: {1}",
                                    targetAccount.Group.Name, creationLink
                                );
                                EmailHelper.SendMessage(email);

                                targetAccount.Status = Account.AccountStatus.Activated;
                                m_repositoryFacade.AccountRepository.Save(targetAccount);
                            }

                            transaction.Commit();
                            TempData["ApprovalSuccess"] = true;
                        }
                        catch (Exception ex)
                        {
                            TempData["ApprovalErrorMessage"] = ex.Message;
                            transaction.Rollback();
                        }
                    }
                }

                result = RedirectToAction("Pending", "User");
            }

            return result;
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

            var user = m_repositoryFacade.UserRepository.Get(id);

            if (user == null)
            {
                result = HttpNotFound();
            }
            else
            {
                result = View("Details", ConvertToDetailsViewModel(user));
            }

            return result;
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
                    SharePointAdmin.AddUserToSiteAsOwner(systemUser.MembershipUser.UserName);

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

                        var currentUser = SystemUser.GetCurrentUser(m_membershipService, m_profileService, m_repositoryFacade.UserRepository,m_repositoryFacade.AccountRepository);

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

                        var email = EmailHelper.NewMailMessageFromSystem(account.User.Email, account.User.AdditionalEmail);
                        email.Subject = "CMS Account Rejected";
                        email.Body = String.Format(
                            "Your request for access to the {0} group has been rejected by a group {1}. The reason was:" + Environment.NewLine + "{2}",
                            account.Group.Name, accountRejection.RejectorRole, accountRejection.Reason
                        );
                        EmailHelper.SendMessage(email);

                        transaction.Commit();

                        TempData["RejectionSuccess"] = true;
                        result = RedirectToAction("Pending");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", ex.Message);
                        result = View("PendingReject", model);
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
            else if(account.Status == Account.AccountStatus.AwaitingManagerApproval
                && currentUser.UserHasRoleInGroup(Account.Roles.Manager, account.Group))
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
        private UserDetailsViewModel ConvertToDetailsViewModel(User entity)
        {
            var groupAccounts = m_repositoryFacade.AccountRepository.Get().Where(account => Equals(account.User, entity)).ToList();

            var detailsViewModel = new UserDetailsViewModel
            {
                Id = entity.Id,
                NatoRankTitle = entity.NatoRankTitle.Name,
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
                Service = entity.Service.Name,
                AdditionalAddressInfo = entity.AdditionalAddressInfo,
                HouseNo = entity.HouseNo,
                Street = entity.Street,
                City = entity.City,
                State = entity.State,
                ZipCode = entity.ZipCode,
                CountryId = entity.Country.Id,
                GroupAccounts = groupAccounts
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
            var user = new User(viewModel.Id);

            var rankOrTitle = m_repositoryFacade.NatoRankTitleRepository.Get(viewModel.NatoRankTitleId);
            user.NatoRankTitle = rankOrTitle;

            user.FirstName = viewModel.FirstName;
            user.LastName = viewModel.LastName;

            var nation = m_repositoryFacade.NationRepository.Get(viewModel.NationId);
            user.Nationality = nation;

            var service = m_repositoryFacade.ServiceRepository.Get(viewModel.ServiceId);
            user.Service = service;

            var country = m_repositoryFacade.NationRepository.Get(viewModel.CountryId);
            user.Country = country;

            user.NsnDsn = viewModel.NsnDsn;

            user.Organisation = viewModel.Organisation;
            user.Position = viewModel.Position;

            user.Email = viewModel.Email;
            user.AdditionalEmail = viewModel.AdditionalEmail;

            user.Phone = viewModel.Phone;
            user.Fax = viewModel.Fax;

            user.HouseNo = viewModel.HouseNo;
            user.Street = viewModel.Street;
            user.City = viewModel.City;
            user.State = viewModel.State;
            user.ZipCode = viewModel.ZipCode;
            user.AdditionalAddressInfo = viewModel.AdditionalAddressInfo;

            return user;
        }

        /// <summary>
        /// Converts a User entity from the DB to a UserViewModel object.
        /// </summary>
        /// <param name="entity">The user entity from the DB to convert.</param>
        /// <returns>View model of the User entity.</returns>
        protected override UserViewModel ConvertToViewModel(User entity)
        {
            var viewModel = new UserViewModel
            {
                Id = entity.Id,

                NatoRankTitleId = entity.NatoRankTitle.Id,

                FirstName = entity.FirstName,
                LastName = entity.LastName,

                NationId = entity.Nationality.Id,
                ServiceId = entity.Service.Id,

                NsnDsn = entity.NsnDsn,

                Organisation = entity.Organisation,
                Position = entity.Position,

                Email = entity.Email,
                AdditionalEmail = entity.AdditionalEmail,

                Phone = entity.Phone,
                Fax = entity.Fax,

                AdditionalAddressInfo = entity.AdditionalAddressInfo,
                HouseNo = entity.HouseNo,
                Street = entity.Street,
                City = entity.City,
                State = entity.State,
                ZipCode = entity.ZipCode,
                CountryId = entity.Country.Id
            };

            return viewModel;
        }

        /// <summary>
        /// Gets the User view model with the SelectLists filled with database data
        /// </summary>
        /// <returns>User view model with populated select lists</returns>
        private UserViewModel GetModelWithPopulatedSelectLists(UserViewModel model)
        {
            model.Groups = new SelectList(m_repositoryFacade.GroupRepository.Get().OrderBy(group => group.Name), "Id", "Name");
            model.UserTypes = EnumHelper.GetSelectListWithOnlyAttributes<Account.Roles>(typeof(ShowOnRequestAccessPageAttribute));
            model.Nations = new SelectList(m_repositoryFacade.NationRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");
            model.Services = new SelectList(m_repositoryFacade.ServiceRepository.Get().OrderBy(service => service.Name), "Id", "Name");
            model.NatoRankTitles = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get().OrderBy(rank => rank.Name), "Id", "Name");

            return model;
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
            model = GetModelWithPopulatedSelectLists(model);
            return View(model);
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