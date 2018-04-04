using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.App.Web.Models.Classifications
{
    /// <summary>
    /// Builder to convert <see cref="NewClassificationViewModel"/> to a new <see cref="Classification"/> domain model.
    /// </summary>
    public class NewClassificationDomainModelBuilder
    {
        /// <summary>
        /// Service to use when querying <see cref="Classification"/> entities.
        /// </summary>
        private readonly ClassificationService _classificationService;

        /// <summary>
        /// View model to convert to a domain model.
        /// </summary>
        private NewClassificationViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewClassificationDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="classificationService">Service to use when querying <see cref="Classification"/> entities.</param>
        public NewClassificationDomainModelBuilder(ClassificationService classificationService)
        {
            _classificationService = classificationService ?? throw new ArgumentNullException(nameof(classificationService));
        }

        /// <summary>
        /// Sets the view model to be converted to a domain model.
        /// </summary>
        /// <param name="viewModel">Model to convert from.</param>
        /// <returns>Updated builder.</returns>
        public NewClassificationDomainModelBuilder SetViewModel(NewClassificationViewModel viewModel)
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

            return new Classification(_viewModel.Name)
            {
                Position = GetNextPosition()
            };
        }

        /// <summary>
        /// Gets the next value to use for <see cref="Classification.Position"/>.
        /// </summary>
        /// <returns>Next value to use for position.</returns>
        private int GetNextPosition()
        {
            // Get highest position value in data store, or use default(int) if there are no entities currently in data store.
            var currentHighestPosition = _classificationService
                .GetAll(true)
                .Select(classification => (int?)classification.Position)
                .Max() ?? default(int);

            // Increment current highest by 1 to get the next position value.
            return currentHighestPosition + 1;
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