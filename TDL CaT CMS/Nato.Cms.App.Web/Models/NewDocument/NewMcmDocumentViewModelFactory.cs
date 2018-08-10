using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Generates and populates instances of <see cref="NewMcmDocumentViewModel"/>.
    /// </summary>
    public class NewMcmDocumentViewModelFactory : NewDocumentViewModelFactory<NewMcmDocumentViewModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewMcmDocumentViewModelFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="currentUser">The user generating the document.</param>
        /// <param name="sourceGroup">The group the new document is originating from.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        public NewMcmDocumentViewModelFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Builds the <see cref="NewMcmDocumentViewModel"/>.
        /// </summary>
        /// <returns>Built view model.</returns>
        public override NewMcmDocumentViewModel Build()
        {
            base.Build();
            PopulateAdditionalSelectLists();

            return ViewModelBeingBuilt;
        }

        /// <summary>
        /// Populates additional <see cref="SelectList"/> properties in the view model.
        /// </summary>
        private void PopulateAdditionalSelectLists()
        {
            PopulateValidYears();
            PopulateAvailableActionOfficers();
        }

        /// <summary>
        /// Populates the available action offices into the select list.
        /// </summary>
        private void PopulateAvailableActionOfficers()
        {
            var actionOfficers = UnitOfWork
                .GetRepository<User>()
                .Get(user => user.AssociatedBody is SupportStaff)
                .Select(user =>
                    new
                    {
                        user.Id,
                        DisplayName = string.Format(
                            "{0} {1} {2}, {3}",
                            user.NatoRankTitle.Name,
                            user.FirstName,
                            user.LastName,
                            user.Nationality.Abbreviation)
                    });

            ViewModelBeingBuilt.ActionOfficers.AvailableChoices = new SelectList(actionOfficers, "Id", "DisplayName");
        }

        /// <summary>
        /// Populates the valid years select list.
        /// </summary>
        private void PopulateValidYears()
        {
            var currentYear = DateTime.UtcNow.Year;
            var validYears = new[] { currentYear, currentYear - 1, currentYear - 2 };
            ViewModelBeingBuilt.ValidYears = new SelectList(validYears, currentYear);
        }
    }
}
