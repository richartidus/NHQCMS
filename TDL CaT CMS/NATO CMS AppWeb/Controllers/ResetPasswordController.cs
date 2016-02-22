using System;
using System.Web.Mvc;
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
        /// Pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to manage sending email.
        /// </summary>
        private readonly IMailHandler _mailHandler;

        /// <summary>
        /// Service for handling URLs.
        /// </summary>
        private readonly IUrlService _urlService;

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
            _unitOfWork = unitOfWork;
            _mailHandler = mailHandler;
            _urlService = urlService;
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
        public ActionResult Index(RequestResetPasswordViewModel viewModel)
        {
            var returnValue = View();
            if (ModelState.IsValid)
            {
                var passwordReset = new UserPasswordReset(_unitOfWork, _mailHandler, _urlService);
                try
                {
                    passwordReset.SendPasswordResetEmail(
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

        [HttpGet]
        [AllowAnonymous]
        [RequireAnonymous]
        public ActionResult Reset(string key)
        {
            return View();
        }
    }
}
