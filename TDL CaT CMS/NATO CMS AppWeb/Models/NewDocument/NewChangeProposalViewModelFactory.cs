using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a view model used in the new change proposal view
    /// </summary>
    public class NewChangeProposalViewModelFactory:NewDocumentViewModelFactoryBase<NewChangeProposalViewModel>
    {
        /// <summary>
        /// Capability team the change proposal is for
        /// </summary>
        public CapabilityTeam CapabilityTeam { get; set; }

        /// <summary>
        /// Factory that builds a new change proposal view model
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        public NewChangeProposalViewModelFactory(UnitOfWork unitOfWork, SystemUser currentUser)
            : base(unitOfWork, currentUser)
        {}

        /// <summary>
        /// Builds the view model that will be used in the generate change proposal view
        /// </summary>
        /// <returns></returns>
        public override NewChangeProposalViewModel Build()
        {
            var capabilityTeamViewModelFactory =
                new NewCapabilityTeamDocumentViewModelFactory<NewChangeProposalViewModel>(m_unitOfWork, m_currentUser)
                {
                    CapabilityTeam = CapabilityTeam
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
        private SelectList GetConfigurationItemsSelectList(MultiDocumentGroup multiDocumentGroup = null)
        {
            var configurationItems = GetRepository<ConfigurationItem>()
                .Get(configurationItem => configurationItem.Group.Id == CapabilityTeam.Id);

            if (multiDocumentGroup != null)
            {
                var existingConfigurationItems = multiDocumentGroup.ChangeProposals.Select(cp => cp.ConfigurationItem).ToList();
                configurationItems = configurationItems.Except(existingConfigurationItems);
            }

            var configurationItemsList = new SelectList(
                configurationItems.OrderBy(configurationItem => configurationItem.Name),
                "Id", "Name");
            return configurationItemsList;
        }

        /// <summary>
        /// Gets a SelectList of existing multi link numbers ordered by number.
        /// </summary>
        /// <returns>SelectList of existing ML numbers ordered by number.</returns>
        private SelectList GetExistingMultiLinkNumbersSelectList()
        {
            var existingMlList = new SelectList(GetRepository<MultiDocumentGroup>().Get()
                .OrderByDescending(multiDocumentGroup => multiDocumentGroup.Number), "Id", "Number");
            return existingMlList;
        }

        /// <summary>
        /// Get a repository
        /// </summary>
        /// <typeparam name="TEntity">Entity type repository to be used with</typeparam>
        /// <returns>Generic repository</returns>
        private GenericRepository<TEntity> GetRepository<TEntity>() where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }

    }
}