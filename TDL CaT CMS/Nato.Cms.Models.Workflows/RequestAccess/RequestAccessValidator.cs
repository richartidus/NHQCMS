using Nato.Cms.App.Web.Models;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Methods for validating common data in the Request Access View Model.
    /// </summary>
    public class RequestAccessValidator
    {
        /// <summary>
        /// Error message for when at least one address line is required.
        /// </summary>
        public const string ERROR_ADDRESS_LINE_REQUIRED = "At least one address line is required.";

        /// <summary>
        /// The view model to be validated.
        /// </summary>
        private RequestAccessViewModel m_viewModel;

        /// <summary>
        /// The result of the validation.
        /// </summary>
        private RequestAccessValidationResult m_result;

        /// <summary>
        /// Creates a new validator for Request Access view models.
        /// </summary>
        /// <param name="viewModel">The RequestAccessViewModel to be validated.</param>
        public RequestAccessValidator(RequestAccessViewModel viewModel)
        {
            m_viewModel = viewModel;
            m_result = new RequestAccessValidationResult();
        }

        /// <summary>
        /// Runs the validation logic and returns the result.
        /// </summary>
        /// <returns>Results of the validation.</returns>
        public RequestAccessValidationResult Validate()
        {
            ValidateAddressLineFields();

            return m_result;
        }

        /// <summary>
        /// Checks to see if at least one of address line 1, 2 or 3 is filled in.
        /// </summary>
        private void ValidateAddressLineFields()
        {
            if (string.IsNullOrWhiteSpace(m_viewModel.AddressLine1)
                && string.IsNullOrWhiteSpace(m_viewModel.AddressLine2)
                && string.IsNullOrWhiteSpace(m_viewModel.AddressLine3))
            {
                m_result.AddGlobalError(RequestAccessValidator.ERROR_ADDRESS_LINE_REQUIRED);
            }
        }
    }
}