using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a new capability team paper document view model
    /// </summary>
    public class NewPaperViewModelFactory : NewDocumentViewModelFactoryBase<NewPaperViewModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewPaperViewModelFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        /// <param name="sourceGroup">The group that the document is being published to.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/></param>
        public NewPaperViewModelFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Type of paper being generated
        /// </summary>
        public PaperDocumentType PaperType { get; set; }

        /// <summary>
        /// Builds a new paper view model
        /// </summary>
        /// <returns>View model to be used in </returns>
        public override NewPaperViewModel Build()
        {
            var viewModel = BuildPaperViewModel();
            viewModel.DocumentNumberPrefix = GetDocumentnumberPrefix();
            viewModel.TemplateTypes =
                WebEnumHelper.GetSelectListWithOnlyAttributes<TemplateType>(typeof(ShowOnNewPartialAttribute));
            return viewModel;
        }

        /// <summary>
        /// Builds the paper view model
        /// </summary>
        /// <returns>built paper view model</returns>
        private NewPaperViewModel BuildPaperViewModel()
        {
            var capabilityTeamDocumentViewModelFactory =
                new NewCapabilityTeamDocumentViewModelFactory<NewPaperViewModel>(UnitOfWork, CurrentUser, SourceGroup, ReleasabilityEditorModelBuilder, ClassificationEditorModelBuilder);

            var viewModel = capabilityTeamDocumentViewModelFactory.Build();
            return viewModel;
        }

        /// <summary>
        /// Gets the document number prefix for the paper
        /// </summary>
        /// <returns>Document Number prefix</returns>
        private string GetDocumentnumberPrefix()
        {
            var numberGenerator = new PaperNumberGenerator(UnitOfWork);
            numberGenerator.SetPaperType(PaperType)
                .SetOriginator(CurrentUser.GetDocumentOwner(SourceGroup))
                .SetMeeting(SourceGroup.CurrentMeeting);

            return string.Format("{0}-", numberGenerator.GetNumber());
        }
    }
}
