using System;
using System.Web.Mvc;
using DocumentFormat.OpenXml.Drawing;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling password reset actions.
    /// </summary>
    public class ResetPasswordController : CmsController
    {
        /// <summary>
        /// The <see cref="UserPasswordReset"/> service to use for resetting passwords.
        /// </summary>
        private readonly UserPasswordReset _userPasswordReset;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetPasswordController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages.</param>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        /// <param name="membershipService">Service to work with ASP.NET membership.</param>
        /// <param name="profileService">Service to work with ASP.NET profiles.</param>
        /// <param name="mailHandler">Service to send email.</param>
        /// <param name="urlService">Service to create URLs.</param>
        public ResetPasswordController(
                ILogger logger,
                UnitOfWork unitOfWork,
                IMembershipService membershipService,
                IProfileService profileService,
                IMailHandler mailHandler,
                IUrlService urlService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            _userPasswordReset = new UserPasswordReset(
                UnitOfWork,
                mailHandler,
                urlService,
                logger,
                membershipService,
                profileService);
        }

        /// <summary>
        /// Allow a user to reset their password given an email address.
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
        [ValidateAntiForgeryToken]
        public ActionResult Index(RequestResetPasswordViewModel viewModel)
        {
            var returnValue = View();
            if (ModelState.IsValid)
            {
                try
                {
                    _userPasswordReset.SendPasswordResetEmail(
                        viewModel.Email,
                        Guid.NewGuid().ToString(),
                        DateTime.UtcNow);
                }
                catch (UserNotFoundException)
                {
                    Logger.Info($"Unable to send password reset for user {viewModel.Email}");
                }

                returnValue = View("Success");
            }

            return returnValue;
        }

        /// <summary>
        /// Form to enter a new password for a password reset.
        /// </summary>
        /// <param name="key">The password reset token.</param>
        /// <returns>Form to reset password.</returns>
        [HttpGet]
        [AllowAnonymous]
        [RequireAnonymous]
        public ActionResult Reset(string key)
        {
            ActionResult result = View();

            if (!_userPasswordReset.ValidKey(key))
            {
                Logger.Info($"Password reset key '{key}' is invalid.");

                // Redirect to login on invalid key.
                result = RedirectToAction("Login", "User");
            }

            return result;
        }

        /// <summary>
        /// Takes the new password from the user.
        /// </summary>
        /// <param name="viewModel">The users new password.</param>
        /// <returns>Back to the login page.</returns>
        [HttpPost]
        [AllowAnonymous]
        [RequireAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Reset(ResetPasswordViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _userPasswordReset.ResetPassword(viewModel.NewPassword, viewModel.Key);
            }

            return RedirectToAction("Login", "User");
        }
    }
}
