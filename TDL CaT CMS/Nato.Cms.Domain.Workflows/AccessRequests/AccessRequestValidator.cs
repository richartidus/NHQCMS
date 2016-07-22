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
    public class AccessRequestValidator : UserDetailsValidator
    {

        /// <summary>
        /// The request to be validated.
        /// </summary>
        private readonly IAccessRequestViewModel _accessRequest;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidator"/> class.
        /// </summary>
        /// <param name="viewModel">The access request to be validated.</param>
        /// <param name="unitOfWork">Unit of work this validator will use to make checks in the database</param>
        public AccessRequestValidator(IAccessRequestViewModel viewModel, UnitOfWork unitOfWork)
            : base(viewModel, unitOfWork)
        {
            _accessRequest = viewModel;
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
            return Result;
        }

        /// <summary>
        /// Validate the user type field, if it has a value and is not NHQC3S.
        /// </summary>
        private void ValidateUserTypeField()
        {
            if (_accessRequest.UserType == null)
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.UserType), ErrorUserTypeRequired);
            }
            else
            {
                var allowedRoles = new AllowedRolesBuilder(UnitOfWork)
                    .SetAccessRequest(_accessRequest)
                    .Build();

                if (allowedRoles.Contains(_accessRequest.UserType.Value) == false)
                {
                    Result.AddFieldError(nameof(IAccessRequestViewModel.UserType), ErrorIncorrectUserType);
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
                var userRepository = UnitOfWork.GetRepository<User>();

                var emailMatches = userRepository.Get(u => u.Email == emailToCheck);
                if (emailMatches.Any())
                {
                    Result.AddFieldError(nameof(IAccessRequestViewModel.Email), ErrorEmailAlreadyTaken);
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
                Result.AddGlobalError(ErrorAddressLineRequired);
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
                    Result.AddFieldError(nameof(IAccessRequestViewModel.OrganisationId), ErrorNatoOrganisationRequired);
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
            var supportStaffService = new SupportStaffService(UnitOfWork);
            if (_accessRequest.AssociatedBodyId == null)
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.AssociatedBodyId), ErrorSupportStaffRequired);
            }
            else
            {
                var supportStaffsWithGroup = supportStaffService.GetSupportStaffWithGroups();
                if (!supportStaffsWithGroup.Any(supportStaff => supportStaff.Id == _accessRequest.AssociatedBodyId.Value))
                {
                    Result.AddFieldError(nameof(IAccessRequestViewModel.AssociatedBodyId), ErrorInvalidSupportStaff);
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
                Result.AddFieldError(nameof(IAccessRequestViewModel.GroupId), ErrorGroupRequired);
            }
        }

        /// <summary>
        /// Validate the organisation field to make sure it is required.
        /// </summary>
        private void ValidateOrganisationField()
        {
            if (string.IsNullOrWhiteSpace(_accessRequest.Organisation))
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.Organisation), ErrorOrganisationRequired);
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
                    Result.AddFieldError(nameof(IAccessRequestViewModel.Status), ErrorStatusInvalid);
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
                    Result.AddFieldError(nameof(IAccessRequestViewModel.OfficeSymbolId), ErrorOfficeSymbolInvalid);
                }
                else
                {
                    var officeSymbol = UnitOfWork
                        .GetRepository<OfficeSymbol>()
                        .Get()
                        .SingleOrDefault(symbol => symbol.Id == _accessRequest.OfficeSymbolId.Value);

                    if (officeSymbol == null
                        || officeSymbol.NatoAgencies.Select(natoAgency => natoAgency.Id).Contains(_accessRequest.OrganisationId.Value) == false)
                    {
                        Result.AddFieldError(nameof(IAccessRequestViewModel.OfficeSymbolId), ErrorOfficeSymbolInvalid);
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
                var selectedNationality = UnitOfWork.GetRepository<Nation>().Get(_accessRequest.NationId);
                if (!selectedNationality.Communities.Any(community => community.IsNatoCommunity))
                {
                    Result.AddFieldError(nameof(IAccessRequestViewModel.NationId), ErrorNonNatoCommunity);
                }
            }
            else
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.NationId), ErrorNonNatoCommunity);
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
                    Result.AddFieldError(nameof(IAccessRequestViewModel.SubStatus), ErrorSubstatusRequired);
                    break;
                default:
                    Result.AddFieldError(nameof(IAccessRequestViewModel.SubStatus), ErrorSubstatusInvalid);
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
                var repo = UnitOfWork.GetRepository<MilitaryService>();
                try
                {
                    repo.Get(_accessRequest.MilitaryServiceId.Value);
                }
                catch (EntityNotFoundException)
                {
                    Result.AddFieldError(nameof(IAccessRequestViewModel.MilitaryServiceId), ErrorMilitaryServiceNotExist);
                }
            }
            else
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.MilitaryServiceId), ErrorMilitaryServiceRequired);
            }
        }

        /// <summary>
        /// Validate the rank field to make sure it is required.
        /// </summary>
        private void ValidateRankField()
        {
            if (_accessRequest.RankId == null)
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.RankId), ErrorRankRequired);
            }
        }

        /// <summary>
        /// Validate the title field to make sure it is required.
        /// </summary>
        private void ValidateTitleField()
        {
            if (_accessRequest.TitleId == null)
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.TitleId), ErrorTitleRequired);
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
                Result.AddFieldError(nameof(IAccessRequestViewModel.NatoGradeId), ErrorNatoGradeInvalid);
            }

            // When Status is NATO the NATO Grade is required. Add error if it is missing.
            else if (_accessRequest.Status == Statuses.NATO
                && _accessRequest.NatoGradeId.HasValue == false)
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.NatoGradeId), ErrorNatoGradeRequired);
            }

            // NATO Grade is required and has been supplied if this is reached; validate the supplied value.
            else if (_accessRequest.Status == Statuses.NATO)
            {
                var natoGrade = UnitOfWork
                    .GetRepository<NatoRankTitle>()
                    .Get(natoRankTitle => natoRankTitle.Id == _accessRequest.NatoGradeId.Value)
                    .SingleOrDefault();
                if (natoGrade == null || natoGrade.RankOrTitle != RankTitle.NatoGrade)
                {
                    Result.AddFieldError(nameof(IAccessRequestViewModel.NatoGradeId), ErrorNatoGradeInvalid);
                }
            }
        }
    }
}
