using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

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
        /// View model builder for the NewNhqcsViewModel
        /// </summary>
        /// <param name="unitOfWork">Unit of work factory will use</param>
        /// <param name="currentUser">The user attempting to view the generate document page</param>
        public NewNhqc3sDocumentViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser)
            : base(unitOfWork, currentUser)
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
                m_unitOfWork, 
                m_currentUser) {
                                  SourceGroup = SourceGroup 
                               };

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
                GetRepository<Branch>()
                    .Get();

            m_viewModelBeingBuilt.Branches = new SelectList(targetSubstructures, "Id", "Name");
        }
    }
}
