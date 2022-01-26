using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// Builder to convert <see cref="ConfigurationItemNewViewModel"/> to <see cref="ConfigurationItem"/>.
    /// </summary>
    public class ConfigurationItemDomainModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to build domain model from.
        /// </summary>
        private ConfigurationItemNewViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public ConfigurationItemDomainModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        /// <summary>
        /// Sets the view model to build a domain model for.
        /// </summary>
        /// <param name="viewModel">View model to build domain model from.</param>
        /// <returns>Updated builder.</returns>
        public ConfigurationItemDomainModelBuilder SetViewModel(ConfigurationItemNewViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Built domain model.</returns>
        public ConfigurationItem Build()
        {
            Validate();

            var documentOwner = _unitOfWork.GetRepository<DocumentOwner>().Get(_viewModel.DocumentOwnerId);
            var custodian = _unitOfWork.GetRepository<Account>().Get(_viewModel.CustodianId);
            var group = _unitOfWork.GetRepository<Group>().Get(_viewModel.GroupId);

            return new ConfigurationItem(_viewModel.Name, _viewModel.Abbreviation, documentOwner, custodian)
            {
                Group = group,
                Sponsored = _viewModel.Sponsored
            };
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
        }
    }
}