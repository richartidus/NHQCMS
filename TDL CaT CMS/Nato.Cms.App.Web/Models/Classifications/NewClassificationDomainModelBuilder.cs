using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Classifications
{
    /// <summary>
    /// Builder to convert <see cref="ClassificationViewModel"/> to a new <see cref="Classification"/> domain model.
    /// </summary>
    public class NewClassificationDomainModelBuilder
    {
        /// <summary>
        /// View model to convert to a domain model.
        /// </summary>
        private ClassificationViewModel _viewModel;

        /// <summary>
        /// Sets the view model to be converted to a domain model.
        /// </summary>
        /// <param name="viewModel">Model to convert from.</param>
        /// <returns>Updated builder.</returns>
        public NewClassificationDomainModelBuilder SetViewModel(ClassificationViewModel viewModel)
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
                Position = 1
            };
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