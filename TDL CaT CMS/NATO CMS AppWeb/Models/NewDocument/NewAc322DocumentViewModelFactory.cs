using System;
using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that will build a view model for the generate AC/322 document view.
    /// </summary>
    public class NewAc322DocumentViewModelFactory : NewDocumentViewModelFactoryBase<NewAc322DocumentViewModel>
    {
        /// <summary>
        /// The view model the factory is currently building
        /// </summary>
        private NewAc322DocumentViewModel m_ViewModelBeingBuilt;

        /// <summary>
        /// Factory that will build a view model for the generate AC/322 document view.
        /// </summary>
        /// <param name="unitOfWork">Unit of work factory will use</param>
        /// <param name="currentUser">The user attempting to view the generate document page</param>
        public NewAc322DocumentViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser)
            : base(unitOfWork, currentUser)
        {
        }

        /// <summary>
        /// Build view model for the generate AC/322 view
        /// </summary>
        /// <returns></returns>
        public override NewAc322DocumentViewModel Build()
        {
            SetupViewModel();
            PopulateViewModelSelectLists();

            return m_ViewModelBeingBuilt;
        }

        /// <summary>
        /// Sets up the view model being built
        /// </summary>
        private void SetupViewModel()
        {
            var documentViewFactory = new NewDocumentViewModelFactory<NewAc322DocumentViewModel>(m_unitOfWork,
                m_currentUser);

            var viewModel = documentViewFactory.Build();
            m_ViewModelBeingBuilt = viewModel;
        }

        /// <summary>
        /// Populates the select lists of the view model
        /// </summary>
        private void PopulateViewModelSelectLists()
        {
            PopulateValidYears();
            PopulateCommunities();
            PopulateTargetSubstructures();
        }

        /// <summary>
        /// Populate the target substructures select list
        /// </summary>
        private void PopulateTargetSubstructures()
        {
            var targetSubstructures =
                GetRepository<Group>()
                    .Get(group => @group.GroupType == GroupType.Board || @group.GroupType == GroupType.CAP);

            m_ViewModelBeingBuilt.TargetSubstructures = new SelectList(targetSubstructures, "Id", "Name");
        }

        /// <summary>
        /// Populates the communities select list
        /// </summary>
        private void PopulateCommunities()
        {
            var communities =
                GetRepository<Community>()
                    .Get(community => community.IsNatoCommunity || community.Abbreviation == "EAPC");

            m_ViewModelBeingBuilt.Communities = new SelectList(communities, "Id", "Abbreviation");
        }

        /// <summary>
        /// Populates the valid years select list
        /// </summary>
        private void PopulateValidYears()
        {
            var currentYear = DateTime.UtcNow.Year;
            var validYears = new int[3] { currentYear, currentYear - 1, currentYear - 2 };
            m_ViewModelBeingBuilt.ValidYears = new SelectList(validYears, currentYear);
        }
    }
}