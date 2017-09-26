using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a new capability team document view model
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class NewCapabilityTeamDocumentViewModelFactory<T> : NewDocumentViewModelFactoryBase<T>
        where T : NewCapabilityTeamDocumentViewModel, new()
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewCapabilityTeamDocumentViewModelFactory{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        public NewCapabilityTeamDocumentViewModelFactory(UnitOfWork unitOfWork, User currentUser, Group sourceGroup)
            : base(unitOfWork, currentUser, sourceGroup)
        {
        }

        public override T Build()
        {
            var documentFactory = new NewDocumentViewModelFactory<T>(UnitOfWork, CurrentUser, SourceGroup);
            var viewModel = documentFactory.Build();

            viewModel.GroupId = SourceGroup.Id;
            viewModel.GroupName = SourceGroup.Name;

            return viewModel;
        }
    }
}
