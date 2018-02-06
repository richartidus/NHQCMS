using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    /// <summary>
    /// Builder for constructing <see cref="ReleasabilityViewModel"/> entities.
    /// </summary>
    public class ReleasabilityViewModelBuilder
    {
        /// <summary>
        /// Unit of Work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The releasability that the view model will be constructed with.
        /// </summary>
        private Releasability _releasability;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ReleasabilityViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the domain model to create the view model from.
        /// </summary>
        /// <param name="releasability">Domain model to use.</param>
        /// <returns>The current builder object.</returns>
        public ReleasabilityViewModelBuilder WithDomainModel(Releasability releasability)
        {
            _releasability = releasability;
            return this;
        }

        /// <summary>
        /// Builds a new <see cref="ReleasabilityViewModel"/>.
        /// </summary>
        /// <returns>A new <see cref="ReleasabilityViewModel"/>.</returns>
        public ReleasabilityViewModel Build()
        {
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(_unitOfWork);

            var model = new ReleasabilityViewModel
            {
                Id = _releasability == null ? default(int) : _releasability.Id,
                Name = _releasability == null ? string.Empty : _releasability.Name,
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel())
            };

            CheckSelectedCommunitiesAndNations(model);

            return model;
        }

        /// <summary>
        /// Check the <see cref="Community"/>  and <see cref="Nation"/> entities that have already been selected
        /// for a <see cref="ReleasabilityViewModel"/>.
        /// </summary>
        /// <param name="viewModel">View model to check existing <see cref="Community"/> and <see cref="Nation"/> entities for.</param>
        private void CheckSelectedCommunitiesAndNations(ReleasabilityViewModel viewModel)
        {
            if (_releasability != null)
            {
                foreach (var community in _releasability.Communities)
                {
                    viewModel.Members.CommunitiesList.Single(listItem => listItem.Id == community.Id).Checked = true;
                }

                foreach (var nation in _releasability.Nations)
                {
                    viewModel.Members.NationsList.Single(listItem => listItem.Id == nation.Id).Checked = true;
                }
            }
        }
    }
}