using System;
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
using Nato.Cms.SharePoint;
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
        public ActionResult LogIn(LogInViewModel model, string returnUrl)
        {
            if (ModelState.IsValid && Membership.ValidateUser(model.UserName, model.Password))
            {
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
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            Session.Clear();

            return RedirectToAction("Index", "Home");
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
        /// Gets a list of pending users that the currently logged in user can accept/deny.
        /// </summary>
        /// <returns>View containing list of users.</returns>
        public ActionResult Pending()
        {
            return View("Pending");
        }

        [AllowAnonymous]
        [HttpPost]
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

                    var hodGroupRole = m_repositoryFacade.UserGroupRoleRepository.Get()
                        .FirstOrDefault(role =>
                            Equals(role.Group, selectedGroup) && role.Role == Cms.Models.Domain.UserGroupRole.Roles.HeadOfDelegation);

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

        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(UserViewModel model)
        {
            return RedirectToAction("Index");
        }

        protected override ActionResult PrepareNewView(UserViewModel model)
        {
            model = GetModelWithPopulatedSelectLists(model);
            return View(model);
        }

        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(UserViewModel model)
        {
            return RedirectToAction("Index");
        }

        protected override ActionResult PrepareUpdateView(UserViewModel model)
        {
            model = GetModelWithPopulatedSelectLists(model);
            return View(model);
        }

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