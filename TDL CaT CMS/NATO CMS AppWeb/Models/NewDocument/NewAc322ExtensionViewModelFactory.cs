using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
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
        /// Service for accessing IMS header logos.
        /// </summary>
        private IImsHeaderLogoService m_imsHeaderLogoService;

        /// <summary>
        /// Factory that will build a view model for the Create AC/322 extension view.
        /// </summary>
        /// <param name="unitOfWork">The unit of work the factory will use</param>
        /// <param name="currentUser">The user attempting to view the create extension view page</param>
        /// <param name="document">The base document that the ac322 document extension derives from</param>
        /// <param name="imsHeaderLogoService">Service to use when accessing IMS header logos.</param>
        public NewAc322ExtensionViewModelFactory(
            UnitOfWork unitOfWork,
            SystemUser currentUser,
            Group sourceGroup,
            Ac322Document document,
            IImsHeaderLogoService imsHeaderLogoService)
            : base(unitOfWork, currentUser, sourceGroup)
        {
            if (document == null)
            {
                throw new ArgumentNullException("document", "Document cannot be null.");
            }

            m_imsHeaderLogoService = imsHeaderLogoService;

            m_BaseAc322Document = document;
        }

        public override NewAc322ExtensionViewModel Build()
        {
            var documentViewFactory = new NewDocumentViewModelFactory<NewAc322ExtensionViewModel>(
                m_unitOfWork,
                m_currentUser,
                _sourceGroup);
            m_viewModelBeingBuilt = documentViewFactory.Build();
            m_viewModelBeingBuilt.Ac322DocumentId = m_BaseAc322Document.Id;
            m_viewModelBeingBuilt.ActionType = m_BaseAc322Document.ActionType;
            m_viewModelBeingBuilt.SubType = m_BaseAc322Document.SubType;
            m_viewModelBeingBuilt.ActionOfficerId = m_BaseAc322Document.ActionOfficer.Id;
            m_viewModelBeingBuilt.ActionSheetRequired = m_BaseAc322Document.ActionSheetRequired;
            m_viewModelBeingBuilt.Addressee = m_BaseAc322Document.Addressee;
            m_viewModelBeingBuilt.ClassificationId = m_BaseAc322Document.Classification.Id;
            m_viewModelBeingBuilt.EndOfCommentOrSilence = m_BaseAc322Document.EndOfCommentOrSilence.HasValue
                ? m_BaseAc322Document.EndOfCommentOrSilence.Value.Date
                : default(DateTime);
            m_viewModelBeingBuilt.FrenchTranslationRequired = m_BaseAc322Document.FrenchTranslationRequired;
            m_viewModelBeingBuilt.ReleasabilityId = m_BaseAc322Document.Releasability.Id;
            m_viewModelBeingBuilt.Remarks = m_BaseAc322Document.Remarks;
            m_viewModelBeingBuilt.Time = m_BaseAc322Document.EndOfCommentOrSilence.HasValue
                ? m_BaseAc322Document.EndOfCommentOrSilence.Value.ToShortTimeString()
                : null;
            m_viewModelBeingBuilt.Title = m_BaseAc322Document.Title;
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
            PopulateAvailableActionOfficers();
            PopulateDocumentTypes();
            PopulateImsHeaderLogos();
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

        private void PopulateAvailableActionOfficers()
        {
            var actionOfficers = GetRepository<User>().Get(user => user.AssociatedBody is SupportStaff)
                .Select(
                    user =>
                        new
                        {
                            Id = user.Id,
                            DisplayName =
                                string.Format(
                                    "{0} {1} {2}, {3}",
                                    user.NatoRankTitle.Name,
                                    user.FirstName,
                                    user.LastName,
                                    user.Nationality.Abbreviation)
                        });

            m_viewModelBeingBuilt.ActionOfficers = new SelectList(actionOfficers, "Id", "DisplayName");
        }
    }
}
