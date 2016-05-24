using Nato.Cms.Common.Exceptions;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// Populates an <see cref="AccessRequestViewModel"/>.
    /// </summary>
    public class AccessRequestViewModelBuilder
    {
        /// <summary>
        /// View model being populated.
        /// </summary>
        private AccessRequestViewModel _viewModel;

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel">View model to populate.</param>
        /// <returns>The current builder object.</returns>
        public AccessRequestViewModelBuilder SetViewModel(AccessRequestViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Populates properties on the provided <see cref="AccessRequestViewModel"/>.
        /// </summary>
        /// <returns>Populated view model.</returns>
        public AccessRequestViewModel Build()
        {
            Validate();

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            throw new BuilderException($"{nameof(SetViewModel)} not called or set to null.", nameof(SetViewModel));
        }
    }
}
