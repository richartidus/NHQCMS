using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Factory that builds a view model used in the new change proposal view
    /// </summary>
    public class NewChangeProposalViewModelFactory : NewDocumentViewModelFactoryBase<NewChangeProposalViewModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewChangeProposalViewModelFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory.</param>
        /// <param name="sourceGroup">The group that the view model is for.</param>
        /// <param name="currentUser">User the view is for.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        public NewChangeProposalViewModelFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Builds the view model that will be used in the generate change proposal view
        /// </summary>
        /// <returns>Constructed view model.</returns>
        public override NewChangeProposalViewModel Build()
        {
            var capabilityTeamViewModelFactory =
                new NewCapabilityTeamDocumentViewModelFactory<NewChangeProposalViewModel>(
                    UnitOfWork,
                    CurrentUser,
                    SourceGroup,
                    ReleasabilityEditorModelBuilder,
                    ClassificationEditorModelBuilder);

            var viewModel = capabilityTeamViewModelFactory.Build();

            viewModel.ExistingMultiLinkNumbers = GetExistingMultiLinkNumbersSelectList();
            viewModel.ConfigurationItems = GetConfigurationItemsSelectList();

            return viewModel;
        }

        /// <summary>
        /// Gets a SelectList of configuration items ordered by name.
        /// </summary>
        /// <returns>SelectList of configuration items ordered by name.</returns>
        protected SelectList GetConfigurationItemsSelectList()
        {
            var configurationItems = UnitOfWork.GetRepository<ConfigurationItem>()
                .Get(configurationItem => configurationItem.Group.Id == SourceGroup.Id);

            var configurationItemsList = new SelectList(
                configurationItems.OrderBy(configurationItem => configurationItem.Name),
                "Id",
                "Name");
            return configurationItemsList;
        }

        /// <summary>
        /// Gets a SelectList of existing Multi Document numbers ordered by number.
        /// </summary>
        /// <returns>SelectList of existing ML numbers ordered by number.</returns>
        protected SelectList GetExistingMultiLinkNumbersSelectList()
        {
            var existingMultiDocumentNumbers = UnitOfWork
                .GetRepository<MultiDocumentGroup>()
                .UnderlyingDbSet()
                .Where(multiDocumentGroup => multiDocumentGroup.Group.Id == SourceGroup.Id)
                .OrderByDescending(multiDocumentGroup => multiDocumentGroup.Number);

            var existingMlList = new SelectList(
                existingMultiDocumentNumbers,
                "Id",
                "Number");
            return existingMlList;
        }
    }
}
