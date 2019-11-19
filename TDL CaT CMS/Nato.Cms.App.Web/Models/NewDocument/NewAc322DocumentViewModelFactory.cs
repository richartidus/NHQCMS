using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that will build a view model for the generate AC/322 document view.
    /// </summary>
    public class NewAc322DocumentViewModelFactory : NewDocumentViewModelFactoryBase<NewAc322DocumentViewModel>
    {
        /// <summary>
        /// Service for accessing IMS header logos.
        /// </summary>
        private ImsHeaderLogoService _imsHeaderLogoService;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAc322DocumentViewModelFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work factory will use</param>
        /// <param name="currentUser">The user attempting to view the generate document page</param>
        /// <param name="sourceGroup">The group that the document is being published to.</param>
        /// <param name="imsHeaderLogoService">Service to use when accessing IMS header logos.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        public NewAc322DocumentViewModelFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            ImsHeaderLogoService imsHeaderLogoService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
            _imsHeaderLogoService = imsHeaderLogoService;
        }

        /// <summary>
        /// Build view model for the generate AC/322 view
        /// </summary>
        /// <returns></returns>
        public override NewAc322DocumentViewModel Build()
        {
            SetupViewModel();
            PopulateViewModelSelectLists();

            return ViewModelBeingBuilt;
        }

        /// <summary>
        /// Sets up the view model being built
        /// </summary>
        private void SetupViewModel()
        {
            var documentViewFactory = new NewImsDocumentViewModelFactoryBase<NewAc322DocumentViewModel>(
                UnitOfWork,
                CurrentUser,
                SourceGroup,
                ReleasabilityEditorModelBuilder,
                ClassificationEditorModelBuilder);

            var viewModel = documentViewFactory.Build();

            ViewModelBeingBuilt = viewModel;
        }

        /// <summary>
        /// Populates the select lists of the view model
        /// </summary>
        private void PopulateViewModelSelectLists()
        {
            PopulateDocumentTypes();
            PopulateCommunities();
            PopulateTargetSubstructures();
            PopulateMultiRefs();
            PopulateImsHeaderLogos();
            PopulateTemplateTypes();
        }

        /// <summary>
        /// Populates the possible template types that can be generated.
        /// </summary>
        private void PopulateTemplateTypes()
        {
            ViewModelBeingBuilt.TemplateTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<TemplateType>(
                typeof(ShowOnNewPartialAttribute));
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

        /// <summary>
        /// Populate the document types within the view model
        /// </summary>
        private void PopulateDocumentTypes()
        {
            ViewModelBeingBuilt.SubTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<Ac322DocumentSubType>(
                typeof(ShowOnNewAc322DocumentAttribute));
        }

        /// <summary>
        /// Populate the target substructures select list
        /// </summary>
        private void PopulateTargetSubstructures()
        {
            var targetSubstructures =
                UnitOfWork.GetRepository<Group>()
                    .Get(group => @group.GroupType == GroupType.Board || @group.GroupType == GroupType.CAP);

            ViewModelBeingBuilt.TargetSubstructures = new SelectList(targetSubstructures, "Id", "Name");
        }

        /// <summary>
        /// Populate the multi-ref select list
        /// </summary>
        private void PopulateMultiRefs()
        {
            var returnResult = new Editors.MultipleChoiceSelectListModel();
            var multiRefs = UnitOfWork.GetRepository<Group>()
                .Get(group => @group.GroupType == GroupType.Board || @group.GroupType == GroupType.CAP)
                .Select(
                    group =>
                        new
                        {
                            Id = group.Id,
                            DisplayName = group.Name
                        });

            ViewModelBeingBuilt.MultiRefs.AvailableChoices = new SelectList(multiRefs, "Id", "DisplayName");
        }

        /// <summary>
        /// Populates the communities select list
        /// </summary>
        private void PopulateCommunities()
        {
            var communities =
                UnitOfWork.GetRepository<Community>()
                    .Get(community => community.IsNatoCommunity || community.Abbreviation == "EAPC");

            ViewModelBeingBuilt.Communities = new SelectList(communities, "Id", "Abbreviation");
        }
    }
}
