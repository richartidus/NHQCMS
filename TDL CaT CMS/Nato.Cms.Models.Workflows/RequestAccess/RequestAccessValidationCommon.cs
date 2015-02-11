using Nato.Cms.App.Web.Models;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Methods for validating data in the Request Access View Model.
    /// </summary>
    static class RequestAccessValidationHelper
    {
        /// <summary>
        /// Checks to see if at least one of address line 1, 2 or 3 is filled in.
        /// </summary>
        /// <param name="model">Model containing data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled, false otherwise.</returns>
        public static RequestAccessValidationResult ValidateAddressLineFields(RequestAccessViewModel model)
        {
            var result = new RequestAccessValidationResult();

            if (string.IsNullOrWhiteSpace(model.AddressLine1)
                && string.IsNullOrWhiteSpace(model.AddressLine2)
                && string.IsNullOrWhiteSpace(model.AddressLine3))
            {
                result.AddGlobalError("At least one address line is required.");
            }

            return result;
        }
    }
}