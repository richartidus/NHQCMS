using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Account;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    public class AccountController : Controller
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
        /// <param name="groupRepository">Repository to use when working with Group data.</param>
        /// <param name="nationRepository">Repository to use when working with Nation data.</param>
        /// <param name="natoRankTitleRepository">Repository to use when working with NATO Rank or Title data.</param>
        /// <param name="serviceRepository">Repository to use when working with Service data.</param>
        public AccountController(IGroupRepository groupRepository, INationRepository nationRepository, INatoRankTitleRepository natoRankTitleRepository, IServiceRepository serviceRepository)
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
        public ActionResult Register()
        {
            var model = GetModelWithPopulatedSelectLists(new UserViewModel());

            return View(model);
        }

        /// <summary>
        /// Process a registration submission
        /// </summary>
        /// <param name="model">The registration details to use</param>
        /// <returns>Registration form on error, redirect to login otherwise</returns>
        [AllowAnonymous]
        [HttpPost]
        public ActionResult Register(UserViewModel model)
        {
            if (this.ModelState.IsValid)
            {
                return RedirectToAction("Index", "Home");
            }

            // If we got this far, something failed, redisplay form
            model = GetModelWithPopulatedSelectLists(model);

            return View(model);
        }

        /// <summary>
        /// Gets the User view model with the SelectLists filled with database data
        /// </summary>
        /// <returns>User view model with populated select lists</returns>
        private UserViewModel GetModelWithPopulatedSelectLists(UserViewModel model)
        {
            model.Groups = new SelectList(m_groupRepository.Get(), "Id", "Name");
            model.Nations = new SelectList(m_nationRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");
            model.Services = new SelectList(m_serviceRepository.Get(), "Id", "Name");
            model.NatoRankTitles = new SelectList(m_natoRankTitleRepository.Get(), "Id", "Name");

            return model;
        }
    }
}