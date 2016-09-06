using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Ninject;

namespace Nato.Cms.App.Web.Validators
{
    /// <summary>
    /// Attribute for validating fields containing a currently logged in user's password.
    /// </summary>
    public class CurrentPasswordAttribute : ValidationAttribute
    {
        /// <summary>
        /// Ensures the provided value is valid.
        /// </summary>
        /// <param name="value">Value to validate.</param>
        /// <returns>
        /// True if valid, false otherwise (also sets <see cref="ValidationAttribute.ErrorMessage"/>).
        /// </returns>
        public override bool IsValid(object value)
        {
            // Services are injected here; injecting in constructor causes caching issue.
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var membershipService = kernel.Get<IMembershipService>();

            var currentUser = membershipService.GetUser();
            var providedCurrentPassword = Convert.ToString(value);

            var currentPasswordIsValid = membershipService.ValidatePassword(currentUser.UserName, providedCurrentPassword);
            if (currentPasswordIsValid == false)
            {
                ErrorMessage = "Current password is incorrect.";
            }

            return currentPasswordIsValid;
        }
    }
}