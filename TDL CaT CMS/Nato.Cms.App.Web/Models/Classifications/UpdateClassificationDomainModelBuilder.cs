using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.App.Web.Models.Classifications
{
    /// <summary>
    /// Builder to convert <see cref="UpdateClassificationViewModel"/> to a <see cref="Classification"/> domain model.
    /// </summary>
    public class UpdateClassificationDomainModelBuilder
    {
        /// <summary>
        /// Service to use when querying <see cref="Classification"/> entities.
        /// </summary>
        private readonly ClassificationService _classificationService;

        /// <summary>
        /// View model to convert to a domain model.
        /// </summary>
        private UpdateClassificationViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateClassificationDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="classificationService">Service to use when querying <see cref="Classification"/> entities.</param>
        public UpdateClassificationDomainModelBuilder(ClassificationService classificationService)
        {
            _classificationService = classificationService ?? throw new ArgumentNullException(nameof(classificationService));
        }

        /// <summary>
        /// Sets the view model to be converted to a domain model.
        /// </summary>
        /// <param name="viewModel">Model to convert from.</param>
        /// <returns>Updated builder.</returns>
        public UpdateClassificationDomainModelBuilder SetViewModel(UpdateClassificationViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model from the set view model.
        /// </summary>
        /// <returns>Built domain model.</returns>
        public Classification Build()
        {
            Validate();

            var domainModel = _classificationService.Get(_viewModel.Id.Value);
            domainModel.Name = _viewModel.Name;

            return domainModel;
        }

        /// <summary>
        /// Ensures the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException($"{nameof(SetViewModel)} not called or set to null.", nameof(SetViewModel));
            }
        }
    }
}