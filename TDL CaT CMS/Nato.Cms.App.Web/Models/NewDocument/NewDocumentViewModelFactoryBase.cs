using System;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a new document view model.
    /// </summary>
    /// <typeparam name="T">View model the factory will build.</typeparam>
    public abstract class NewDocumentViewModelFactoryBase<T>
        where T : NewDocumentViewModel, new()
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewDocumentViewModelFactoryBase{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory.</param>
        /// <param name="currentUser">User the view is for.</param>
        /// <param name="sourceGroup">Group the document is being submitted from.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        protected NewDocumentViewModelFactoryBase(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
        {
            CurrentUser = currentUser;
            UnitOfWork = unitOfWork;
            SourceGroup = sourceGroup;
            ReleasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder));
            ClassificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder));
        }

        /// <summary>
        /// Gets unit of work to use in building the view model.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; }

        /// <summary>
        /// Gets the user requesting the view model.
        /// </summary>
        protected User CurrentUser { get; private set; }

        /// <summary>
        /// Gets the group the document is being submitted from.
        /// </summary>
        protected Group SourceGroup { get; private set; }

        /// <summary>
        /// Gets the builder for <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        protected ReleasabilityEditorModelBuilder ReleasabilityEditorModelBuilder { get; private set; }

        /// <summary>
        /// Gets the builder for <see cref="ClassificationEditorModel"/>.
        /// </summary>
        protected ClassificationEditorModelBuilder ClassificationEditorModelBuilder { get; private set; }

        /// <summary>
        /// Gets or sets the view model the factory is currently building.
        /// </summary>
        protected T ViewModelBeingBuilt { get; set; }

        /// <summary>
        /// Builds a new document view model.
        /// </summary>
        /// <returns>New view model.</returns>
        public abstract T Build();
    }
}
