using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using Nato.Cms.App.Web.Models.Account;
using Nato.Cms.Data.Repositories;

namespace Nato.Cms.App.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserRepository _userRepository = default(IUserRepository);

        /// <summary>
        /// Create a new AccountController.
        /// </summary>
        public AccountController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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
                FormsAuthentication.SetAuthCookie(model.UserName, model.RememberMe);
                if (Url.IsLocalUrl(returnUrl))
                {
                    int userId =_userRepository.Get().Where(u => u.Email.Equals(model.UserName)).Select(u => u.Id).First();
                    Session.Add("user",userId);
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

            return RedirectToAction("Index", "Home");
        }
    }
}