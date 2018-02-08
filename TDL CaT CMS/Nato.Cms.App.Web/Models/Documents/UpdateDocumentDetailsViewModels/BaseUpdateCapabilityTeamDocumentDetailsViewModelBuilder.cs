using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// The base builder for updating a <see cref="CapabilityTeamDocument"/>.
    /// </summary>
    public abstract class BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Helper for constructing a <see cref="ReleasabilityMembersViewModel"/> model.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// The current user.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Builder to create <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">The current user that is building the view model.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        public BaseUpdateCapabilityTeamDocumentDetailsViewModelBuilder(UnitOfWork unitOfWork, User currentUser, ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (currentUser == null)
            {
                throw new ArgumentNullException(nameof(currentUser), "Current user cannot be null.");
            }

            _currentUser = currentUser;
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder));
            UnitOfWork = unitOfWork;
            ReleasabilityHelper = new ReleasabilityHelper(currentUser, unitOfWork.GetRepository<Releasability>());
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
        }

        /// <summary>
        /// Gets the Unit of work for interaction with the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Gets or sets the Document that is currently being built.
        /// </summary>
        protected Document BaseDocument { get; set; }

        /// <summary>
        /// Gets or sets the view model that is currently being built.
        /// </summary>
        protected BaseUpdateCapabilityTeamDocumentViewModel BaseViewModel { get; set; }

        /// <summary>
        /// Gets the helper for interacting with <see cref="Releasabilities"/>.
        /// </summary>
        protected ReleasabilityHelper ReleasabilityHelper { get; private set; }

        /// <summary>
        /// Append properties to an existing view model.
        /// </summary>
        /// <param name="viewModel">View model to append properties to.</param>
        protected void ConstructViewModel(BaseUpdateCapabilityTeamDocumentViewModel viewModel)
        {
            if (BaseViewModel == null)
            {
                viewModel.Title = BaseDocument.Title;
                viewModel.ClassificationId = BaseDocument.Classification.Id;
            }

            viewModel.DocumentId = BaseDocument.Id;
            viewModel.RevisionId = BaseDocument.GetLatestCreatedRevision().Id;
            viewModel.IsFirstRevision = BaseDocument.Revisions.Count == 1;
            viewModel.Classifications = GetClassificationsSelectList();
            viewModel.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(_currentUser)
                .Build();
        }

        /// <summary>
        /// Gets a SelectList of classifications ordered by name.
        /// </summary>
        /// <returns>SelectList of classifications ordered by name.</returns>
        protected SelectList GetClassificationsSelectList()
        {
            var classificationsList = new SelectList(
                UnitOfWork.GetRepository<Classification>().Get()
                    .OrderBy(classification => classification.Name),
                "Id",
                "Name");
            return classificationsList;
        }

        /// <summary>
        /// Retrieve the Id of the <see cref="Releasability"/> for the <see cref="CapabilityTeamDocument"/>.
        /// </summary>
        /// <returns>Id of the <see cref="Releasability"/> for the <see cref="CapabilityTeamDocument"/>.</returns>
        /// <remarks>
        /// If the previously selected <see cref="Releasability"/> was an Originators Choice, the ID returned is
        /// set to the original Originators Choice selection.
        /// </remarks>
        protected int GetReleasabilityId()
        {
            var releasabiiltyId = BaseDocument.Releasability.Id;

            if (BaseDocument.Releasability.OriginatorsChoice)
            {
                releasabiiltyId = ReleasabilityHelper.OriginatorsChoiceId;
            }

            return releasabiiltyId;
        }
    }
}