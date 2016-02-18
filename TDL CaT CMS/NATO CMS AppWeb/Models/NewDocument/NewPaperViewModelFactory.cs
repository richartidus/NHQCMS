using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a new capability team paper document view model
    /// </summary>
    public class NewPaperViewModelFactory : NewDocumentViewModelFactoryBase<NewPaperViewModel>
    {
        /// <summary>
        /// Factory that builds a new capability team paper document view model
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        public NewPaperViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser)
            : base(unitOfWork, currentUser)
        {
        }

        /// <summary>
        /// Capability team the paper is for
        /// </summary>
        public Group CapabilityTeam { get; set; }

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
                new NewCapabilityTeamDocumentViewModelFactory<NewPaperViewModel>(m_unitOfWork, m_currentUser)
                {
                    CapabilityTeam = CapabilityTeam
                };

            var viewModel = capabilityTeamDocumentViewModelFactory.Build();
            return viewModel;
        }

        /// <summary>
        /// Gets the document number prefix for the paper
        /// </summary>
        /// <returns>Document Number prefix</returns>
        private string GetDocumentnumberPrefix()
        {
            var numberGenerator = new PaperNumberGenerator(m_unitOfWork);
            numberGenerator.SetPaperType(PaperType)
                .SetOriginator(m_currentUser.CmsUser.GetParticipatingEntity())
                .SetMeeting(CapabilityTeam.CurrentMeeting);

            return string.Format("{0}-", numberGenerator.GetNumber());
        }
    }
}
