using Nato.Cms.Models.Domain;
using System;
using System.Linq.Expressions;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Methods for validating common data in the Request Access View Model.
    /// </summary>
    public class RequestAccessValidator
    {
        /// <summary>
        /// Error shown when all address line fields are left blank.
        /// </summary>
        public const string ERROR_ADDRESS_LINE_REQUIRED = "At least one address line is required.";

        /// <summary>
        /// Error shown when rank is required but not selected.
        /// </summary>
        public const string ERROR_RANK_REQUIRED = "Rank is required.";

        /// <summary>
        /// Error shown when rank is required but not selected.
        /// </summary>
        public const string ERROR_TITLE_REQUIRED = "Title is required.";

        /// <summary>
        /// The request to be validated.
        /// </summary>
        private IRequestAccess m_accessRequest;

        /// <summary>
        /// The result of the validation.
        /// </summary>
        private RequestAccessValidationResult m_result;

        /// <summary>
        /// Creates a new validator for Request Access view models.
        /// </summary>
        /// <param name="viewModel">The access request to be validated.</param>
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
                    break;
                case User.Statuses.Industry:
                    ValidateTitleField();
                    break;
                case User.Statuses.Government:
                case User.Statuses.NATO:
                    ValidateSubStatusField();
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

        /// <summary>
        /// Validates the sub status field and fields related to its value.
        /// </summary>
        private void ValidateSubStatusField()
        {
            switch (m_accessRequest.SubStatus)
            {
                case User.SubStatuses.Civilian:
                    ValidateTitleField();
                    break;
                case User.SubStatuses.Military:
                    ValidateRankField();
                    break;
                default:
                    throw new ArgumentException("Invalid sub status.");
            }
        }

        /// <summary>
        /// Validate the rank field to make sure it is required.
        /// </summary>
        private void ValidateRankField()
        {
            if (m_accessRequest.RankId == null)
            {
                m_result.AddFieldError(GetFieldName<IRequestAccess, int?>(field => field.RankId), ERROR_RANK_REQUIRED);
            }
        }

        /// <summary>
        /// Validate the title field to make sure it is required.
        /// </summary>
        private void ValidateTitleField()
        {
            if (m_accessRequest.TitleId == null)
            {
                m_result.AddFieldError(GetFieldName<IRequestAccess, int?>(field => field.TitleId), ERROR_TITLE_REQUIRED);
            }
        }

        /// <summary>
        /// Gets the field name of a property.
        /// Taken from: http://stackoverflow.com/questions/14159200/how-to-get-a-string-representation-of-a-property-name-of-a-model-in-mvc3
        /// </summary>
        /// <typeparam name="TModel">The model containing the property to get the field name for.</typeparam>
        /// <typeparam name="TDataType">The data type of the property to get the name for.</typeparam>
        /// <param name="field">Expression of the property.</param>
        /// <returns>String representation of the fields name, otherwise null.</returns>
        private string GetFieldName<TModel, TDataType>(Expression<Func<TModel, TDataType>> field)
        {
            var me = field.Body as MemberExpression;
            if (me != null)
            {
                return me.Member.Name;
            }
            return null;
        }
    }
}