using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a new document view model
    /// </summary>
    /// <typeparam name="T">Document View Model type</typeparam>
    public class NewDocumentViewModelFactory<T> : NewDocumentViewModelFactoryBase<T>
        where T : NewDocumentViewModel, new()
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewDocumentViewModelFactory{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        /// <param name="sourceGroup">The group that the document is for.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/></param>
        public NewDocumentViewModelFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Builds a new document view model
        /// </summary>
        /// <returns>New view model</returns>
        public override T Build()
        {
            var releasabilityBuilder = ReleasabilityEditorModelBuilder
                .SetEditorUser(CurrentUser)
                .Build();

            var classificationBuilder = ClassificationEditorModelBuilder
                .Build();

            ViewModelBeingBuilt = new T
            {
                Classification = classificationBuilder,
                Releasability = releasabilityBuilder,
                GroupId = SourceGroup.Id
            };

            return ViewModelBeingBuilt;
        }
    }
}
