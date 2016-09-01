using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.Exceptions.PasswordValidation;
using Ninject;

namespace Nato.Cms.App.Web.Validators
{
    /// <summary>
    /// Attribute for validating new password fields.
    /// </summary>
    public class NewPasswordAttribute : ValidationAttribute
    {
        /// <summary>
        /// Service to use when validating values.
        /// </summary>
        private readonly PasswordValidationService _passwordValidationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewPasswordAttribute"/> class.
        /// </summary>
        public NewPasswordAttribute()
        {
            var kernel = NinjectHelper.GetDbResolverWithTransientScope();
            var membershipService = kernel.Get<IMembershipService>();
            _passwordValidationService = new PasswordValidationService(membershipService);
        }

        /// <summary>
        /// Ensures the provided value is valid.
        /// </summary>
        /// <param name="value">Value to validate.</param>
        /// <returns>
        /// True if valid, false otherwise (also sets <see cref="ValidationAttribute.ErrorMessage"/>).
        /// </returns>
        public override bool IsValid(object value)
        {
            var validPassword = false;
            var password = Convert.ToString(value);

            try
            {
                _passwordValidationService.ValidatePassword(password);
                validPassword = true;
            }
            catch (BasePasswordRequirementException exception)
            {
                ErrorMessage = exception.Message;
            }

            return validPassword;
        }
    }
}