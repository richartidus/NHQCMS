using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.RequestAccessService;
using Nato.Cms.Domain.Services.SupportStaffServices;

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
        public const string ErrorAddressLineRequired = "At least one address line is required.";

        /// <summary>
        /// Error shown when rank is required but not selected.
        /// </summary>
        public const string ErrorRankRequired = "Rank is required.";

        /// <summary>
        /// Error shown when title is required but not selected.
        /// </summary>
        public const string ErrorTitleRequired = "Title is required.";

        /// <summary>
        /// Error shown when <see cref="IAccessRequest.NatoGradeCivilianId"/> is required but not selected.
        /// </summary>
        public const string ErrorNatoGradeRequired = "NATO Grade is required.";

        /// <summary>
        /// Error shown when <see cref="IAccessRequest.NatoGradeCivilianId"/> is provided but is invalid.
        /// </summary>
        public const string ErrorNatoGradeInvalid = "NATO Grade is invalid.";

        /// <summary>
        /// Error shown when organisation is required but missing.
        /// </summary>
        public const string ErrorOrganisationRequired = "Organisation is required.";

        /// <summary>
        /// Error shown when group is required but missing.
        /// </summary>
        public const string ErrorGroupRequired = "Group is required.";

        /// <summary>
        /// Error shown when user type is required but missing.
        /// </summary>
        public const string ErrorUserTypeRequired = "User type is required.";

        /// <summary>
        /// Error shown when sub status is required but missing.
        /// </summary>
        public const string ErrorSubstatusRequired = "Sub status is required.";

        /// <summary>
        /// Error shown when NATO organisation is required but missing.
        /// </summary>
        public const string ErrorNatoOrganisationRequired = "NATO Organisation is required.";

        /// <summary>
        /// Error shown when Support Staff is required but missing.
        /// </summary>
        public const string ErrorSupportStaffRequired = "Support Staff is required.";

        /// <summary>
        /// Error shown when Status is not a valid value.
        /// </summary>
        public const string ErrorStatusInvalid = "Status is invalid.";

        /// <summary>
        /// Error shown when Sub Status is not a valid value.
        /// </summary>
        public const string ErrorSubstatusInvalid = "Sub Status is invalid.";

        /// <summary>
        /// Error show when the email address is already in use in the CMS
        /// </summary>
        public const string ErrorEmailAlreadyTaken = "Email already in use. Please use another.";

        /// <summary>
        /// Error shown when all address line fields are left blank.
        /// </summary>
        public const string ErrorNonNatoCommunity = "The selected nationality is not allowed when Status is NATO.";

        /// <summary>
        /// Error shown when the military service field is required but missing.
        /// </summary>
        public const string ErrorMilitaryServiceRequired = "Military Service is required.";

        /// <summary>
        /// Error shown when the requested military service does not exist.
        /// </summary>
        public const string ErrorMilitaryServiceNotExist = "Military Service does not exist.";

        /// <summary>
        /// Error shown when the requested support staff is invalid.
        /// </summary>
        public const string ErrorInvalidSupportStaff = "The selected Support Staff is invalid.";

        /// <summary>
        /// Error shown when the user has selected 'NHQC3S', but not a user type.
        /// </summary>
        public const string ErrorNHQ3CSUserTypeRequired = "User Type is required for NHQC3S users.";

        /// <summary>
        /// Error shown when the user has not selected an allowed NHQC3S user type.
        /// </summary>
        public const string ErrorNHQ3CSIncorrectUserType = "User Type for NHQC3S user is incorrect.";

        /// <summary>
        /// Error shown when the user has chosen a user type that is not allowed for the request.
        /// </summary>
        public const string ErrorIncorrectUserType = "User Type is incorrect.";

        /// <summary>
        /// Error shown when Office Symbol is required but missing.
        /// </summary>
        public const string ErrorOfficeSymbolRequired = "Office Symbol is required.";

        /// <summary>
        /// Error shown when Office Symbol is provided but is invalid.
        /// </summary>
        public const string ErrorOfficeSymbolInvalid = "Office Symbol is invalid.";

        /// <summary>
        /// The request to be validated.
        /// </summary>
        private readonly IAccessRequest _accessRequest;

        /// <summary>
        /// The result of the validation.
        /// </summary>
        private readonly AccessRequestValidationResult _result;

        /// <summary>
        /// Unit of Work used for database interaction.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Request access service for performing operations related to requesting access to the system.
        /// </summary>
        private readonly RequestAccessService _requestAccessService;

        /// <summary>
        /// The roles that non-NHQC3s user types are allowed to use.
        /// </summary>
        private readonly IEnumerable<Role> _allowedNonNhqc3sUserTypes = new List<Role> { Role.NatoHeadOfDelegation, Role.NatoUser };

        /// <summary>
        /// The roles that NHQC3s user types are allowed to use.
        /// </summary>
        private readonly IEnumerable<Role> _allowedNhqc3sUserTypes = new List<Role> { Role.GroupManager, Role.NatoUser };

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidator"/> class.
        /// </summary>
        /// <param name="viewModel">The access request to be validated.</param>
        /// <param name="unitOfWork">Unit of work this validator will use to make checks in the database</param>
        public AccessRequestValidator(IAccessRequest viewModel, UnitOfWork unitOfWork)
        {
            _accessRequest = viewModel;
            _result = new AccessRequestValidationResult();
            _unitOfWork = unitOfWork;
            _requestAccessService = new RequestAccessService(_unitOfWork);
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
            ValidateUserTypeField();
            return _result;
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

        /// <summary>
        /// Validate the user type field, if it has a value and is not NHQC3S.
        /// </summary>
        private void ValidateUserTypeField()
        {
            if (_accessRequest.UserType.HasValue)
            {
                if (_accessRequest.OrganisationId.HasValue && _accessRequest.OrganisationId != (int)NatoOrganisations.NHQC3S)
                {
                    if (_accessRequest.GroupId.HasValue)
                    {
                        if (!UserTypeIsCorrect())
                        {
                            _result.AddFieldError(
                                GetFieldName<IAccessRequest, Role?>(field => field.UserType),
                                ErrorIncorrectUserType);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Return a boolean value as to whether a standard non-NHQC3S request has selected the correct user type.
        /// </summary>
        /// <returns>Boolean value as to whether the correct user type has been selected.</returns>
        private bool UserTypeIsCorrect()
        {
            var userTypeIsCorrect = false;
            var group = _unitOfWork.GetRepository<Group>().Get(_accessRequest.GroupId.Value);
            var nation = _unitOfWork.GetRepository<Nation>().Get(_accessRequest.NationId);
            var groupHasUsers = _requestAccessService.GroupHasUsersExcludingGroupManagers(group, nation);
            if (!groupHasUsers)
            {
                userTypeIsCorrect = _accessRequest.UserType == Role.NatoHeadOfDelegation;
            }
            else
            {
                userTypeIsCorrect = _allowedNonNhqc3sUserTypes.Any(type => type == _accessRequest.UserType);
            }

            return userTypeIsCorrect;
        }

        /// <summary>
        /// Checks to see if the email address is already in use
        /// </summary>
        private void ValidateEmailAddressNotUsed()
        {
            if (_accessRequest.Email != null)
            {
                var emailToCheck = _accessRequest.Email.Trim();
                var userRepository = _unitOfWork.GetRepository<User>();

                var emailMatches = userRepository.Get(u => u.Email == emailToCheck);
                if (emailMatches.Any())
                {
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, string>(field => field.Email),
                        ErrorEmailAlreadyTaken);
                }
            }
        }

        /// <summary>
        /// Checks to see if at least one of address line 1, 2 or 3 is filled in.
        /// </summary>
        private void ValidateAddressLineFields()
        {
            if (string.IsNullOrWhiteSpace(_accessRequest.AddressLine1)
                && string.IsNullOrWhiteSpace(_accessRequest.AddressLine2)
                && string.IsNullOrWhiteSpace(_accessRequest.AddressLine3))
            {
                _result.AddGlobalError(ErrorAddressLineRequired);
            }
        }

        /// <summary>
        /// Validates organisation fields depending on if NATO was chosen or not.
        /// </summary>
        private void ValidateOrganisationFields()
        {
            if (_accessRequest.Status == Statuses.NATO)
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
            switch (_accessRequest.OrganisationId)
            {
                case null:
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, int?>(field => field.OrganisationId),
                        ErrorNatoOrganisationRequired);
                    break;
                case (int)NatoOrganisations.NHQC3S:
                    ValidateSupportStaffField();
                    ValidateNHQC3SUserTypeField();
                    break;
                default:
                    ValidateGroupUserTypeFields();
                    break;
            }
        }

        /// <summary>
        /// Validate the User Type field when the NHQC3S Organisation is selected.
        /// </summary>
        private void ValidateNHQC3SUserTypeField()
        {
            if (_accessRequest.OrganisationId == (int)NatoOrganisations.NHQC3S)
            {
                if (_accessRequest.UserType == null)
                {
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, Role?>(field => field.UserType),
                        ErrorNHQ3CSUserTypeRequired);
                }
                else
                {
                    if (_accessRequest.AssociatedBodyId != null)
                    {
                        var supportStaff = _unitOfWork.GetRepository<SupportStaff>().Get(_accessRequest.AssociatedBodyId.Value);
                        if (!_requestAccessService.SupportStaffGroupHasGroupManager(supportStaff)
                            && _accessRequest.UserType != Role.GroupManager)
                        {
                            _result.AddFieldError(
                                GetFieldName<IAccessRequest, Role?>(field => field.UserType),
                                ErrorNHQ3CSIncorrectUserType);
                        }
                        else
                        {
                            if (!_allowedNhqc3sUserTypes.Any(role => role == _accessRequest.UserType))
                            {
                                _result.AddFieldError(
                                    GetFieldName<IAccessRequest, Role?>(field => field.UserType),
                                    ErrorNHQ3CSIncorrectUserType);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Validates the Support Staff field to make sure it is required.
        /// </summary>
        private void ValidateSupportStaffField()
        {
            var supportStaffService = new SupportStaffService(_unitOfWork);
            if (_accessRequest.AssociatedBodyId == null)
            {
                _result.AddFieldError(
                    GetFieldName<IAccessRequest, int?>(field => field.AssociatedBodyId),
                    ErrorSupportStaffRequired);
            }
            else
            {
                var supportStaffsWithGroup = supportStaffService.GetSupportStaffWithGroups();
                if (!supportStaffsWithGroup.Any(supportStaff => supportStaff.Id == _accessRequest.AssociatedBodyId.Value))
                {
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, int?>(field => field.AssociatedBodyId),
                        ErrorInvalidSupportStaff);
                }
            }
        }

        /// <summary>
        /// Validates the group and user type fields to make sure they are required.
        /// </summary>
        private void ValidateGroupUserTypeFields()
        {
            if (_accessRequest.GroupId == null)
            {
                _result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.GroupId), ErrorGroupRequired);
            }

            if (_accessRequest.UserType == null)
            {
                _result.AddFieldError(
                    GetFieldName<IAccessRequest, Role?>(field => field.UserType),
                    ErrorUserTypeRequired);
            }
        }

        /// <summary>
        /// Validate the organisation field to make sure it is required.
        /// </summary>
        private void ValidateOrganisationField()
        {
            if (string.IsNullOrWhiteSpace(_accessRequest.Organisation))
            {
                _result.AddFieldError(
                    GetFieldName<IAccessRequest, string>(field => field.Organisation),
                    ErrorOrganisationRequired);
            }
        }

        /// <summary>
        /// Validates fields related to the choice of the Status field.
        /// </summary>
        private void ValidateStatusFields()
        {
            switch (_accessRequest.Status)
            {
                case Statuses.Industry:
                    ValidateTitleField();
                    break;
                case Statuses.National:
                    ValidateSubStatusField();
                    break;
                case Statuses.NATO:
                    ValidateNationalityFieldIsNato();
                    ValidateOfficeSymbolField();
                    ValidateSubStatusField();
                    break;
                default:
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, Statuses?>(field => field.Status),
                        ErrorStatusInvalid);
                    break;
            }
        }

        /// <summary>
        /// Validates the state of the Office Symbol field.
        /// </summary>
        private void ValidateOfficeSymbolField()
        {
            if (!_accessRequest.OfficeSymbolId.HasValue)
            {
                _result.AddFieldError(
                    GetFieldName<IAccessRequest, int?>(field => field.OfficeSymbolId),
                    ErrorOfficeSymbolRequired);
            }
            else
            {
                var officeSymbolExists = _unitOfWork
                    .GetRepository<OfficeSymbol>()
                    .Get(officeSymbol => officeSymbol.Id == _accessRequest.OfficeSymbolId.Value)
                    .Any();
                if (!officeSymbolExists)
                {
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, int?>(field => field.OfficeSymbolId),
                        ErrorOfficeSymbolInvalid);
                }
            }
        }

        /// <summary>
        /// Validates that the selected nationality is a NATO nationality. Called when Status is set to NATO.
        /// </summary>
        private void ValidateNationalityFieldIsNato()
        {
            if (_accessRequest.NationId != 0)
            {
                var selectedNationality = _unitOfWork.GetRepository<Nation>().Get(_accessRequest.NationId);
                if (!selectedNationality.Communities.Any(community => community.IsNatoCommunity))
                {
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, int>(field => field.NationId),
                        ErrorNonNatoCommunity);
                }
            }
            else
            {
                _result.AddFieldError(
                    GetFieldName<IAccessRequest, int>(field => field.NationId),
                    ErrorNonNatoCommunity);
            }
        }

        /// <summary>
        /// Validates the sub status field and fields related to its value.
        /// </summary>
        private void ValidateSubStatusField()
        {
            switch (_accessRequest.SubStatus)
            {
                case SubStatuses.Civilian:
                    ValidateTitleField();
                    ValidateNatoGradeCivilianField();
                    break;
                case SubStatuses.Military:
                    ValidateMilitaryServiceField();
                    ValidateRankField();
                    break;
                case null:
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, SubStatuses?>(field => field.SubStatus),
                        ErrorSubstatusRequired);
                    break;
                default:
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, SubStatuses?>(field => field.SubStatus),
                        ErrorSubstatusInvalid);
                    break;
            }
        }

        /// <summary>
        /// Validate the military service field to make sure it is required.
        /// </summary>
        private void ValidateMilitaryServiceField()
        {
            if (_accessRequest.MilitaryServiceId.HasValue)
            {
                var repo = _unitOfWork.GetRepository<MilitaryService>();
                try
                {
                    repo.Get(_accessRequest.MilitaryServiceId.Value);
                }
                catch (EntityNotFoundException)
                {
                    _result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.MilitaryServiceId), ErrorMilitaryServiceNotExist);
                }
            }
            else
            {
                _result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.MilitaryServiceId), ErrorMilitaryServiceRequired);
            }
        }

        /// <summary>
        /// Validate the rank field to make sure it is required.
        /// </summary>
        private void ValidateRankField()
        {
            if (_accessRequest.RankId == null)
            {
                _result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.RankId), ErrorRankRequired);
            }
        }

        /// <summary>
        /// Validate the title field to make sure it is required.
        /// </summary>
        private void ValidateTitleField()
        {
            if (_accessRequest.TitleId == null)
            {
                _result.AddFieldError(GetFieldName<IAccessRequest, int?>(field => field.TitleId), ErrorTitleRequired);
            }
        }

        /// <summary>
        /// Validate the NATO Grade (civilian) field to make sure it is required.
        /// </summary>
        private void ValidateNatoGradeCivilianField()
        {
            if (!_accessRequest.NatoGradeCivilianId.HasValue)
            {
                _result.AddFieldError(
                    GetFieldName<IAccessRequest, int?>(field => field.NatoGradeCivilianId),
                    ErrorNatoGradeRequired);
            }
            else
            {
                var natoGrade = _unitOfWork
                    .GetRepository<NatoRankTitle>()
                    .Get(natoRankTitle => natoRankTitle.Id == _accessRequest.NatoGradeCivilianId.Value)
                    .SingleOrDefault();
                if (natoGrade == null || natoGrade.RankOrTitle != RankTitle.NatoGradeCivilian)
                {
                    _result.AddFieldError(
                        GetFieldName<IAccessRequest, int?>(field => field.NatoGradeCivilianId),
                        ErrorNatoGradeInvalid);
                }
            }
        }
    }
}
