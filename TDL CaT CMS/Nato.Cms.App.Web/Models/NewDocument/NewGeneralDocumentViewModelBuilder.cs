using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Responsible for the construction of <see cref="NewGeneralDocumentViewModel"/>.
    /// </summary>
    public class NewGeneralDocumentViewModelBuilder : NewDocumentViewModelFactoryBase<NewGeneralDocumentViewModel>
    {
        /// <summary>
        /// Base factory for constructing the view model builder.
        /// </summary>
        private NewCapabilityTeamDocumentViewModelFactory<NewGeneralDocumentViewModel> _baseFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewGeneralDocumentViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory.</param>
        /// <param name="sourceGroup">The group that the view model is for.</param>
        /// <param name="currentUser">User the view is for.</param>
        public NewGeneralDocumentViewModelBuilder(UnitOfWork unitOfWork, User currentUser, Group sourceGroup)
            : base(unitOfWork, currentUser, sourceGroup)
        {
            _baseFactory =
                new NewCapabilityTeamDocumentViewModelFactory<NewGeneralDocumentViewModel>(UnitOfWork, CurrentUser, SourceGroup);
        }

        /// <summary>
        /// Builds the view model that will be used in the generate change proposal view
        /// </summary>
        /// <returns>Constructed view model.</returns>
        public override NewGeneralDocumentViewModel Build()
        {
            var viewModel = _baseFactory.Build();

            return viewModel;
        }
    }
}