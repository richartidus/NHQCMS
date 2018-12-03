using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// Builder for building a <see cref="BaseUpdateImsDocumentViewModel"/>.
    /// </summary>
    public class BaseUpdateImsDocumentDetailsViewModelBuilder : BaseUpdateDocumentDetailsViewModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUpdateImsDocumentDetailsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="currentUser">The current user.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for building a <see cref="ReleasabilityEditorModel"/>.</param>
        public BaseUpdateImsDocumentDetailsViewModelBuilder(
            UnitOfWork unitOfWork,
            User currentUser,
            ClassificationEditorModelBuilder classificationEditorModelBuilder,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder)
            : base(unitOfWork, currentUser, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <param name="viewModelBeingBuilt">The view model to populate the Ims properties for.</param>
        /// <returns>The view model.</returns>
        protected BaseUpdateImsDocumentViewModel PopulateImsProperties(BaseUpdateImsDocumentViewModel viewModelBeingBuilt)
        {
            viewModelBeingBuilt.ActionOfficers.AvailableChoices = PopulateAvailableActionOfficers();
            if (BaseDocument == null
                && BaseViewModel != null)
            {
                viewModelBeingBuilt.Classification = ClassificationEditorModelBuilder
                        .SetSelectedClassification(BaseViewModel.Classification.ClassificationId.Value)
                        .Build();

                ReleasabilityEditorModelBuilder
                    .SetEditorUser(CurrentUser)
                    .SetModelBuilding(BaseViewModel.Releasability);

                if (BaseViewModel.Releasability.ReleasabilityId.Value > 0)
                {
                    ReleasabilityEditorModelBuilder
                         .SetSelectedReleasability(BaseViewModel.Releasability.ReleasabilityId.Value);
                }

                viewModelBeingBuilt.Releasability = ReleasabilityEditorModelBuilder.Build();

                if (string.IsNullOrWhiteSpace(viewModelBeingBuilt.ActionOfficers.SelectedValuesString) == false)
                {
                    viewModelBeingBuilt.ActionOfficers.SelectedItems = UnitOfWork.GetRepository<User>().Get(user => viewModelBeingBuilt.ActionOfficers.SelectedValues.Contains(user.Id)).Select(officer => officer.Id).ToList();
                }
            }
            else
            {
                ConstructViewModel(viewModelBeingBuilt);
            }

            return viewModelBeingBuilt;
        }

        /// <summary>
        /// Populates the SelectList with all the available action officers.
        /// </summary>
        /// <returns><see cref="MultipleChoiceSelectListModel"/>.</returns>
        protected SelectList PopulateAvailableActionOfficers()
        {
            var returnResult = new MultipleChoiceSelectListModel();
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

            return new SelectList(actionOfficers, "Id", "DisplayName");
        }
    }
}