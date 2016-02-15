using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a view model used in the new change proposal view
    /// </summary>
    public class NewChangeProposalViewModelFactory : NewDocumentViewModelFactoryBase<NewChangeProposalViewModel>
    {
        /// <summary>
        /// Factory that builds a new change proposal view model
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        public NewChangeProposalViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser)
            : base(unitOfWork, currentUser)
        {
        }

        /// <summary>
        /// Capability team the change proposal is for
        /// </summary>
        public Group Group { get; set; }

        /// <summary>
        /// Builds the view model that will be used in the generate change proposal view
        /// </summary>
        /// <returns></returns>
        public override NewChangeProposalViewModel Build()
        {
            var capabilityTeamViewModelFactory =
                new NewCapabilityTeamDocumentViewModelFactory<NewChangeProposalViewModel>(m_unitOfWork, m_currentUser)
                {
                    CapabilityTeam = Group
                };

            var viewModel = capabilityTeamViewModelFactory.Build();

            viewModel.ExistingMultiLinkNumbers = GetExistingMultiLinkNumbersSelectList();
            viewModel.ConfigurationItems = GetConfigurationItemsSelectList();

            return viewModel;
        }

        /// <summary>
        /// Gets a SelectList of configuration items ordered by name.
        /// </summary>
        /// <param name="groupId">The ID of the group the configuration items belong to.</param>
        /// <returns>SelectList of configuration items ordered by name.</returns>
        private SelectList GetConfigurationItemsSelectList()
        {
            var configurationItems = GetRepository<ConfigurationItem>()
                .Get(configurationItem => configurationItem.Group.Id == Group.Id);

            var configurationItemsList = new SelectList(
                configurationItems.OrderBy(configurationItem => configurationItem.Name), 
                "Id", 
                "Name");
            return configurationItemsList;
        }

        /// <summary>
        /// Gets a SelectList of existing multi link numbers ordered by number.
        /// </summary>
        /// <returns>SelectList of existing ML numbers ordered by number.</returns>
        private SelectList GetExistingMultiLinkNumbersSelectList()
        {
            var existingMlList = new SelectList(
                GetRepository<MultiDocumentGroup>().Get()
                    .OrderByDescending(multiDocumentGroup => multiDocumentGroup.Number), 
                "Id", 
                "Number");
            return existingMlList;
        }
    }
}
