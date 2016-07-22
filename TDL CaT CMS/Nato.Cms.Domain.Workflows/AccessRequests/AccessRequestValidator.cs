using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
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
        /// Error shown when <see cref="IAccessRequest.NatoGradeId"/> is required but not selected.
        /// </summary>
        public const string ErrorNatoGradeRequired = "NATO Grade is required.";

        /// <summary>
        /// Error shown when <see cref="IAccessRequest.NatoGradeId"/> is provided but is invalid.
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
        /// Error shown when the user has chosen a user type that is not allowed for the request.
        /// </summary>
        public const string ErrorIncorrectUserType = "User Type is incorrect.";

        /// <summary>
        /// Error shown when Office Symbol is provided but is invalid.
        /// </summary>
        public const string ErrorOfficeSymbolInvalid = "Office Symbol is invalid.";

        /// <summary>
        /// The request to be validated.
        /// </summary>
        private readonly IAccessRequestViewModel _accessRequest;

        /// <summary>
        /// The result of the validation.
        /// </summary>
        private readonly AccessRequestValidationResult _result;

        /// <summary>
        /// Unit of Work used for database interaction.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidator"/> class.
        /// </summary>
        /// <param name="viewModel">The access request to be validated.</param>
        /// <param name="unitOfWork">Unit of work this validator will use to make checks in the database</param>
        public AccessRequestValidator(IAccessRequestViewModel viewModel, UnitOfWork unitOfWork)
        {
            _accessRequest = viewModel;
            _result = new AccessRequestValidationResult();
            _unitOfWork = unitOfWork;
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
            return _result;
        }

        /// <summary>
        /// Validate the user type field, if it has a value and is not NHQC3S.
        /// </summary>
        private void ValidateUserTypeField()
        {
            if (_accessRequest.UserType == null)
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.UserType), ErrorUserTypeRequired);
            }
            else
            {
                var allowedRoles = new AllowedRolesBuilder(_unitOfWork)
                    .SetAccessRequest(_accessRequest)
                    .Build();

                if (allowedRoles.Contains(_accessRequest.UserType.Value) == false)
                {
                    _result.AddFieldError(nameof(IAccessRequestViewModel.UserType), ErrorIncorrectUserType);
                }
            }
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
                    _result.AddFieldError(nameof(IAccessRequestViewModel.Email), ErrorEmailAlreadyTaken);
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
                ValidateGroupField();
                ValidateUserTypeField();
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
                    _result.AddFieldError(nameof(IAccessRequestViewModel.OrganisationId), ErrorNatoOrganisationRequired);
                    break;
                case (int)NatoOrganisations.NHQC3S:
                    ValidateSupportStaffField();
                    ValidateUserTypeField();
                    break;
                default:
                    ValidateGroupField();
                    ValidateUserTypeField();
                    break;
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
                _result.AddFieldError(nameof(IAccessRequestViewModel.AssociatedBodyId), ErrorSupportStaffRequired);
            }
            else
            {
                var supportStaffsWithGroup = supportStaffService.GetSupportStaffWithGroups();
                if (!supportStaffsWithGroup.Any(supportStaff => supportStaff.Id == _accessRequest.AssociatedBodyId.Value))
                {
                    _result.AddFieldError(nameof(IAccessRequestViewModel.AssociatedBodyId), ErrorInvalidSupportStaff);
                }
            }
        }

        /// <summary>
        /// Validates the group and user type fields to make sure they are required.
        /// </summary>
        private void ValidateGroupField()
        {
            if (_accessRequest.GroupId == null)
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.GroupId), ErrorGroupRequired);
            }
        }

        /// <summary>
        /// Validate the organisation field to make sure it is required.
        /// </summary>
        private void ValidateOrganisationField()
        {
            if (string.IsNullOrWhiteSpace(_accessRequest.Organisation))
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.Organisation), ErrorOrganisationRequired);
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
                    _result.AddFieldError(nameof(IAccessRequestViewModel.Status), ErrorStatusInvalid);
                    break;
            }
        }

        /// <summary>
        /// Validates the state of the Office Symbol field.
        /// </summary>
        private void ValidateOfficeSymbolField()
        {
            if (_accessRequest.OfficeSymbolId.HasValue)
            {
                // An office symbol cannot be selected if an agency has not been chosen.
                if (_accessRequest.OrganisationId.HasValue == false
                    || _accessRequest.OrganisationId.Value == (int)NatoOrganisations.NHQC3S)
                {
                    _result.AddFieldError(nameof(IAccessRequestViewModel.OfficeSymbolId), ErrorOfficeSymbolInvalid);
                }
                else
                {
                    var officeSymbol = _unitOfWork
                        .GetRepository<OfficeSymbol>()
                        .Get()
                        .SingleOrDefault(symbol => symbol.Id == _accessRequest.OfficeSymbolId.Value);

                    if (officeSymbol == null
                        || officeSymbol.NatoAgencies.Select(natoAgency => natoAgency.Id).Contains(_accessRequest.OrganisationId.Value) == false)
                    {
                        _result.AddFieldError(nameof(IAccessRequestViewModel.OfficeSymbolId), ErrorOfficeSymbolInvalid);
                    }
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
                    _result.AddFieldError(nameof(IAccessRequestViewModel.NationId), ErrorNonNatoCommunity);
                }
            }
            else
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.NationId), ErrorNonNatoCommunity);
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
                    ValidateNatoGradeField();
                    break;
                case SubStatuses.Military:
                    ValidateMilitaryServiceField();
                    ValidateRankField();
                    break;
                case null:
                    _result.AddFieldError(nameof(IAccessRequestViewModel.SubStatus), ErrorSubstatusRequired);
                    break;
                default:
                    _result.AddFieldError(nameof(IAccessRequestViewModel.SubStatus), ErrorSubstatusInvalid);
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
                    _result.AddFieldError(nameof(IAccessRequestViewModel.MilitaryServiceId), ErrorMilitaryServiceNotExist);
                }
            }
            else
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.MilitaryServiceId), ErrorMilitaryServiceRequired);
            }
        }

        /// <summary>
        /// Validate the rank field to make sure it is required.
        /// </summary>
        private void ValidateRankField()
        {
            if (_accessRequest.RankId == null)
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.RankId), ErrorRankRequired);
            }
        }

        /// <summary>
        /// Validate the title field to make sure it is required.
        /// </summary>
        private void ValidateTitleField()
        {
            if (_accessRequest.TitleId == null)
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.TitleId), ErrorTitleRequired);
            }
        }

        /// <summary>
        /// Validate the NATO Grade field to make sure it is required.
        /// </summary>
        private void ValidateNatoGradeField()
        {
            // NATO Grade should only be set if Status is NATO. Add error if it is set for non-NATO requests.
            if (_accessRequest.Status != Statuses.NATO
                && _accessRequest.NatoGradeId.HasValue)
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.NatoGradeId), ErrorNatoGradeInvalid);
            }

            // When Status is NATO the NATO Grade is required. Add error if it is missing.
            else if (_accessRequest.Status == Statuses.NATO
                && _accessRequest.NatoGradeId.HasValue == false)
            {
                _result.AddFieldError(nameof(IAccessRequestViewModel.NatoGradeId), ErrorNatoGradeRequired);
            }

            // NATO Grade is required and has been supplied if this is reached; validate the supplied value.
            else if (_accessRequest.Status == Statuses.NATO)
            {
                var natoGrade = _unitOfWork
                    .GetRepository<NatoRankTitle>()
                    .Get(natoRankTitle => natoRankTitle.Id == _accessRequest.NatoGradeId.Value)
                    .SingleOrDefault();
                if (natoGrade == null || natoGrade.RankOrTitle != RankTitle.NatoGrade)
                {
                    _result.AddFieldError(nameof(IAccessRequestViewModel.NatoGradeId), ErrorNatoGradeInvalid);
                }
            }
        }
    }
}
