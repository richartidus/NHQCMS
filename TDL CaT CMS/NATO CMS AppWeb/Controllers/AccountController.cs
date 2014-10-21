using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Account;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class AccountController : StandardMvcControllerBase<IUserRepository, UserViewModel, User, int>
    {
        /// <summary>
        /// Repository to work with Group data.
        /// </summary>
        private readonly IGroupRepository m_groupRepository = default(IGroupRepository);

        /// <summary>
        /// Repository to work with Nation data.
        /// </summary>
        private readonly INationRepository m_nationRepository = default(INationRepository);

        /// <summary>
        /// Repository to work with NATO Rank/Title data.
        /// </summary>
        private readonly INatoRankTitleRepository m_natoRankTitleRepository = default(INatoRankTitleRepository);

        /// <summary>
        /// Repository to work with service data.
        /// </summary>
        private readonly IServiceRepository m_serviceRepository = default(IServiceRepository);

        /// <summary>
        /// Create a new AccountController and set repository members.
        /// </summary>
        /// <param name="userRepository"></param>
        /// <param name="groupRepository">Repository to use when working with Group data.</param>
        /// <param name="nationRepository">Repository to use when working with Nation data.</param>
        /// <param name="natoRankTitleRepository">Repository to use when working with NATO Rank or Title data.</param>
        /// <param name="serviceRepository">Repository to use when working with Service data.</param>
        public AccountController(IUserRepository userRepository, IGroupRepository groupRepository, INationRepository nationRepository, INatoRankTitleRepository natoRankTitleRepository, IServiceRepository serviceRepository)
            : base(userRepository)
        {
            m_groupRepository = groupRepository;
            m_nationRepository = nationRepository;
            m_natoRankTitleRepository = natoRankTitleRepository;
            m_serviceRepository = serviceRepository;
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
            if (this.ModelState.IsValid && Membership.ValidateUser(model.UserName, model.Password))
            {
                FormsAuthentication.SetAuthCookie(model.UserName, model.RememberMe);
                if (this.Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            // If we got this far, something failed, redisplay form
            this.ModelState.AddModelError("", "Incorrect user name or password.");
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

        ///// <summary>
        ///// Process a registration submission
        ///// </summary>
        ///// <param name="model">The registration details to use</param>
        ///// <returns>Registration form on error, redirect to login otherwise</returns>
        //[AllowAnonymous]
        //[HttpPost]
        //public ActionResult Register(UserViewModel model)
        //{
        //    if (this.ModelState.IsValid)
        //    {
        //        try
        //        {
                    
        //        }
                
        //        return RedirectToAction("Index", "Home");
        //    }

        //    // If we got this far, something failed, redisplay form
        //    model = GetModelWithPopulatedSelectLists(model);

        //    return View(model);
        //}

        /// <summary>
        /// Gets the User view model with the SelectLists filled with database data
        /// </summary>
        /// <returns>User view model with populated select lists</returns>
        private UserViewModel GetModelWithPopulatedSelectLists(UserViewModel model)
        {
            model.Groups = new SelectList(m_groupRepository.Get().OrderBy(group => group.Name), "Id", "Name");
            model.Nations = new SelectList(m_nationRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");
            model.Services = new SelectList(m_serviceRepository.Get().OrderBy(service => service.Name), "Id", "Name");
            model.NatoRankTitles = new SelectList(m_natoRankTitleRepository.Get().OrderBy(rank => rank.Name), "Id", "Name");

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

            var group = m_groupRepository.Get(viewModel.GroupId);
            user.Groups = new Collection<Group> {@group};

            var rankOrTitle = m_natoRankTitleRepository.Get(viewModel.NatoRankTitleId);
            user.NatoRankTitle = rankOrTitle;

            user.FirstName = viewModel.FirstName;
            user.LastName = viewModel.LastName;

            var nation = m_nationRepository.Get(viewModel.NationId);
            user.Nationality = nation;

            var service = m_serviceRepository.Get(viewModel.ServiceId);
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