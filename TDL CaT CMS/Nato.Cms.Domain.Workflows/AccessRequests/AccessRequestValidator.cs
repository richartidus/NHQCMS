using System;
using System.Linq;
using System.Linq.Expressions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Data;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Class for validating additional data requirements that cannot be validated via MVCs ModelState and attributes.
    /// </summary>
    public class AccessRequestValidator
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
        /// Error shown when title is required but not selected.
        /// </summary>
        public const string ERROR_TITLE_REQUIRED = "Title is required.";

        /// <summary>
        /// Error shown when organisation is required but missing.
        /// </summary>
        public const string ERROR_ORGANISATION_REQUIRED = "Organisation is required.";

        /// <summary>
        /// Error shown when group is required but missing.
        /// </summary>
        public const string ERROR_GROUP_REQUIRED = "Group is required.";

        /// <summary>
        /// Error shown when user type is required but missing.
        /// </summary>
        public const string ERROR_USERTYPE_REQUIRED = "User type is required.";

        /// <summary>
        /// Error shown when sub status is required but missing.
        /// </summary>
        public const string ERROR_SUBSTATUS_REQUIRED = "Sub status is required.";

        /// <summary>
        /// Error shown when NATO organisation is required but missing.
        /// </summary>
        public const string ERROR_NATOORGANISATION_REQUIRED = "NATO Organisation is required.";

        /// <summary>
        /// Error shown when Support Staff is required but missing.
        /// </summary>
        public const string ERROR_SUPPORTSTAFF_REQUIRED = "Support Staff is required.";

        /// <summary>
        /// Error shown when Status is not a valid value.
        /// </summary>
        public const string ERROR_STATUS_INVALID = "Status is invalid.";

        /// <summary>
        /// Error shown when Sub Status is not a valid value.
        /// </summary>
        public const string ERROR_SUBSTATUS_INVALID = "Sub Status is invalid.";

        /// <summary>
        /// Error show when the email address is already in use in the CMS
        /// </summary>
        public const string ERROR_EMAIL_ALREADY_TAKEN = "Email already in use. Please use another.";

        /// <summary>
        /// Error shown when all address line fields are left blank.
        /// </summary>
        public const string ERROR_NON_NATO_NATIONALITY = "The selected nationality is not allowed when Status is NATO.";

        /// <summary>
        /// Error shown when the military service field is required but missing.
        /// </summary>
        public const string ErrorMilitaryServiceRequired = "Military Service is required.";

        /// <summary>
        /// Error shown when the requested military service does not exist.
        /// </summary>
        public const string ErrorMilitaryServiceNotExist = "Military Service does not exist.";


        /// <summary>
        /// The request to be validated.
        /// </summary>
        private readonly IAccessRequest m_accessRequest;

        /// <summary>
        /// The result of the validation.
        /// </summary>
        private readonly AccessRequestValidationResult m_result;

        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Creates a new validator for Request Access view models.
        /// </summary>
        /// <param name="viewModel">The access request to be validated.</param>
        /// <param name="unitOfWork">Unit of work this validator will use to make checks in the database</param>
        public AccessRequestValidator(IAccessRequest viewModel, UnitOfWork unitOfWork)
        {
            m_accessRequest = viewModel;
            m_result = new AccessRequestValidationResult();
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Runs the validation logic and returns the result.
        /// </summary>
        /// <returns>Results of the validation.</returns>
        public AccessRequestValidationResult Validate()
        {
            ValidateAddressLineFields();
            ValidateStatusFields();
            ValidateOrganisationFields();
            ValidateEmailAddressNotUsed();
            return m_result;
        }

        /// <summary>
        /// Checks to see if the email address is already in use
        /// </summary>
        private void ValidateEmailAddressNotUsed()
        {
            if (m_accessRequest.Email != null)
            {
                var emailToCheck = m_accessRequest.Email.Trim();
                var userRepository = m_unitOfWork.GetRepository<User>();

                var emailMatches = userRepository.Get(u => u.Email == emailToCheck);
                if (emailMatches.Any())
                {
                    m_result.AddFieldError(
                        GetFieldName<IAccessRequest, string>(field => field.Email),
                        ERROR_EMAIL_ALREADY_TAKEN);
                }
            }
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
        /// Validates organisation fields depending on if NATO was chosen or not.
        /// </summary>
        private void ValidateOrganisationFields()
        {
            if (m_accessRequest.Status == User.Statuses.NATO)
            {
                ValidateNatoOrganisationField();
            }
            else
            {
                ValidateOrganisationField();
                ValidateGroupUserTypeFields();
            }
        }

        /// <summary>
        /// Validates the NATO Organisation field to make sure it is required.
        /// </summary>
        private void ValidateNatoOrganisationField()
        {
            switch (m_accessRequest.OrganisationId)
            {
                case null:
                    m_result.AddFieldError(
                        GetFieldName<IAccessRequest, int?>(field => field.OrganisationId),
                        ERROR_NATOORGANISATION_REQUIRED);
                    break;
                case (int)User.NatoOrganisations.NHQC3S:
                    ValidateSupportStaffField();
                    break;
                default:
                    ValidateGroupUserTypeFields();
                    break;
            }
        }

        /// <summary>
        /// Validates the Support Staff field to make sure it is required.
        /// </summary>
        private void ValidateSupportStaffField()
        {
            if (m_accessRequest.AssociatedBodyId == null)
            {
                m_result.AddFieldError(
                    GetFieldName<IAccessRequest, int?>(field => field.AssociatedBodyId),
                    ERROR_SUPPORTSTAFF_REQUIRED);
            }
        }

        /// <summary>
        /// Validates the group and user type fields to make sure they are required.
        /// </summary>
        private void ValidateGroupUserTypeFields()
        {
            if (m_accessRequest.GroupId == null)
            {
                m_result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.GroupId), ERROR_GROUP_REQUIRED);
            }

            if (m_accessRequest.UserType == null)
            {
                m_result.AddFieldError(
                    GetFieldName<IAccessRequest, Role?>(field => field.UserType),
                    ERROR_USERTYPE_REQUIRED);
            }
        }

        /// <summary>
        /// Validate the organisation field to make sure it is required.
        /// </summary>
        private void ValidateOrganisationField()
        {
            if (string.IsNullOrWhiteSpace(m_accessRequest.Organisation))
            {
                m_result.AddFieldError(
                    GetFieldName<IAccessRequest, string>(field => field.Organisation),
                    ERROR_ORGANISATION_REQUIRED);
            }
        }

        /// <summary>
        /// Validates fields related to the choice of the Status field.
        /// </summary>
        private void ValidateStatusFields()
        {
            switch (m_accessRequest.Status)
            {
                case User.Statuses.Industry:
                    ValidateTitleField();
                    break;
                case User.Statuses.National:
                    ValidateSubStatusField();
                    break;
                case User.Statuses.NATO:
                    ValidateNationalityFieldIsNato();
                    ValidateSubStatusField();
                    break;
                default:
                    m_result.AddFieldError(
                        GetFieldName<IAccessRequest, User.Statuses?>(field => field.Status),
                        ERROR_STATUS_INVALID);
                    break;
            }
        }

        /// <summary>
        /// Validates that the selected nationality is a NATO nationality. Called when Status is set to NATO.
        /// </summary>
        private void ValidateNationalityFieldIsNato()
        {
            if (m_accessRequest.NationId != 0)
            {
                var selectedNationality = m_unitOfWork.GetRepository<Nation>().Get(m_accessRequest.NationId);
                if (!selectedNationality.Community.IsNatoCommunity)
                {
                    m_result.AddFieldError(
                        GetFieldName<IAccessRequest, int>(field => field.NationId),
                        ERROR_NON_NATO_NATIONALITY);
                }
            }
            else
            {
                m_result.AddFieldError(
                    GetFieldName<IAccessRequest, int>(field => field.NationId),
                    ERROR_NON_NATO_NATIONALITY);
            }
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
                    ValidateMilitaryServiceField();
                    ValidateRankField();
                    break;
                case null:
                    m_result.AddFieldError(
                        GetFieldName<IAccessRequest, User.SubStatuses?>(field => field.SubStatus),
                        ERROR_SUBSTATUS_REQUIRED);
                    break;
                default:
                    m_result.AddFieldError(
                        GetFieldName<IAccessRequest, User.SubStatuses?>(field => field.SubStatus),
                        ERROR_SUBSTATUS_INVALID);
                    break;
            }
        }

        /// <summary>
        /// Validate the military service field to make sure it is required.
        /// </summary>
        private void ValidateMilitaryServiceField()
        {
            if (m_accessRequest.MilitaryServiceId.HasValue)
            {
                var repo = m_unitOfWork.GetRepository<MilitaryService>();
                try
                {
                    repo.Get(m_accessRequest.MilitaryServiceId.Value);
                }
                catch (EntityNotFoundException)
                {
                    m_result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.MilitaryServiceId), ErrorMilitaryServiceNotExist);
                }
            }
            else
            {
                m_result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.MilitaryServiceId), ErrorMilitaryServiceRequired);
            }
        }

        /// <summary>
        /// Validate the rank field to make sure it is required.
        /// </summary>
        private void ValidateRankField()
        {
            if (m_accessRequest.RankId == null)
            {
                m_result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.RankId), ERROR_RANK_REQUIRED);
            }
        }

        /// <summary>
        /// Validate the title field to make sure it is required.
        /// </summary>
        private void ValidateTitleField()
        {
            if (m_accessRequest.TitleId == null)
            {
                m_result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.TitleId), ERROR_TITLE_REQUIRED);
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
        private static string GetFieldName<TModel, TDataType>(Expression<Func<TModel, TDataType>> field)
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
