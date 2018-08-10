using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Abstract factory that factories building a view for creating new Ims Documents can inherit from
    /// </summary>
    public class NewImsDocumentViewModelFactoryBase<T> : NewDocumentViewModelFactoryBase<T>
        where T : NewImsDocumentViewModel, new()
    {
        /// <summary>
        /// Ims document view model that is currently being built
        /// </summary>
        private T m_viewModelBeingBuilt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewImsDocumentViewModelFactoryBase{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to be used by the factory</param>
        /// <param name="currentUser">User the view is for</param>
        /// <param name="sourceGroup">The group that the document is being published to.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        public NewImsDocumentViewModelFactoryBase(
            UnitOfWork unitOfWork,
            User currentUser,
            Group sourceGroup,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, sourceGroup, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
        }

        /// <summary>
        /// Builds a new document view model
        /// </summary>
        /// <returns>New view model</returns>
        public override T Build()
        {
            SetupViewModel();
            PopulateViewModelSelectLists();

            m_viewModelBeingBuilt.SourceSubstructureId = SourceGroup.Id;

            return m_viewModelBeingBuilt;
        }

        /// <summary>
        /// Sets up the view model being built
        /// </summary>
        private void SetupViewModel()
        {
            var documentViewFactory = new NewDocumentViewModelFactory<T>(UnitOfWork, CurrentUser, SourceGroup, ReleasabilityEditorModelBuilder, ClassificationEditorModelBuilder);

            var viewModel = documentViewFactory.Build();

            m_viewModelBeingBuilt = viewModel;
        }

        /// <summary>
        /// Populates the select lists of the view model
        /// </summary>
        private void PopulateViewModelSelectLists()
        {
            PopulateValidYears();
            PopulateAvailableActionOfficers();
            PopulateTemplateTypes();
        }

        private void PopulateTemplateTypes()
        {
            m_viewModelBeingBuilt.TemplateTypes =
                WebEnumHelper.GetSelectListWithOnlyAttributes<TemplateType>(typeof(ShowOnNewPartialAttribute));
        }

        /// <summary>
        /// Populates the available action offices into the select list
        /// </summary>
        private void PopulateAvailableActionOfficers()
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

            m_viewModelBeingBuilt.ActionOfficers.AvailableChoices = new SelectList(actionOfficers, "Id", "DisplayName");
        }

        /// <summary>
        /// Populates the valid years select list
        /// </summary>
        private void PopulateValidYears()
        {
            var currentYear = DateTime.UtcNow.Year;
            var validYears = new[] { currentYear, currentYear - 1, currentYear - 2 };
            m_viewModelBeingBuilt.ValidYears = new SelectList(validYears, currentYear);
        }
    }
}
