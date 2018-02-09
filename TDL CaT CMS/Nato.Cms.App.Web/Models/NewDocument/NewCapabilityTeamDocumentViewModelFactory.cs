using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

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
        public NewCapabilityTeamDocumentViewModelFactory(UnitOfWork unitOfWork, User currentUser, Group sourceGroup, ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder)
        {
        }

        public override T Build()
        {
            var documentFactory = new NewDocumentViewModelFactory<T>(UnitOfWork, CurrentUser, SourceGroup, ReleasabilityEditorModelBuilder);
            var viewModel = documentFactory.Build();

            viewModel.GroupId = SourceGroup.Id;
            viewModel.GroupName = SourceGroup.Name;

            return viewModel;
        }
    }
}
