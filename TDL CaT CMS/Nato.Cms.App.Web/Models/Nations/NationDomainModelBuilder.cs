using System;
using System.Collections.Generic;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Nations
{
    /// <summary>
    /// Builder for constructing <see cref="Nation"/> objects from <see cref="NationItemViewModel"/>.
    /// </summary>
    public class NationDomainModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The view model that the <see cref="Nation"/> will be constructed from.
        /// </summary>
        private NationItemViewModel _viewModel;

        /// <summary>
        /// The domain model that the <see cref="Nation"/> will be constructed from.
        /// </summary>
        private Nation _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NationDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        public NationDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), $"The unit of work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Set the <see cref="NationItemViewModel"/> model.
        /// </summary>
        /// <param name="viewModel">The model to set.</param>
        /// <returns>The builder, with the <see cref="NationItemViewModel"/> model set.</returns>
        public NationDomainModelBuilder WithViewModel(NationItemViewModel viewModel)
        {
            _viewModel = viewModel;

            return this;
        }

        /// <summary>
        /// Set the <see cref="Nation"/> model.
        /// </summary>
        /// <param name="nation">The model to set.</param>
        /// <returns>The builder, with the <see cref="Nation"/> model set. </returns>
        public NationDomainModelBuilder WithDomainModel(Nation nation)
        {
            _domainModel = nation;

            return this;
        }

        /// <summary>
        /// Construct a new <see cref="Nation"/> from the values provided.
        /// </summary>
        /// <returns>View model constructed from the values provided.</returns>
        public Nation Build()
        {
            Validate();

            var nation = default(Nation);

            // If the domain model has not been provided, create a new one.
            if (_domainModel == null)
            {
                nation = new Nation(_viewModel.Name);
            }
            else
            {
                var nationRepository = _unitOfWork.GetRepository<Nation>();
                nation = nationRepository.Get(_domainModel.Id);
                nationRepository.LoadCollection(nation, e => e.Communities);
            }

            nation.Name = _viewModel.Name;
            nation.Abbreviation = _viewModel.Abbreviation;
            nation.ShortAbbreviation = _viewModel.ShortAbbreviation;
            nation.Communities = ConvertCommunitiesListToDomainModel(_viewModel.Communities);

            return nation;
        }

        /// <summary>
        /// Validate that the builder is in a state to build.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException("View Model cannot be null", nameof(_viewModel));
            }
        }

        /// <summary>
        /// Retrieve all of the <see cref="Community"/> entities that have been selected within the view model.
        /// </summary>
        /// <param name="communityViewModels">View models containing which communities have been selected.</param>
        /// <returns>All of the communities that have been selected within the view model.</returns>
        private ICollection<Community> ConvertCommunitiesListToDomainModel(IEnumerable<CheckableListTableViewModel> communityViewModels)
        {
            var communities = new List<Community>();
            var communityRepo = _unitOfWork.GetRepository<Community>();
            if (communityViewModels != null)
            {
                foreach (var communityViewModel in communityViewModels)
                {
                    if (communityViewModel.Checked)
                    {
                        var community = communityRepo.Get(communityViewModel.Id);
                        communities.Add(community);
                    }
                }
            }

            return communities;
        }
    }
}
