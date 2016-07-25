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
        public override AccessRequestValidationResult Validate()
        {
            base.Validate();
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
                case Statuses.NATO:
                    ValidateNationalityFieldIsNato();
                    ValidateOfficeSymbolField();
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
        /// Validate the title field to make sure it is required.
        /// </summary>
        private void ValidateTitleField()
        {
            if (_accessRequest.TitleId == null)
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.TitleId), ErrorTitleRequired);
            }
        }
    }
}
