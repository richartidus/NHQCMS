using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    /// <summary>
    /// Builder for the <see cref="Releasability"/> entity.
    /// </summary>
    public class ReleasabilityDomainModelBuilder
    {
        /// <summary>
        /// Unit of Work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to construct the domain model with.
        /// </summary>
        private ReleasabilityViewModel _viewModel;

        /// <summary>
        /// Existing domain model to construct the domain model with.
        /// </summary>
        private Releasability _releasability;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ReleasabilityDomainModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the view model to create the domain model from.
        /// </summary>
        /// <param name="viewModel">View model to construct the domain model from.</param>
        /// <returns>The current builder object.</returns>
        public ReleasabilityDomainModelBuilder WithViewModel(ReleasabilityViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Sets the existing domain model to create the new domain model from.
        /// </summary>
        /// <param name="domainModel">Existing domain model to create the domain model from. </param>
        /// <returns>The current builder object.</returns>
        public ReleasabilityDomainModelBuilder WithDomainModel(Releasability domainModel)
        {
            _releasability = domainModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Domain model, constructed from the provided options.</returns>
        public Releasability Build()
        {
            Validate();
            var releasability = default(Releasability);
            if (_releasability == null)
            {
                releasability = new Releasability(_viewModel.Name, _viewModel.Id);
            }
            else
            {
                releasability = _unitOfWork.GetRepository<Releasability>().Get(_releasability.Id);
            }

            releasability.Name = _viewModel.Name;
            AssociateCommunitiesAndNations(releasability);

            return releasability;
        }

        /// <summary>
        /// Associates the <see cref="Community"/> and <see cref="Nation"/> entities to
        /// the <see cref="Releasability"/>.
        /// </summary>
        /// <param name="releasability">
        /// Releasability to associate the <see cref="Community"/> and
        /// <see cref="Nation"/> entities.
        /// </param>
        private void AssociateCommunitiesAndNations(Releasability releasability)
        {
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(
                _unitOfWork.GetRepository<Community>(),
                _unitOfWork.GetRepository<Nation>());

            releasability.Communities.Clear();
            releasability.Nations.Clear();

            releasabilityMembersHelper
                .AddCheckedCommunitiesToReleasability(releasability, _viewModel.Members.CommunitiesList);

            releasabilityMembersHelper
                .AddCheckedNationsToReleasability(releasability, _viewModel.Members.NationsList);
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
    }
}