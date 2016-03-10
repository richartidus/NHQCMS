using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a new document view model
    /// </summary>
    public abstract class NewDocumentViewModelFactoryBase<T>
        where T : NewDocumentViewModel, new()
    {
        /// <summary>
        /// User requesting the view model
        /// </summary>
        protected readonly SystemUser m_currentUser;

        /// <summary>
        /// Unit of work to use in building the view model
        /// </summary>
        protected readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Group the document is being submitted from.
        /// </summary>
        protected readonly Group _sourceGroup;

        /// <summary>
        /// The view model the factory is currently building
        /// </summary>
        protected T m_viewModelBeingBuilt;

        /// <summary>
        /// Factory that builds a new document view model
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        /// <param name="sourceGroup">Group the document is being submitted from.</param>
        protected NewDocumentViewModelFactoryBase(UnitOfWork unitOfWork, SystemUser currentUser, Group sourceGroup)
        {
            m_currentUser = currentUser;
            m_unitOfWork = unitOfWork;
            _sourceGroup = sourceGroup;
        }

        /// <summary>
        /// Builds a new document view model
        /// </summary>
        /// <returns>New view model</returns>
        public abstract T Build();

        /// <summary>
        /// Get a repository
        /// </summary>
        /// <typeparam name="TEntity">Entity type repository to be used with</typeparam>
        /// <returns>Generic repository</returns>
        protected GenericRepository<TEntity> GetRepository<TEntity>()
            where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }
    }
}
