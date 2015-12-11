using System;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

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
            var documentViewFactory = new NewImsDocumentViewModelFactoryBase<NewAc322DocumentViewModel>(m_unitOfWork,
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
            PopulateDocumentTypes();
            PopulateCommunities();
            PopulateTargetSubstructures();
            PopulateImsHeaderLogos();
            PopulateTemplateTypes();
        }

        /// <summary>
        /// Populates the possible template types that can be generated.
        /// </summary>
        private void PopulateTemplateTypes()
        {
            m_viewModelBeingBuilt.TemplateTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<TemplateType>(
                typeof (ShowOnNewWorkingInformationPaperAttribute));
        }

        /// <summary>
        /// Adds the AC/322 header logos to the select list in the model.
        /// </summary>
        private void PopulateImsHeaderLogos()
        {
            var ac322DocumentType = GetRepository<ImsDocumentType>().GetAc322DocumentType();
            var imsHeaderLogos = m_imsHeaderLogoService.GetImsHeaderLogosForDocumentType(ac322DocumentType);

            m_viewModelBeingBuilt.ImsHeaderLogos = new SelectList(imsHeaderLogos, "Id", "DisplayName");
        }

        /// <summary>
        /// Populate the document types within the view model
        /// </summary>
        private void PopulateDocumentTypes()
        {
            m_viewModelBeingBuilt.SubTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<Ac322DocumentSubType>(
                      typeof(ShowOnNewAc322DocumentAttribute));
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

    }
}