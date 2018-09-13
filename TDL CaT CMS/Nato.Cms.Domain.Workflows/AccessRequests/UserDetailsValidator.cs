using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Class for validating the details of an account.
    /// </summary>
    public class UserDetailsValidator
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
        /// Error shown when <see cref="IUserDetailsViewModel.NatoGradeId"/> is required but not selected.
        /// </summary>
        public const string ErrorNatoGradeRequired = "NATO Grade is required.";

        /// <summary>
        /// Error shown when <see cref="IUserDetailsViewModel.NatoGradeId"/> is provided but is invalid.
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
        /// Error shown when a user tries to request access to NHQC3S as a Non-Nato user.
        /// </summary>
        public const string ErrorNonNatoRequestingNHQC3S = "Cannot request access to NHQC3S as a Non-Nato user.";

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
        /// Error shown when Status is not a valid value.
        /// </summary>
        public const string ErrorStatusInvalid = "Status is invalid.";

        /// <summary>
        /// View model to validate.
        /// </summary>
        private readonly IUserDetailsViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDetailsValidator"/> class.
        /// </summary>
        /// <param name="viewModel">The user details to be validated.</param>
        /// <param name="unitOfWork">Unit of work this validator will use to make checks in the database</param>
        public UserDetailsValidator(IUserDetailsViewModel viewModel, UnitOfWork unitOfWork)
        {
            _viewModel = viewModel;
            Result = new AccessRequestValidationResult();
            UnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the result of the validation.
        /// </summary>
        protected AccessRequestValidationResult Result { get; private set; }

        /// <summary>
        /// Gets the unit of Work used for database interaction.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Runs the validation logic and returns the result.
        /// </summary>
        /// <returns>Results of the validation.</returns>
        public virtual AccessRequestValidationResult Validate()
        {
            ValidateAddressLineFields();
            ValidateStatusFields();
            ValidateOrganisationFields();

            return Result;
        }

        /// <summary>
        /// Checks to see if at least one of address line 1, 2 or 3 is filled in.
        /// </summary>
        private void ValidateAddressLineFields()
        {
            if (string.IsNullOrWhiteSpace(_viewModel.AddressLine1)
               && string.IsNullOrWhiteSpace(_viewModel.AddressLine2)
               && string.IsNullOrWhiteSpace(_viewModel.AddressLine3))
            {
                Result.AddGlobalError(ErrorAddressLineRequired);
            }
        }

        /// <summary>
        /// Validates organisation fields depending on if NATO was chosen or not.
        /// </summary>
        private void ValidateOrganisationFields()
        {
            if (_viewModel.Status != Statuses.NATO && _viewModel.Status != Statuses.MultinationalOrganisation)
            {
                ValidateOrganisationField();
            }
        }

        /// <summary>
        /// Validate the organisation field to make sure it is required.
        /// </summary>
        private void ValidateOrganisationField()
        {
            if (string.IsNullOrWhiteSpace(_viewModel.Organisation))
            {
                Result.AddFieldError(nameof(IAccessRequestViewModel.Organisation), ErrorOrganisationRequired);
            }
        }

        /// <summary>
        /// Validates fields related to the choice of the Status field.
        /// </summary>
        private void ValidateStatusFields()
        {
            switch (_viewModel.Status)
            {
                case Statuses.Industry:
                    ValidateTitleField();
                    break;
                case Statuses.National:
                    ValidateSubStatusField();
                    break;
                case Statuses.NATO:
                    ValidateSubStatusField();
                    ValidateOfficeSymbolField();
                    break;
                case Statuses.MultinationalOrganisation:
                    ValidateSubStatusField();
                    break;
                default:
                    Result.AddFieldError(nameof(IUserDetailsViewModel.Status), ErrorStatusInvalid);
                    break;
            }
        }

        /// <summary>
        /// Validates the sub status field and fields related to its value.
        /// </summary>
        private void ValidateSubStatusField()
        {
            switch (_viewModel.SubStatus)
            {
                case SubStatuses.Civilian:
                    ValidateTitleField();
                    ValidateNatoGradeField();
                    break;
                case SubStatuses.Military:
                    ValidateRankField();
                    ValidateMilitaryServiceField();
                    break;
                case null:
                    Result.AddFieldError(nameof(IUserDetailsViewModel.SubStatus), ErrorSubstatusRequired);
                    break;
                default:
                    Result.AddFieldError(nameof(IUserDetailsViewModel.SubStatus), ErrorSubstatusInvalid);
                    break;
            }
        }

        /// <summary>
        /// Validate the title field to make sure it is required.
        /// </summary>
        private void ValidateTitleField()
        {
            if (_viewModel.TitleId == null)
            {
                Result.AddFieldError(nameof(IUserDetailsViewModel.TitleId), ErrorTitleRequired);
            }
        }

        /// <summary>
        /// Validate the military service field to make sure it is required.
        /// </summary>
        private void ValidateMilitaryServiceField()
        {
            if (_viewModel.MilitaryServiceId.HasValue)
            {
                var repo = UnitOfWork.GetRepository<MilitaryService>();
                try
                {
                    repo.Get(_viewModel.MilitaryServiceId.Value);
                }
                catch (EntityNotFoundException)
                {
                    Result.AddFieldError(nameof(IUserDetailsViewModel.MilitaryServiceId), ErrorMilitaryServiceNotExist);
                }
            }
            else
            {
                Result.AddFieldError(nameof(IUserDetailsViewModel.MilitaryServiceId), ErrorMilitaryServiceRequired);
            }
        }

        /// <summary>
        /// Validate the NATO Grade field to make sure it is required.
        /// </summary>
        private void ValidateNatoGradeField()
        {
            // NATO Grade should only be set if Status is NATO. Add error if it is set for non-NATO requests.
            if (_viewModel.Status != Statuses.NATO
                && _viewModel.NatoGradeId.HasValue)
            {
                Result.AddFieldError(nameof(IUserDetailsViewModel.NatoGradeId), ErrorNatoGradeInvalid);
            }

            // When Status is NATO the NATO Grade is required. Add error if it is missing.
            else if (_viewModel.Status == Statuses.NATO
                && _viewModel.NatoGradeId.HasValue == false)
            {
                Result.AddFieldError(nameof(IUserDetailsViewModel.NatoGradeId), ErrorNatoGradeRequired);
            }

            // NATO Grade is required and has been supplied if this is reached; validate the supplied value.
            else if (_viewModel.Status == Statuses.NATO)
            {
                var natoGrade = UnitOfWork
                    .GetRepository<NatoRankTitle>()
                    .Get(natoRankTitle => natoRankTitle.Id == _viewModel.NatoGradeId.Value)
                    .SingleOrDefault();
                if (natoGrade == null || natoGrade.RankOrTitle != RankTitle.NatoGrade)
                {
                    Result.AddFieldError(nameof(IUserDetailsViewModel.NatoGradeId), ErrorNatoGradeInvalid);
                }
            }
        }

        /// <summary>
        /// Validates the state of the Office Symbol field.
        /// </summary>
        private void ValidateOfficeSymbolField()
        {
            if (_viewModel.OfficeSymbolId.HasValue)
            {
                // An office symbol cannot be selected if an organisation has not been chosen.
                if (_viewModel.OrganisationId.HasValue == false)
                {
                    Result.AddFieldError(nameof(IUserDetailsViewModel.OfficeSymbolId), ErrorOfficeSymbolInvalid);
                }
                else
                {
                    var officeSymbol = UnitOfWork
                        .GetRepository<OfficeSymbol>()
                        .Get()
                        .SingleOrDefault(symbol => symbol.Id == _viewModel.OfficeSymbolId.Value);

                    if (officeSymbol == null
                        || (officeSymbol.NatoAgencies.Select(natoAgency => natoAgency.Id).Contains(_viewModel.OrganisationId.Value) == false
                            && officeSymbol.NatoBodies.Select(natoBody => natoBody.Id).Contains(_viewModel.OrganisationId.Value) == false
                            && (officeSymbol.IncludesNhqc3s && _viewModel.OrganisationId.Value == (int)NatoOrganisations.NHQC3S) == false))
                    {
                        Result.AddFieldError(nameof(IUserDetailsViewModel.OfficeSymbolId), ErrorOfficeSymbolInvalid);
                    }
                }
            }
        }

        /// <summary>
        /// Validate the rank field to make sure it is required.
        /// </summary>
        private void ValidateRankField()
        {
            if (_viewModel.RankId == null)
            {
                Result.AddFieldError(nameof(IUserDetailsViewModel.RankId), ErrorRankRequired);
            }
        }
    }
}
