using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a new capability team document view model
    /// </summary>
    /// <typeparam name="T">Entity.</typeparam>
    public class NewCapabilityTeamDocumentViewModelFactory<T> : NewDocumentViewModelFactoryBase<T>
        where T : NewCapabilityTeamDocumentViewModel, new()
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewCapabilityTeamDocumentViewModelFactory{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        /// <param name="sourceGroup">The group that the document is being published to.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        public NewCapabilityTeamDocumentViewModelFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        public override T Build()
        {
            var documentFactory = new NewDocumentViewModelFactory<T>(UnitOfWork, CurrentUser, SourceGroup, ReleasabilityEditorModelBuilder, ClassificationEditorModelBuilder);
            var viewModel = documentFactory.Build();

            viewModel.GroupId = SourceGroup.Id;
            viewModel.GroupName = SourceGroup.Name;

            return viewModel;
        }
    }
}
