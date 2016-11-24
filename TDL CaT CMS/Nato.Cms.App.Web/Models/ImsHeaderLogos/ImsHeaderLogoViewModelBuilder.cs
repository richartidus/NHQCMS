using System;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.ImsHeaderLogos
{
    /// <summary>
    /// Builder for a <see cref="ImsHeaderLogoViewModelBase"/> entity.
    /// </summary>
    public class ImsHeaderLogoViewModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        protected readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Existing domain model to construct the view model with.
        /// </summary>
        protected ImsHeaderLogo _domainModel;

        /// <summary>
        /// Existing view model to construct the view model with.
        /// </summary>
        protected ImsHeaderLogoViewModelBase _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ImsHeaderLogoViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), $"Unit of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Set the domain model to construct a new view model with.
        /// </summary>
        /// <param name="domainModel">Domain model to construct the new view model with.</param>
        /// <returns>Builder with the set options.</returns>
        public ImsHeaderLogoViewModelBuilder WithDomainModel(ImsHeaderLogo domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Set the view model to construct a new view model with.
        /// </summary>
        /// <param name="viewModel">View model to construct the new view model with.</param>
        /// <returns>Builder with the set options.</returns>
        public ImsHeaderLogoViewModelBuilder WithViewModel(ImsHeaderLogoViewModelBase viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Build the <see cref="ImsHeaderLogoViewModelBase"/>.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        public T Build<T>()
            where T : ImsHeaderLogoViewModelBase, new()
        {
            var documentTypes = _unitOfWork.GetRepository<ImsDocumentType>().Get();
            var viewModel = _viewModel as T ?? new T();
            if (_domainModel != null)
            {
                viewModel.Id = _domainModel.Id;
                viewModel.ImageFileName = _domainModel.ImageFileName;
                viewModel.ImsDocumentTypeId = _domainModel.ImsDocumentTypeId;
                viewModel.ImsDocumentTypeName = _domainModel.ImsDocumentType.Name;
                viewModel.DisplayName = _domainModel.DisplayName;
                viewModel.DraftHeader = _domainModel.DraftHeader;
            }

            viewModel.ImsDocumentTypes = new SelectList(documentTypes, "Id", "Name");

            return viewModel;
        }
    }
}