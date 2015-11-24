using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory object for an Ac322ExtensionViewModel
    /// </summary>
    public class NewAc322ExtensionViewModelFactory : NewDocumentViewModelFactoryBase<NewAc322ExtensionViewModel>
    {
        /// <summary>
        /// The base Ac322 Document that the view model will be extending
        /// </summary>
        private Ac322Document m_BaseAc322Document;

        /// <summary>
        /// Factory that will build a view model for the Create AC/322 extension view.
        /// </summary>
        /// <param name="unitOfWork">The unit of work the factory will use</param>
        /// <param name="currentUser">The user attempting to view the create extension view page</param>
        /// <param name="document">The base document that the ac322 document extension derives from</param>
        public  NewAc322ExtensionViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser, Ac322Document document)
            :base(unitOfWork, currentUser)
        {
            if (document == null)
            {
                throw new ArgumentNullException("document", "Document cannot be null.");
            }
            m_BaseAc322Document = document;
        }

        public override NewAc322ExtensionViewModel Build()
        {
            var documentViewFactory = new NewDocumentViewModelFactory<NewAc322ExtensionViewModel>(m_unitOfWork, m_currentUser);
            m_viewModelBeingBuilt = documentViewFactory.Build();
            m_viewModelBeingBuilt.Ac322DocumentId = m_BaseAc322Document.Id;
            PopulateViewModelSelectLists();
            return m_viewModelBeingBuilt;
        }

        /// <summary>
        /// Populate the document types within the view model
        /// </summary>
        private void PopulateDocumentTypes()
        {
            m_viewModelBeingBuilt.SubTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<Ac322DocumentSubType>(
                      typeof(ShowOnNewAc322ExtendedDocumentAttribute));
        }

        /// <summary>
        /// Populates the select lists of the view model
        /// </summary>
        private void PopulateViewModelSelectLists()
        {
            PopulateCommunities();
            PopulateAvailableActionOfficers();
            PopulateDocumentTypes();
        }

        private void PopulateAvailableActionOfficers()
        {
            var actionOfficers = GetRepository<User>().Get(user => user.AssociatedBody is SupportStaff)
                .Select(user => new { Id = user.Id, DisplayName = string.Format("{0} {1} {2}, {3}", user.NatoRankTitle.Name, user.FirstName, user.LastName, user.Nationality.Abbreviation) });

            m_viewModelBeingBuilt.ActionOfficers = new SelectList(actionOfficers, "Id", "DisplayName");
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