using System;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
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
        /// The group that the document is being generated from
        /// </summary>
        public Group SourceGroup { get; set; }

        /// <summary>
        /// The view model the factory is currently building
        /// </summary>
        private NewAc322DocumentViewModel m_viewModelBeingBuilt;

        /// <summary>
        /// Service for accessing IMS header logos.
        /// </summary>
        private IImsHeaderLogoService m_imsHeaderLogoService;

        /// <summary>
        /// Factory that will build a view model for the generate AC/322 document view.
        /// </summary>
        /// <param name="unitOfWork">Unit of work factory will use</param>
        /// <param name="currentUser">The user attempting to view the generate document page</param>
        /// <param name="imsHeaderLogoService">Service to use when accessing IMS header logos.</param>
        public NewAc322DocumentViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser, IImsHeaderLogoService imsHeaderLogoService)
            : base(unitOfWork, currentUser)
        {
            m_imsHeaderLogoService = imsHeaderLogoService;
        }

        /// <summary>
        /// Build view model for the generate AC/322 view
        /// </summary>
        /// <returns></returns>
        public override NewAc322DocumentViewModel Build()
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
            var documentViewFactory = new NewDocumentViewModelFactory<NewAc322DocumentViewModel>(m_unitOfWork,
                m_currentUser);

            var viewModel = documentViewFactory.Build();
            viewModel.SourceSubstructureId = SourceGroup.Id;

            m_viewModelBeingBuilt = viewModel;
        }

        /// <summary>
        /// Populates the select lists of the view model
        /// </summary>
        private void PopulateViewModelSelectLists()
        {
            PopulateValidYears();
            PopulateCommunities();
            PopulateTargetSubstructures();
            PopulateAvailableActionOfficers();
            PopulateImsHeaderLogos();
        }

        /// <summary>
        /// Adds the AC/322 header logos to the select list in the model.
        /// </summary>
        private void PopulateImsHeaderLogos()
        {
            var ac322DocumentType = GetRepository<ImsDocumentType>().GetAc322ImsDocumentType();
            var imsHeaderLogoPath = HostingEnvironment.MapPath(WebConfigurationManager.AppSettings["ImsHeaderLogoRelativeFolder"]);

            var imsHeaderLogoService = new ImsHeaderLogoFileSystemService(GetRepository<ImsHeaderLogo>(), imsHeaderLogoPath);
            var imsHeaderLogos = imsHeaderLogoService.GetImsHeaderLogosForDocumentType(ac322DocumentType);

            m_viewModelBeingBuilt.ImsHeaderLogos = new SelectList(imsHeaderLogos, "Id", "DisplayName");
        }

        private void PopulateAvailableActionOfficers()
        {
            var actionOfficers = GetRepository<User>().Get(user => user.AssociatedBody is SupportStaff)
                .Select(user => new { Id = user.Id, DisplayName = string.Format("{0} {1} {2}, {3}", user.NatoRankTitle.Name, user.FirstName, user.LastName, user.Nationality.Abbreviation) });

            m_viewModelBeingBuilt.ActionOfficers = new SelectList(actionOfficers, "Id", "DisplayName");
        }

        /// <summary>
        /// Populate the target substructures select list
        /// </summary>
        private void PopulateTargetSubstructures()
        {
            var targetSubstructures =
                GetRepository<Group>()
                    .Get(group => @group.GroupType == GroupType.Board || @group.GroupType == GroupType.CAP);

            m_viewModelBeingBuilt.TargetSubstructures = new SelectList(targetSubstructures, "Id", "Name");
        }

        /// <summary>
        /// Populates the communities select list
        /// </summary>
        private void PopulateCommunities()
        {
            var communities =
                GetRepository<Community>()
                    .Get(community => community.IsNatoCommunity || community.Abbreviation == "EAPC");

            m_viewModelBeingBuilt.Communities = new SelectList(communities, "Id", "Abbreviation");
        }

        /// <summary>
        /// Populates the valid years select list
        /// </summary>
        private void PopulateValidYears()
        {
            var currentYear = DateTime.UtcNow.Year;
            var validYears = new int[3] { currentYear, currentYear - 1, currentYear - 2 };
            m_viewModelBeingBuilt.ValidYears = new SelectList(validYears, currentYear);
        }
    }
}