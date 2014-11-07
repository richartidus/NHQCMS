using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.AspNetMembership;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using Ninject.Planning.Targets;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Controllers
{
    public class UserController : StandardMvcControllerBase<IUserRepository, UserViewModel, User, int>
    {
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
        public ActionResult Index()
        {
            var users = PrimaryRepository.Get();
            return View("Index", users);
        }

        public ActionResult New()
        {
            return View("New", GetModelWithPopulatedSelectLists(new UserViewModel()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override ActionResult New(UserViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {

                try
                {
                    var entity = ConvertToDomainModel(model);

                    var user = new UserHelper(m_membershipService, m_profileService, m_repositoryFacade.UserRepository);
                    user.CreateUser(entity);

                    //var spHelper = new SharePointHelper((Cookie) Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
                    //var context = spHelper.GetContext();
                    
                    //var spUser = context.Web.EnsureUser(userName);
                    //context.Load(spUser);
                    //context.ExecuteQuery();
                    //spUser.IsSiteAdmin = true;
                    //spUser.Update();

                    //var groupCollection = context.Web.SiteGroups;
                    //context.Load(groupCollection);
                    //context.ExecuteQuery();

                    //var group = groupCollection.First(grp => grp.Title == "Development Site Members");
                    //context.Load(group);
                    //context.ExecuteQuery();

                    //var usrs = group.Users;
                    //context.Load(usrs);
                    //context.ExecuteQuery();

                    //var oSur = usrs.AddUser(spUser);
                    //context.Load(oSur);
                    //context.ExecuteQuery();

                    view = PrepareNewActionSuccessRedirect(model);
                }
                catch (Exception ex)
                {
                    view = PrepareNewView(model);
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                view = PrepareNewView(model);
            }

            return view;
        }

        /// <summary>
        /// Get log on page
        /// </summary>
        /// <returns>A log on view.</returns>
        [AllowAnonymous]
        public ActionResult LogIn()
        {
            var model = new LogInViewModel();

            if (Convert.ToBoolean(TempData["requestAccessSuccess"]))
            {
                ViewBag.RequestAccessSuccess = true;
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
        [HttpGet]
        public ActionResult RequestAccess()
        {
            var model = GetModelWithPopulatedSelectLists(new UserViewModel());

            return View(model);
        }

        /// <summary>
        /// Gets a list of pending group accounts that the currently logged in user can accept/deny.
        /// </summary>
        /// <returns>View containing list of pending accounts.</returns>
        public ActionResult Pending()
        {
            var groupsWithHoDRole =
                m_repositoryFacade.AccountRepository.Get()
                    .Where(
                        account =>
                            account.Role == Account.Roles.HeadOfDelegation &&
                            account.User.Email == Membership.GetUser().Email)
                    .Select(account => account.Group);
            var pendingHoDAccounts =
                m_repositoryFacade.AccountRepository.Get().Where(account => groupsWithHoDRole.Contains(account.Group) && account.ApprovedByHoD == false);

            var groupsWithManagerRole =
                m_repositoryFacade.AccountRepository.Get()
                    .Where(
                        account =>
                            account.Role == Account.Roles.Manager &&
                            account.User.Email == Membership.GetUser().Email)
                    .Select(account => account.Group);
            var pendingManagerAccounts =
                m_repositoryFacade.AccountRepository.Get().Where(account => groupsWithManagerRole.Contains(account.Group) && account.ApprovedByManager == false);

            var model = new PendingAccountsViewModel(pendingHoDAccounts.ToList(), pendingManagerAccounts.ToList());
            return View("Pending", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Pending(PendingAccountActionViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var targetAccount = m_repositoryFacade.AccountRepository.Get(model.AccountId);

                var activeUsersRoleInGroup = m_repositoryFacade.AccountRepository.Get()
                    .FirstOrDefault(account => account.User.Email == Membership.GetUser().Email && Equals(account.Group, targetAccount.Group)).Role;

                if (activeUsersRoleInGroup == Account.Roles.HeadOfDelegation && targetAccount.ApprovedByHoD == false &&
                    model.Action == PendingAccountActionViewModel.PendingAction.Approve)
                {
                    TempData["ApprovalSuccess"] = true;
                    targetAccount.ApprovedByHoD = true;
                    m_repositoryFacade.AccountRepository.Save(targetAccount);

                    var groupManagers =
                        m_repositoryFacade.AccountRepository.Get()
                            .Where(account => Equals(account.Group, targetAccount.Group) && account.Role == Account.Roles.Manager);
                    foreach (var manager in groupManagers)
                    {
                        NotificationHelper.CreateNotification(
                            m_repositoryFacade.NotificationRepository, manager.User,
                            String.Format("The Head of Delegation for the group {0} has approved {1} {2} for access.",
                                targetAccount.Group.Name, targetAccount.User.FirstName, targetAccount.User.LastName),
                            "User", "Pending");
                    }
                }
                else if (activeUsersRoleInGroup == Account.Roles.Manager && targetAccount.ApprovedByManager == false &&
                         model.Action == PendingAccountActionViewModel.PendingAction.Approve)
                {
                    targetAccount.ApprovedByManager = true;
                    targetAccount.Status = Account.AccountStatus.Activated;
                    
                    var userHelper = new UserHelper(m_membershipService, m_profileService,
                        m_repositoryFacade.UserRepository);
                    userHelper.CreateMembershipUser(
                        userHelper.GetUniqueUsername(targetAccount.User.LastName, targetAccount.User.FirstName),
                        "B0rw3ll!", targetAccount.User);
                    m_repositoryFacade.AccountRepository.Save(targetAccount);

                    TempData["ApprovalSuccess"] = true;
                }
                else
                {
                    //TODO: Find out what to do for reject actions (i.e. delete account? mark as rejected?)
                }

                result = RedirectToAction("Pending", "User");
            }

            return result;
        }

        /// <summary>
        /// Processes a request access form.
        /// </summary>
        /// <param name="model">View model to process.</param>
        /// <returns>Redirect to index on success with TempData. Reload RequestAccess view on failure.</returns>
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RequestAccess(UserViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = ConvertToDomainModel(model);
                    PrimaryRepository.Save(entity);

                    var selectedGroup = m_repositoryFacade.GroupRepository.Get(model.GroupId);

                    var groupAccount = new Account
                    {
                        User = entity,
                        Group = selectedGroup,
                        Role = Account.Roles.User
                    };
                    m_repositoryFacade.AccountRepository.Save(groupAccount);

                    var hodGroupRole = m_repositoryFacade.AccountRepository.Get()
                        .FirstOrDefault(role =>
                            Equals(role.Group, selectedGroup) && role.Role == Account.Roles.HeadOfDelegation);

                    if (hodGroupRole == null)
                    {
                        throw new Exception("Unable to find a Head of Delegation for the selected group.");
                    }
                    var hodUser = hodGroupRole.User;

                    NotificationHelper.CreateNotification(m_repositoryFacade.NotificationRepository,
                        hodUser,
                        String.Format("A new access request for the group {0} has been submitted by {1} {2}.", selectedGroup.Name, model.FirstName, model.LastName),
                        "User", "Pending");

                    TempData["requestAccessSuccess"] = true;
                    view = PrepareNewActionSuccessRedirect(model);
                }
                catch (Exception ex)
                {
                    view = PrepareNewView(model);
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                view = PrepareNewView(model);
            }

            return view;
        }

        /// <summary>
        /// Runs on successful New action. Redirect user to Index.
        /// </summary>
        /// <param name="model">The model to use to generate any views.</param>
        /// <returns>Redirect to index.</returns>
        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(UserViewModel model)
        {
            return RedirectToAction("Index");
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
        /// Shows the details of the passed user.
        /// </summary>
        /// <param name="id">Database ID of the user to get the details for.</param>
        /// <returns>View containing the users details.</returns>
        [HttpGet]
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
                Country = entity.Country,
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
            user.Country = viewModel.Country;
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
                Country = entity.Country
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
            model.Nations = new SelectList(m_repositoryFacade.NationRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");
            model.Services = new SelectList(m_repositoryFacade.ServiceRepository.Get().OrderBy(service => service.Name), "Id", "Name");
            model.NatoRankTitles = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get().OrderBy(rank => rank.Name), "Id", "Name");

            return model;
        }
    }
}