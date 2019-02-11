using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Nations
{
    /// <summary>
    /// Builder for constructing a <see cref="NationItemViewModel"/>.
    /// </summary>
    public class NationItemViewModelBuilder
    {
        /// <summary>
        /// Unit of work for access to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The nation that will construct the view model.
        /// </summary>
        private Nation _nation;

        /// <summary>
        /// The view model that will be reconstructed.
        /// </summary>
        /// <remarks>
        /// Only set in instances of an error, rebuilds the communities in the view model.
        /// </remarks>
        private NationItemViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NationItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        public NationItemViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), $"The unit of work cannot be null.");
        }

        /// <summary>
        /// Set the <see cref="Nation"/> model.
        /// </summary>
        /// <param name="nation">The model to set.</param>
        /// <returns>The builder, with the <see cref="Nation"/> model set.</returns>
        public NationItemViewModelBuilder WithDomainModel(Nation nation)
        {
            _nation = nation;
            return this;
        }

        /// <summary>
        /// Method for setting the view model, used in instances of an error, rebuilds the communities panel.
        /// </summary>
        /// <param name="viewModel">The view model to rebuild.</param>
        /// <returns>This builder.</returns>
        public NationItemViewModelBuilder WithViewModel(NationItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Construct a new <see cref="NationItemViewModel"/> from the values provided.
        /// </summary>
        /// <returns>View model constructed from the values provided.</returns>
        public NationItemViewModel Build()
        {
            var viewModel = default(NationItemViewModel);

            // If _viewModel is null, construct a new view model.
            if (_viewModel == null)
            {
                viewModel = new NationItemViewModel();

                // If the domain model has not been provided, construct a new model.
                if (_nation == null)
                {
                    viewModel.Communities = GetCommunitiesList();
                }
                else
                {
                    viewModel.Id = _nation.Id;
                    viewModel.Abbreviation = _nation.Abbreviation;
                    viewModel.Name = _nation.Name;
                    viewModel.ShortAbbreviation = _nation.ShortAbbreviation;
                    viewModel.Communities = GetCommunitiesForExistingNation();
                    viewModel.CommunityNames = _nation.Communities.Select(community => community.Name);

                    if (_nation.Releasabilities != null)
                    {
                        viewModel.ReleasabilityNames = _nation.Releasabilities
                            .OrderBy(releasability => releasability.DisplayName)
                            .Where(releasability => releasability.OriginatorsChoice == false)
                            .Select(releasability => releasability.DisplayName);

                        viewModel.OriginatorsChoicesNames = _nation.Releasabilities
                            .OrderBy(releasability => releasability.DisplayName)
                            .Where(releasability => releasability.OriginatorsChoice)
                            .Select(releasability => releasability.DisplayName)
                            .Distinct();
                    }
                }
            }
            else
            {
                viewModel = _viewModel;
                viewModel.Communities = GetCommunitiesList();
            }

            return viewModel;
        }

        /// <summary>
        /// Retrieve the list of all communities for a view model.
        /// </summary>
        /// <returns>List of communities for a view model, derived from a domain model.</returns>
        private IEnumerable<CheckableListTableViewModel> GetCommunitiesList()
        {
            var communities = _unitOfWork.GetRepository<Community>().Get();
            var checkedListTable = CheckableListTableHelpers.EntitiesToCheckableList(communities, community => community.Name);

            return checkedListTable;
        }

        /// <summary>
        /// Retrieve the list of all <see cref="Community"/>s for a view model, setting the <see cref="CheckableListTableViewModel.Checked"/>
        /// to true if necessary.
        /// </summary>
        /// <returns>List of all <see cref="Community"/>s for a view model, containing checked elements.</returns>
        private IEnumerable<CheckableListTableViewModel> GetCommunitiesForExistingNation()
        {
            var checkedListTable = GetCommunitiesList();
            foreach (var checkedListItem in checkedListTable)
            {
                if (_nation.Communities.Any(community => community.Id == checkedListItem.Id))
                {
                    checkedListItem.Checked = true;
                }
            }

            return checkedListTable;
        }
    }
}