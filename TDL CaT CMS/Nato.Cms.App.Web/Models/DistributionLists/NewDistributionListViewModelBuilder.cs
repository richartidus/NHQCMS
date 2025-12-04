using System;
using System.Linq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// Builder to create <see cref="NewDistributionListViewModel"/> objects.
    /// </summary>
    public class NewDistributionListViewModelBuilder
    {
        /// <summary>
        /// The url for the retrieval of the controller url.
        /// </summary>
        private const string DistributionListControllerUrl = "DistributionList";

        /// <summary>
        /// Service to use when working with <see cref="User"/> objects.
        /// </summary>
        private readonly IUserService _userService;

        /// <summary>
        /// URL service to use when creating URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// View model being built.
        /// </summary>
        private NewDistributionListViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewDistributionListViewModelBuilder"/> class.
        /// </summary>
        /// <param name="userService">Service to use when working with <see cref="User"/> objects.</param>
        /// <param name="urlService">URL service to use when creating URLs.</param>
        public NewDistributionListViewModelBuilder(IUserService userService, IUrlService urlService)
        {
            if (userService == null)
            {
                throw new ArgumentNullException(nameof(userService));
            }

            if (urlService == null)
            {
                throw new ArgumentNullException(nameof(urlService));
            }

            _userService = userService;
            _urlService = urlService;
        }

        /// <summary>
        /// Sets the <see cref="NewDistributionListViewModel"/> to populate.
        /// </summary>
        /// <param name="viewModel">View model to populate.</param>
        /// <returns>Updated builder.</returns>
        /// <remarks>Optional. If not specified, a new view model will be used instead.</remarks>
        public NewDistributionListViewModelBuilder SetViewModel(NewDistributionListViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Creates a new <see cref="NewDistributionListViewModel"/>.
        /// </summary>
        /// <returns>Populated view model.</returns>
        public NewDistributionListViewModel Build()
        {
            // Create a view model if one has not been provided.
            if (_viewModel == null)
            {
                _viewModel = new NewDistributionListViewModel();
            }

            PopulateIncludedUsers();
            PopulateIncludedUserUrls();

            return _viewModel;
        }

        /// <summary>
        /// Populates the selected users in the view model.
        /// </summary>
        /// <remarks>Needed to re-populate the selected user display names, since these are not posted back.</remarks>
        private void PopulateIncludedUsers()
        {
            // Get selected users from the data store so their names can be re-populated.
            var domainUsers = _viewModel.IncludedUsers.SelectedUsers
                .Select(includedUserViewModel => _userService.Get(includedUserViewModel.Id));

            // Convert the user models to the people picker view model, and re-add them to the model.
            _viewModel.IncludedUsers.SelectedUsers = domainUsers
                .Select(domainUser => new PeoplePickerItemViewModel(domainUser));
        }

        /// <summary>
        /// Populate the URL properties of the selected users view model.
        /// </summary>
        private void PopulateIncludedUserUrls()
        {
            /*
            _viewModel.IncludedUsers.AutoCompleteAction = _urlService.GetAbsoluteUrl(
                DistributionListControllerUrl, nameof(DistributionListController.SearchNatoUsers));
            _viewModel.IncludedUsers.NewRowAction = _urlService.GetAbsoluteUrl(
                DistributionListControllerUrl, nameof(DistributionListController.GetIncludedUserRow));
            */
        }
    }
}
