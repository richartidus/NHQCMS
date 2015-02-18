using Nato.Cms.Models.Domain;
using System;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Methods for validating common data in the Request Access View Model.
    /// </summary>
    public class RequestAccessValidator
    {
        public const string ERROR_ADDRESS_LINE_REQUIRED = "At least one address line is required.";
        public const string ERROR_RANK_REQUIRED = "Rank is required.";

        /// <summary>
        /// The view model to be validated.
        /// </summary>
        private IRequestAccess m_accessRequest;

        /// <summary>
        /// The result of the validation.
        /// </summary>
        private RequestAccessValidationResult m_result;

        /// <summary>
        /// Creates a new validator for Request Access view models.
        /// </summary>
        /// <param name="viewModel">The RequestAccessViewModel to be validated.</param>
        public RequestAccessValidator(IRequestAccess viewModel)
        {
            m_accessRequest = viewModel;
            m_result = new RequestAccessValidationResult();
        }

        /// <summary>
        /// Runs the validation logic and returns the result.
        /// </summary>
        /// <returns>Results of the validation.</returns>
        public RequestAccessValidationResult Validate()
        {
            ValidateAddressLineFields();
            ValidateStatusFields();

            return m_result;
        }

        /// <summary>
        /// Checks to see if at least one of address line 1, 2 or 3 is filled in.
        /// </summary>
        private void ValidateAddressLineFields()
        {
            if (string.IsNullOrWhiteSpace(m_accessRequest.AddressLine1)
                && string.IsNullOrWhiteSpace(m_accessRequest.AddressLine2)
                && string.IsNullOrWhiteSpace(m_accessRequest.AddressLine3))
            {
                m_result.AddGlobalError(ERROR_ADDRESS_LINE_REQUIRED);
            }
        }

        /// <summary>
        /// Validates fields related to the choice of the Status field.
        /// </summary>
        private void ValidateStatusFields()
        {
            switch (m_accessRequest.Status)
            {
                case User.Statuses.Military:
                    ValidateRankField();
                    //fieldsValid = RequestAccessValidationHelper.ValidateMilitaryFields(model, ModelState);
                    break;
                case User.Statuses.Government:
                    //fieldsValid = RequestAccessValidationHelper.ValidateGovernmentFields(model, ModelState);
                    break;
                case User.Statuses.NATO:
                    //fieldsValid = RequestAccessValidationHelper.ValidateNatoFields(model, ModelState);
                    break;
                case User.Statuses.Industry:
                    //fieldsValid = RequestAccessValidationHelper.ValidateIndustryFields(model, ModelState);
                    break;
                default:
                    throw new ArgumentException("Invalid status.");
            }

            //if (model.SubStatus != null)
            //{
            //    fieldsValid = RequestAccessValidationHelper.ValidateSubStatus(model, ModelState);
            //}

            //if (model.OrganisationId != null)
            //{
            //    fieldsValid = RequestAccessValidationHelper.ValidateNatoOrganisation(model, ModelState);
            //}
        }

        private void ValidateRankField()
        {
            if (m_accessRequest.RankId == null)
            {
                m_result.AddFieldError(Convert.ToString(m_accessRequest.RankId), ERROR_RANK_REQUIRED);
            }
        }
    }
}