using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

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
        /// Factory that builds a new capability team document view model
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        public NewCapabilityTeamDocumentViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser)
            : base(unitOfWork, currentUser)
        {
        }

        /// <summary>
        /// Capability team the document originates from
        /// </summary>
        public Group CapabilityTeam { get; set; }

        public override T Build()
        {
            var documentFactory = new NewDocumentViewModelFactory<T>(m_unitOfWork, m_currentUser);
            var viewModel = documentFactory.Build();

            viewModel.GroupId = CapabilityTeam.Id;
            viewModel.GroupName = CapabilityTeam.Name;

            return viewModel;
        }
    }
}
