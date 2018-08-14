using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Ac322;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Ac322
{
    /// <summary>
    /// Builder for building a <see cref="UpdateAc322MetadataViewModel"/>.
    /// </summary>
    public class UpdateAc322MetadataViewModelBuilder
    {

        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// The domain model to build the view model with.
        /// </summary>
        private Ac322Document _domainModel;

        /// <summary>
        /// The current user. Required to build the <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private User _user;

        /// <summary>
        /// The view model being built.
        /// </summary>
        private UpdateAc322MetadataViewModel _modelBeingBuilt;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322MetadataViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        public UpdateAc322MetadataViewModelBuilder(
            UnitOfWork unitOfWork,
            ClassificationEditorModelBuilder classificationEditorModelBuilder,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null.");
            _classificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder), "Cannot be null.");
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder), "Cannot be null.");
        }

        /// <summary>
        /// Method for setting the domain model to build the view model with.
        /// </summary>
        /// <param name="ac322Document">The domain model to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateAc322MetadataViewModelBuilder SetDocument(Ac322Document ac322Document)
        {
            _domainModel = ac322Document;
            return this;
        }

        /// <summary>
        /// Method for setting the current user.
        /// </summary>
        /// <param name="user">The current user to set.</param>
        /// <remarks>Required to build the <see cref="ReleasabilityEditorModel"/>.</remarks>
        /// <returns>This builder.</returns>
        public UpdateAc322MetadataViewModelBuilder SetCurrentUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>The view model.</returns>
        public UpdateAc322MetadataViewModel Build()
        {
            Validate();
            _modelBeingBuilt = new UpdateAc322MetadataViewModel(_domainModel);
            PopulateAvailableActionOfficers();
            _modelBeingBuilt.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(_domainModel.Classification.Id)
                .Build();
            _modelBeingBuilt.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(_user)
                .SetSelectedReleasability(_domainModel.Releasability)
                .Build();

            return _modelBeingBuilt;
        }

        /// <summary>
        /// Populates the available action offices into the select list
        /// </summary>
        /// <returns>This builder.</returns>
        private UpdateAc322MetadataViewModelBuilder PopulateAvailableActionOfficers()
        {
            var actionOfficers = _unitOfWork.GetRepository<User>().Get(user => user.AssociatedBody is SupportStaff)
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

        /// <summary>
        /// Method for validating all the member variables and ensuring that the builder is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException("SetCurrentUser not called.", nameof(_user));
            }

            if (_domainModel == null)
            {
                throw new BuilderException("SetDocument not called.", nameof(_domainModel));
            }
        }
    }
}