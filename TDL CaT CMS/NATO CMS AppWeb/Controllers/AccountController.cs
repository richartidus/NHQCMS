using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Account;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    public class AccountController : StandardMvcControllerBase<IUserRepository, UserViewModel, User, int>
    {

        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Create a new AccountController and set repository members.
        /// </summary>
        /// <param name="userRepository"></param>
        /// <param name="repositoryFacade"></param>
        public AccountController(IUserRepository userRepository,RepositoryFacade repositoryFacade): base(userRepository)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Get log on page
        /// </summary>
        /// <returns>A log on view.</returns>
        [AllowAnonymous]
        public ActionResult LogOn()
        {
            var model = new LogOnViewModel();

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
        public ActionResult LogOn(LogOnViewModel model, string returnUrl)
        {
            if (ModelState.IsValid && Membership.ValidateUser(model.UserName, model.Password))
            {
                var SPAuthCookie = SharePointHelper.GetAuthCookie(model.UserName, model.Password);
                Session.Add(SharePointHelper.COOKIE_SESSION_VARIABLE, SPAuthCookie);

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
        public ActionResult LogOff()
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
        public ActionResult New()
        {
            var model = GetModelWithPopulatedSelectLists(new UserViewModel());

            return View(model);
        }

        [AllowAnonymous]
        public override ActionResult New(UserViewModel model)
        {
            return base.New(model);
        }

        /// <summary>
        /// Gets the User view model with the SelectLists filled with database data
        /// </summary>
        /// <returns>User view model with populated select lists</returns>
        private UserViewModel GetModelWithPopulatedSelectLists(UserViewModel model)
        {
            model.Groups = new SelectList(_repositoryFacade.GroupRepository.Get().OrderBy(group => group.Name), "Id", "Name");
            model.Nations = new SelectList(_repositoryFacade.NationRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");
            model.Services = new SelectList(_repositoryFacade.ServiceRepository.Get().OrderBy(service => service.Name), "Id", "Name");
            model.NatoRankTitles = new SelectList(_repositoryFacade.NatoRankTitleRepository.Get().OrderBy(rank => rank.Name), "Id", "Name");

            return model;
        }

        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(UserViewModel model)
        {
            return RedirectToAction("LogOn");
        }

        protected override ActionResult PrepareNewView(UserViewModel model)
        {
            model = GetModelWithPopulatedSelectLists(model);

            return View(model);
        }

        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(UserViewModel model)
        {
            throw new System.NotImplementedException();
        }

        protected override ActionResult PrepareUpdateView(UserViewModel model)
        {
            throw new System.NotImplementedException();
        }

        protected override User ConvertToDomainModel(UserViewModel viewModel)
        {
            var user = new User();

            var group = _repositoryFacade.GroupRepository.Get(viewModel.GroupId);
            user.Groups = new Collection<Group> {@group};

            var rankOrTitle = _repositoryFacade.NatoRankTitleRepository.Get(viewModel.NatoRankTitleId);
            user.NatoRankTitle = rankOrTitle;

            user.FirstName = viewModel.FirstName;
            user.LastName = viewModel.LastName;

            var nation = _repositoryFacade.NationRepository.Get(viewModel.NationId);
            user.Nationality = nation;

            var service = _repositoryFacade.ServiceRepository.Get(viewModel.ServiceId);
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
            throw new System.NotImplementedException();
        }
    }
}