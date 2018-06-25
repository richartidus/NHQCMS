using System.Linq;
using System.Web.Mvc;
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
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        public NewDocumentViewModelFactory(UnitOfWork unitOfWork, User currentUser, Group sourceGroup, ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder)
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

            ViewModelBeingBuilt = new T
            {
                Classifications = GetClassificationsSelectList(),
                Releasability = releasabilityBuilder,
                GroupId = SourceGroup.Id
            };

            return ViewModelBeingBuilt;
        }

        /// <summary>
        /// Gets a SelectList of classifications ordered by the position configured in the classification management.
        /// </summary>
        /// <returns>SelectList of classifications ordered by the position configured in the classification management.</returns>
        private SelectList GetClassificationsSelectList()
        {
            var classificationsList = new SelectList(
                GetRepository<Classification>().Get()
                    .OrderBy(classification => classification.Position),
                "Id",
                "Name");
            return classificationsList;
        }

        /// <summary>
        /// Get a repository
        /// </summary>
        /// <typeparam name="TEntity">Entity type repository to be used with</typeparam>
        /// <returns>Generic repository</returns>
        private GenericRepository<TEntity> GetRepository<TEntity>()
            where TEntity : DataStoreEntityBase
        {
            return UnitOfWork.GetRepository<TEntity>();
        }
    }
}
