using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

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
        protected NewDocumentViewModelFactoryBase(UnitOfWork unitOfWork, SystemUser currentUser, Group sourceGroup)
        {
            CurrentUser = currentUser;
            UnitOfWork = unitOfWork;
            SourceGroup = sourceGroup;
        }

        /// <summary>
        /// Gets unit of work to use in building the view model.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; }

        /// <summary>
        /// Gets the user requesting the view model.
        /// </summary>
        protected SystemUser CurrentUser { get; private set; }

        /// <summary>
        /// Gets the group the document is being submitted from.
        /// </summary>
        protected Group SourceGroup { get; private set; }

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
