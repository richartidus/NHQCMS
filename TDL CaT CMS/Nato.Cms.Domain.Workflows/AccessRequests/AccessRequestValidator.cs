using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.SharePointServices;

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
        /// Service to use when working with <see cref="SupportStaffService"/> entities.
        /// </summary>
        private readonly SupportStaffService _supportStaffService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestValidator"/> class.
        /// </summary>
        /// <param name="viewModel">The access request to be validated.</param>
        /// <param name="unitOfWork">Unit of work this validator will use to make checks in the database</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        public AccessRequestValidator(IAccessRequestViewModel viewModel, UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
            : base(viewModel, unitOfWork)
        {
            _accessRequest = viewModel;
            _supportStaffService = new SupportStaffService(unitOfWork, sharePointWebService);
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
            if (_accessRequest.AssociatedBodyId == null)
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.AssociatedBodyId), ErrorSupportStaffRequired);
            }
            else
            {
                var supportStaffsWithGroup = _supportStaffService.GetSupportStaffWithGroups();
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

            // Get the NHQC3S group to compare.
            var nhqc3sGroup = UnitOfWork.GetRepository<Group>()
                .UnderlyingDbSet()
                .Single(group => group.Name == "NHQC3S");

            if (_accessRequest.Status != Statuses.NATO &&
                _accessRequest.GroupId == nhqc3sGroup.Id)
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.GroupId), ErrorNonNatoRequestingNHQC3S);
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
                    break;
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
    }
}
