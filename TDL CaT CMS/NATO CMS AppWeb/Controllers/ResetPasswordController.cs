using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Users.AspNet;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling password reset actions.
    /// </summary>
    public class ResetPasswordController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ResetPasswordController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="membershipService">Service to work with ASP.NET membership.</param>
        /// <param name="profileService">Service to work with ASP.NET profiles.</param>
        public ResetPasswordController(
                ILogger logger,
                UnitOfWork unitOfWork,
                IMembershipService membershipService,
                IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// <summary>
        /// Allow a use to reset their password given an email address.
        /// </summary>
        /// <returns>Form to reset the password.</returns>
        [HttpGet]
        [AllowAnonymous]
        [RequireAnonymous]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Password reset form from the user.
        /// </summary>
        /// <param name="viewModel">Data from the view including the email address.</param>
        /// <returns>To the success page if successful, else to the password reset form.</returns>
        [HttpPost]
        [AllowAnonymous]
        [RequireAnonymous]
        public ActionResult Index(ResetPasswordViewModel viewModel)
        {
            var returnValue = View();
            if (ModelState.IsValid)
            {
                returnValue = View("Success");
            }

            return returnValue;
        }
    }
}
