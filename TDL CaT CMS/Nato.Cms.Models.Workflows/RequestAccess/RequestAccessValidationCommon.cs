using Nato.Cms.App.Web.Models;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Methods for validating common data in the Request Access View Model.
    /// </summary>
    public static class RequestAccessValidationCommon
    {
        /// <summary>
        /// Error message for when all address line fields are blank.
        /// </summary>
        public const string ERROR_ADDRESS_LINE_REQUIRED = "At least one address line is required.";

        /// <summary>
        /// Checks to see if at least one of address line 1, 2 or 3 is filled in.
        /// </summary>
        /// <param name="model">Model containing data to validate.</param>
        /// <param name="result">The RequestAccessValidationResult to add any errors to.</param>
        public static void ValidateAddressLineFields(RequestAccessViewModel model, RequestAccessValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(model.AddressLine1)
                && string.IsNullOrWhiteSpace(model.AddressLine2)
                && string.IsNullOrWhiteSpace(model.AddressLine3))
            {
                result.AddGlobalError(ERROR_ADDRESS_LINE_REQUIRED);
            }
        }
    }
}