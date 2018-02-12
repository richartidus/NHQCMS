using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model builder for the NewNhqcsViewModel
    /// </summary>
    public class NewNhqc3sDocumentViewModelFactory : NewDocumentViewModelFactoryBase<NewNhqc3sDocumentViewModel>
    {
        /// <summary>
        /// The view model the factory is currently building
        /// </summary>
        private NewNhqc3sDocumentViewModel m_viewModelBeingBuilt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewNhqc3sDocumentViewModelFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work factory will use</param>
        /// <param name="currentUser">The user attempting to view the generate document page</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        public NewNhqc3sDocumentViewModelFactory(UnitOfWork unitOfWork, User currentUser, Group sourceGroup, ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder)
        {
        }

        /// <summary>
        /// Build view model for the generate AC/322 view
        /// </summary>
        /// <returns></returns>
        public override NewNhqc3sDocumentViewModel Build()
        {
            SetupViewModel();
            PopulateViewModelSelectLists();

            return m_viewModelBeingBuilt;
        }

        /// <summary>
        /// Sets up the view model being built
        /// </summary>
        private void SetupViewModel()
        {
            var documentViewFactory = new NewImsDocumentViewModelFactoryBase<NewNhqc3sDocumentViewModel>(
                UnitOfWork,
                CurrentUser,
                SourceGroup,
                ReleasabilityEditorModelBuilder);

            var viewModel = documentViewFactory.Build();

            m_viewModelBeingBuilt = viewModel;
        }

        /// <summary>
        /// Populates the select lists of the view model
        /// </summary>
        private void PopulateViewModelSelectLists()
        {
            PopulateBranches();
        }

        /// <summary>
        /// Populates the branches select list for the view model
        /// </summary>
        private void PopulateBranches()
        {
            var targetSubstructures =
                UnitOfWork.GetRepository<Branch>()
                    .Get();

            m_viewModelBeingBuilt.Branches = new SelectList(targetSubstructures, "Id", "Name");
        }
    }
}
