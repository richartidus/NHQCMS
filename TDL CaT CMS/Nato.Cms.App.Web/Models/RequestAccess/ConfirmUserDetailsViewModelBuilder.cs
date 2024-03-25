using System;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.RequestAccess
{
    /// <summary>
    /// Builder for building a <see cref="ConfirmUserDetailsViewModel"/>.
    /// </summary>
    public class ConfirmUserDetailsViewModelBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="Nation"/> entities.
        /// </summary>
        private readonly INationService _nationService;

        /// <summary>
        /// Service for interaction with <see cref="NatoRankTitle"/> entities.
        /// </summary>
        private readonly INatoRankTitleService _natoRankTitleService;

        /// <summary>
        /// Service for interaction with <see cref="NatoAgency"/> entities.
        /// </summary>
        private readonly INatoAgencyService _natoAgencyService;

        /// <summary>
        /// Service for interaction with <see cref="SupportStaff"/> entities.
        /// </summary>
        private readonly ISupportStaffService _supportStaffService;

        /// <summary>
        /// Service for interaction with <see cref="MultinationalOrganisation"/> entities.
        /// </summary>
        private readonly IMultinationalOrganisationService _multinationalOrganisationService;

        /// <summary>
        /// Service for interaction with <see cref="NatoBody"/> entities.
        /// </summary>
        private readonly INatoBodyService _natoBodyService;

        /// <summary>
        /// The view model to build the <see cref="ConfirmUserDetailsViewModel"/> with.
        /// </summary>
        private AccessRequestViewModel _accessRequestViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfirmUserDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="nationService">Service for interaction with <see cref="Nation"/> entities.</param>
        /// <param name="natoRankTitleService">Service for interaction with <see cref="NatoRankTitle"/> entities.</param>
        /// <param name="natoAgencyService">Service for interaction with <see cref="NatoAgency"/> entities.</param>
        /// <param name="supportStaffService">Service for interaction with <see cref="SupportStaff"/> entities.</param>
        /// <param name="multinationalOrganisationService">Service for interaction with <see cref="MultinationalOrganisation"/> entities.</param>
        /// <param name="natoBodyService">Service for interaction with <see cref="NatoBody"/> entities.</param>
        public ConfirmUserDetailsViewModelBuilder(
            INationService nationService,
            INatoRankTitleService natoRankTitleService,
            INatoAgencyService natoAgencyService,
            ISupportStaffService supportStaffService,
            IMultinationalOrganisationService multinationalOrganisationService,
            INatoBodyService natoBodyService)
        {
            _nationService = nationService
                ?? throw new ArgumentNullException(nameof(nationService), "Cannot be null");
            _natoRankTitleService = natoRankTitleService
                ?? throw new ArgumentNullException(nameof(natoRankTitleService), "Cannot be null");
            _natoAgencyService = natoAgencyService
                ?? throw new ArgumentNullException(nameof(natoAgencyService), "Cannot be null");
            _supportStaffService = supportStaffService
                ?? throw new ArgumentNullException(nameof(supportStaffService), "Cannot be null");
            _multinationalOrganisationService = multinationalOrganisationService
                ?? throw new ArgumentNullException(nameof(multinationalOrganisationService), "Cannot be null");
            _natoBodyService = natoBodyService
                ?? throw new ArgumentNullException(nameof(natoBodyService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the view model to build the <see cref="ConfirmUserDetailsViewModel"/> with.
        /// </summary>
        /// <param name="model">The model to build the <see cref="ConfirmUserDetailsViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        public ConfirmUserDetailsViewModelBuilder WithViewModel(AccessRequestViewModel model)
        {
            _accessRequestViewModel = model;
            return this;
        }

        /// <summary>
        /// Method for building and returning the view model.
        /// </summary>
        /// <returns>The <see cref="ConfirmUserDetailsViewModel"/>.</returns>
        public ConfirmUserDetailsViewModel Build()
        {
            Validate();
            var viewModel = new ConfirmUserDetailsViewModel(_accessRequestViewModel);

            if (_accessRequestViewModel.NationId != 0)
            {
                viewModel.Nationality = _nationService.Get(_accessRequestViewModel.NationId).Name;
            }
            else
            {
                viewModel.Nationality = string.Empty;
            }

            if (_accessRequestViewModel.DelegationId != null)
            {
                viewModel.Delegation = _nationService.Get(_accessRequestViewModel.DelegationId.Value).Name;
            }
            else
            {
                viewModel.Delegation = string.Empty;
            }

            if (!_accessRequestViewModel.OrganisationId.HasValue)
            {
                if (_accessRequestViewModel.Status == Statuses.MultinationalOrganisation &&
                    _accessRequestViewModel.MultinationalOrganisationId.HasValue)
                {
                    viewModel.Organisation = _multinationalOrganisationService.Get(_accessRequestViewModel.MultinationalOrganisationId.Value).Name;
                }
                else if (!string.IsNullOrWhiteSpace(_accessRequestViewModel.Organisation))
                {
                    viewModel.Organisation = _accessRequestViewModel.Organisation;
                }
                else
                {
                    viewModel.Organisation = string.Empty;
                }
            }
            else if (_accessRequestViewModel.OrganisationId.Value == (int)NatoOrganisations.NHQC3S &&
                _accessRequestViewModel.AssociatedBodyId.HasValue)
            {
                viewModel.Organisation = _supportStaffService.Get(_accessRequestViewModel.AssociatedBodyId.Value).Name;
            }
            else if (_accessRequestViewModel.OrganisationId.Value != (int)NatoOrganisations.NHQC3S)
            {
                viewModel.Organisation = _natoAgencyService.Get(_accessRequestViewModel.OrganisationId.Value).Name;
            }
            else
            {
                viewModel.Organisation = _natoBodyService.Get(_accessRequestViewModel.OrganisationId.Value).Name;
            }

            if (_accessRequestViewModel.TitleId.HasValue)
            {
                viewModel.TitleOrRank = _natoRankTitleService.Get(_accessRequestViewModel.TitleId.Value).Name;
            }
            else if (_accessRequestViewModel.RankId.HasValue)
            {
                viewModel.TitleOrRank = _natoRankTitleService.Get(_accessRequestViewModel.RankId.Value).Name;
            }
            else
            {
                viewModel.TitleOrRank = string.Empty;
            }

            return viewModel;
        }

        /// <summary>
        /// Method for ensuring that the builder is in a valid state to build the view model.
        /// </summary>
        private void Validate()
        {
            if (_accessRequestViewModel == null)
            {
                throw new BuilderException($"{nameof(WithViewModel)}, not called or given null.", nameof(_accessRequestViewModel));
            }
        }
    }
}