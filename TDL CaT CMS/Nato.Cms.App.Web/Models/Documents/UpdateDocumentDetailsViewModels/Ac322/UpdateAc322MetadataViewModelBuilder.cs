using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Ac322
{
    /// <summary>
    /// Builder for building a <see cref="UpdateAc322MetadataViewModel"/>.
    /// </summary>
    public class UpdateAc322MetadataViewModelBuilder : BaseUpdateDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// The view model being built.
        /// </summary>
        private UpdateAc322MetadataViewModel _modelBeingBuilt;

        /// <summary>
        /// The current user.
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322MetadataViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="currentUser">The current user.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        public UpdateAc322MetadataViewModelBuilder(
            UnitOfWork unitOfWork,
            User currentUser,
            ClassificationEditorModelBuilder classificationEditorModelBuilder,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            IClassificationService classificationService)
            : base(unitOfWork, currentUser, classificationService, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
            _classificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder), "Cannot be null.");
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder), "Cannot be null.");
            _currentUser = currentUser
                ?? throw new ArgumentNullException(nameof(currentUser), "Cannot be null.");
        }

        /// <summary>
        /// Method for setting the domain model to build the view model with.
        /// </summary>
        /// <param name="ac322Document">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateAc322MetadataViewModelBuilder WithAc322Document(Ac322Document ac322Document)
        {
            BaseDocument = ac322Document as Ac322Document;
            return this;
        }

        /// <summary>
        /// Method for setting the view model to get selected values from.
        /// </summary>
        /// <param name="viewModel">The view model to get the selected values from</param>
        /// <returns>This builder.</returns>
        public UpdateAc322MetadataViewModelBuilder WithViewModel(UpdateAc322MetadataViewModel viewModel)
        {
            BaseViewModel = viewModel as UpdateAc322MetadataViewModel;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>The view model.</returns>
        public UpdateAc322MetadataViewModel Build()
        {
            if (BaseDocument == null
                && BaseViewModel != null)
            {
                var viewModel = BaseViewModel as UpdateAc322MetadataViewModel;
                _modelBeingBuilt = new UpdateAc322MetadataViewModel(viewModel)
                {
                    Classification = _classificationEditorModelBuilder
                        .SetSelectedClassification(viewModel.Classification.ClassificationId.Value)
                        .Build(),
                    Releasability = _releasabilityEditorModelBuilder
                        .SetEditorUser(_currentUser)
                        .SetSelectedReleasability(viewModel.Releasability.ReleasabilityId.Value)
                        .Build()
                };
                if (viewModel.ActionOfficers.SelectedValuesString.IsNullOrWhiteSpace() == false)
                {
                    _modelBeingBuilt.ActionOfficers.SelectedItems = UnitOfWork.GetRepository<User>().Get(user => viewModel.ActionOfficers.SelectedValues.Contains(user.Id)).Select(officer => officer.Id).ToList();
                }
            }
            else
            {
                _modelBeingBuilt = new UpdateAc322MetadataViewModel(BaseDocument as Ac322Document);
                _modelBeingBuilt.Classification = _classificationEditorModelBuilder
                        .SetSelectedClassification(BaseDocument.Classification.Id)
                        .Build();
                _modelBeingBuilt.Releasability = _releasabilityEditorModelBuilder
                        .SetEditorUser(_currentUser)
                        .SetSelectedReleasability(BaseDocument.Releasability.Id)
                        .Build();
                ConstructViewModel(_modelBeingBuilt);
            }

            PopulateAvailableActionOfficers();

            return _modelBeingBuilt;
        }

        /// <summary>
        /// Populates the available action offices into the select list
        /// </summary>
        /// <returns>This builder.</returns>
        private UpdateAc322MetadataViewModelBuilder PopulateAvailableActionOfficers()
        {
            var actionOfficers = UnitOfWork.GetRepository<User>().Get(user => user.AssociatedBody is SupportStaff)
                .Select(
                    user =>
                        new
                        {
                            Id = user.Id,
                            DisplayName =
                                string.Format(
                                    "{0} {1} {2}, {3}",
                                    user.NatoRankTitle.Name,
                                    user.FirstName,
                                    user.LastName,
                                    user.Nationality.Abbreviation)
                        });

            _modelBeingBuilt.ActionOfficers.AvailableChoices = new SelectList(actionOfficers, "Id", "DisplayName");

            return this;
        }
    }
}