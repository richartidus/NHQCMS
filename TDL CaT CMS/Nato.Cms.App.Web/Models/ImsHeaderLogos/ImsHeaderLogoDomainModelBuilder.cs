using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.ImsHeaderLogos
{
    /// <summary>
    /// Class for constructing a <see cref="ImsHeaderLogo"/>.
    /// </summary>
    public class ImsHeaderLogoDomainModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to construct the domain model with.
        /// </summary>
        private ImsHeaderLogoViewModelBase _viewModel;

        /// <summary>
        /// Existing domain model to construct and update the domain model with.
        /// </summary>
        private ImsHeaderLogo _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ImsHeaderLogoDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), $"Unit of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the existing view model to create the new domain model from.
        /// </summary>
        /// <param name="viewModel">View model to create the domain model from.</param>
        /// <returns>The current builder object.</returns>
        public ImsHeaderLogoDomainModelBuilder WithViewModel(ImsHeaderLogoViewModelBase viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Sets the existing domain model to create the new domain model from.
        /// </summary>
        /// <param name="domainModel">Domain model to create the domain model from.</param>
        /// <returns>The current builder object.</returns>
        public ImsHeaderLogoDomainModelBuilder WithDomainModel(ImsHeaderLogo domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Domain model, constructed from the provided options.</returns>
        public ImsHeaderLogo Build()
        {
            Validate();

            var associatedImsDocumentType = _unitOfWork.GetRepository<ImsDocumentType>().Get()
               .FirstOrDefault(imsDocumentType => imsDocumentType.Id == _viewModel.ImsDocumentTypeId);

            var imsHeaderLogo = default(ImsHeaderLogo);
            if (_domainModel == null)
            {
                imsHeaderLogo = new ImsHeaderLogo();
            }
            else
            {
                imsHeaderLogo = _unitOfWork.GetRepository<ImsHeaderLogo>().Get(_domainModel.Id);
            }

            imsHeaderLogo.DisplayName = _viewModel.DisplayName;
            imsHeaderLogo.ImsDocumentType = associatedImsDocumentType;
            imsHeaderLogo.DraftHeader = _viewModel.DraftHeader;

            return imsHeaderLogo;
        }

        /// <summary>
        /// Validate that the builder is in a state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is not in a state to build.</exception>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException("View Model cannot  be null", nameof(_viewModel));
            }
        }
    }
}