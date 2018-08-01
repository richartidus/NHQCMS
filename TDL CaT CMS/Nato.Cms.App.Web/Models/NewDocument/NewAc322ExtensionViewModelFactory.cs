using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;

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
        private Ac322Document _BaseAc322Document;

        /// <summary>
        /// Service for accessing IMS header logos.
        /// </summary>
        private ImsHeaderLogoService _imsHeaderLogoService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAc322ExtensionViewModelFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work the factory will use</param>
        /// <param name="currentUser">The user attempting to view the create extension view page</param>
        /// <param name="sourceGroup">The group that the document is being published to.</param>
        /// <param name="document">The base document that the ac322 document extension derives from</param>
        /// <param name="imsHeaderLogoService">Service to use when accessing IMS header logos.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        public NewAc322ExtensionViewModelFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            Ac322Document document,
            IImsHeaderLogoFileService imsHeaderLogoService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
            _imsHeaderLogoService = new ImsHeaderLogoService(unitOfWork, imsHeaderLogoService);

            _BaseAc322Document = document ?? throw new ArgumentNullException(nameof(document), "Document cannot be null.");
        }

        public override NewAc322ExtensionViewModel Build()
        {
            var documentViewFactory = new NewDocumentViewModelFactory<NewAc322ExtensionViewModel>(
                UnitOfWork,
                CurrentUser,
                SourceGroup,
                ReleasabilityEditorModelBuilder,
                ClassificationEditorModelBuilder);
            ViewModelBeingBuilt = documentViewFactory.Build();
            ViewModelBeingBuilt.Ac322DocumentId = _BaseAc322Document.Id;
            ViewModelBeingBuilt.ActionType = _BaseAc322Document.ActionType;
            ViewModelBeingBuilt.SubType = _BaseAc322Document.SubType;
            ViewModelBeingBuilt.ActionOfficers.SelectedValuesString = string.Join(";", _BaseAc322Document.ActionOfficers.Select(user => user.Id));
            ViewModelBeingBuilt.ActionSheetRequired = _BaseAc322Document.ActionSheetRequired;
            ViewModelBeingBuilt.Addressee = _BaseAc322Document.Addressee;
            ViewModelBeingBuilt.Classification.ClassificationId = _BaseAc322Document.Classification.Id;
            ViewModelBeingBuilt.EndOfCommentOrSilence = _BaseAc322Document.EndOfCommentOrSilence.HasValue
                ? _BaseAc322Document.EndOfCommentOrSilence.Value.Date
                : default(DateTime);
            ViewModelBeingBuilt.FrenchTranslationRequired = _BaseAc322Document.FrenchTranslationRequired;
            ViewModelBeingBuilt.Remarks = _BaseAc322Document.Remarks;
            ViewModelBeingBuilt.Time = _BaseAc322Document.EndOfCommentOrSilence.HasValue
                ? _BaseAc322Document.EndOfCommentOrSilence.Value.ToShortTimeString()
                : null;
            ViewModelBeingBuilt.Title = _BaseAc322Document.Title;
            PopulateViewModelSelectLists();
            return ViewModelBeingBuilt;
        }

        /// <summary>
        /// Populate the document types within the view model
        /// </summary>
        private void PopulateDocumentTypes()
        {
            ViewModelBeingBuilt.SubTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<Ac322DocumentSubType>(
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
            var ac322DocumentType = UnitOfWork.GetRepository<ImsDocumentType>().GetAc322DocumentType();
            var imsHeaderLogos = _imsHeaderLogoService.GetImsHeaderLogosForDocumentType(ac322DocumentType);

            ViewModelBeingBuilt.ImsHeaderLogos = new SelectList(imsHeaderLogos, "Id", "DisplayName");
        }

        private void PopulateAvailableActionOfficers()
        {
            var actionOfficers = UnitOfWork.GetRepository<User>().Get(user => user.AssociatedBody is SupportStaff)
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

            ViewModelBeingBuilt.ActionOfficers.AvailableChoices = new SelectList(actionOfficers, "Id", "DisplayName");
        }
    }
}
