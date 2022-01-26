using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// Builder to convert <see cref="ConfigurationItemUpdateViewModel"/> to <see cref="ConfigurationItem"/>.
    /// </summary>
    public class UpdateConfigurationItemDomainModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to update domain model with.
        /// </summary>
        private ConfigurationItemUpdateViewModel _viewModel;

        /// <summary>
        /// Existing domain model to update.
        /// </summary>
        private ConfigurationItem _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateConfigurationItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateConfigurationItemDomainModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <summary>
        /// Sets the view model to update a domain model with.
        /// </summary>
        /// <param name="viewModel">View model to update domain model from.</param>
        /// <returns>Updated builder.</returns>
        public UpdateConfigurationItemDomainModelBuilder SetViewModel(ConfigurationItemUpdateViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        public UpdateConfigurationItemDomainModelBuilder SetDomainModel(ConfigurationItem domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Built domain model.</returns>
        public ConfigurationItem Build()
        {
            Validate();

            _domainModel.Name = _viewModel.Name;
            _domainModel.Abbreviation = _viewModel.Abbreviation;
            _domainModel.Sponsored = _viewModel.Sponsored;

            _domainModel.DocumentOwner = _unitOfWork.GetRepository<DocumentOwner>().Get(_viewModel.DocumentOwnerId);
            _domainModel.Custodian = _unitOfWork.GetRepository<Account>().Get(_viewModel.CustodianId);

            return _domainModel;
        }

        /// <summary>
        /// Validates the builder to ensure it is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException($"{nameof(SetViewModel)} not called or is null.", nameof(SetViewModel));
            }

            if (_domainModel == null)
            {
                throw new BuilderException($"{nameof(SetDomainModel)} not called or is null.", nameof(SetDomainModel));
            }
        }
    }
}