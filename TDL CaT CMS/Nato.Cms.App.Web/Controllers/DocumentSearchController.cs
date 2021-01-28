using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for search for other documents - Ims Documents and General Documents.
    /// </summary>
    public class DocumentSearchController : SearchControllerBase<AllDocumentSearchViewModel, DocumentSearchHitViewModel, Paper>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSearchController"/> class.
        /// </summary>
        /// <param name="logger">Logger for interaction with the database.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public DocumentSearchController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Gets the name of the main view of the searching.
        /// </summary>
        protected override string MainSearchViewName => "DocumentSearch";

        /// <summary>
        /// Gets the name of the main view of the searching.
        /// </summary>
        protected override string ResultsPartialViewName => "_DocumentsPartial";

        /// <summary>
        /// Builds specification to search for documents in database.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add specification to.</param>
        protected override void AddConcreteSpecificationsToBuilder(SpecificationBuilder<Document> specificationBuilder)
        {
            if (ViewModel.OtherDocumentTypeId != null)
            {
                specificationBuilder.AddAnd(document => document.Type.Id == ViewModel.OtherDocumentTypeId);
            }
            else
            {
                specificationBuilder.AddAnd(
                    document => document is ImsDocument
                    || (document.Group.Id == ViewModel.GroupId && document is GeneralDocument));
            }
        }

        /// <summary>
        /// Builds specification to search for papers in database.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add specification to.</param>
        protected override void AddConcreteSpecificationsToBuilder(SpecificationBuilder<Paper> specificationBuilder)
        {
            if (ViewModel.MeetingDocumentTypeId != null)
            {
                specificationBuilder.AddAnd(p => p.Type.Id == ViewModel.MeetingDocumentTypeId);
            }
        }

        /// <summary>
        /// Converts the document model into a document search view model.
        /// </summary>
        /// <param name="document">Document to convert into a view model.</param>
        /// <returns>View model, constructed from a <see cref="Paper"/>.</returns>
        protected override DocumentSearchHitViewModel ConvertToSearchHitViewModel(Paper document)
        {
            return new DocumentSearchHitViewModel()
            {
                Id = document.Id,
                Title = document.Title,
                DocumentNumber = document.DocumentNumber,
                DateSubmitted =
                    document.GetLatestPublishedRevision().ApprovedDate != null
                        ? document.GetLatestPublishedRevision().ApprovedDate.Value.Date
                        : DateTime.MinValue,
                DocumentType = document.Type.Name,
                SubmittingNation = document.Originator.Abbreviation,
                Classification = document.GetLatestPublishedRevision().Classification.Name
            };
        }

        /// <summary>
        /// Returns properties that should be eager loaded as part of the search.
        /// </summary>
        /// <returns>The properties that should be eager loaded.</returns>
        protected override string GetDocumentPropertiesToEagerLoad()
        {
            return "Revisions";
        }

        /// <summary>
        /// Code executed before any public actions (in base class) to check permissions.
        /// </summary>
        /// <param name="groupId">The database ID of the group the search is for.</param>
        protected override void PermissionCheck(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            RequireCurrentUserHasGroupPermission(group, Permission.DocumentsSearch);
        }

        /// <summary>
        /// Populate the view model's specific properties.
        /// </summary>
        protected override void PopulateConcreteViewModelSpecificProperties()
        {
            PopulateDocumentCategoriesSelectList();
            PopulateMeetingDocumentTypesSelectList();
            PopulateOtherDocumentTypesSelectList();
            SetCurrentGroupOnlyState();
        }

        /// <summary>
        /// Sort the results of a query.
        /// </summary>
        /// <param name="results">The results to sort.</param>
        /// <returns>Sorted query results.</returns>
        protected override IEnumerable<Paper> SortResults(IEnumerable<Paper> results)
        {
            return results;
        }

        /// <summary>
        /// Set the <see cref="Group"/> being used in the query.
        /// </summary>
        /// <param name="viewModel">View model that has been sent as a query.</param>
        protected override void SetGroup(AllDocumentSearchViewModel viewModel)
        {
            // Meeting
            if (viewModel.MeetingDocumentTypeId.HasValue)
            {
                Group = GetRepository<Group>().Get(viewModel.GroupId);
            }

            // Other
            if (viewModel.OtherDocumentTypeId.HasValue)
            {
                var requestedDocumentType = GetRepository<DocumentType>().Get(viewModel.OtherDocumentTypeId.Value);
                if (requestedDocumentType.GetType() != typeof(ImsDocumentType))
                {
                    Group = GetRepository<Group>().Get(viewModel.GroupId);
                }
            }
        }

        /// <summary>
        /// Set the state of the <see cref="AllDocumentSearchViewModel.CurrentGroupOnly"/>.
        /// </summary>
        private void SetCurrentGroupOnlyState()
        {
            ViewModel.CurrentGroupOnly = true;
        }

        /// <summary>
        /// Populate the <see cref="AllDocumentSearchViewModel.MeetingDocumentTypes"/> select list with the available <see cref="DocumentType"/>s.
        /// </summary>
        private void PopulateDocumentCategoriesSelectList()
        {
            var documentCategories = new List<DocumentCategory> { new DocumentCategory(1, "Meeting"), new DocumentCategory(2, "Other") };
            ViewModel.DocumentCategories =
                new SelectList(
                    documentCategories,
                    "Id",
                    "Name");
        }

        /// <summary>
        /// Populate the <see cref="AllDocumentSearchViewModel.MeetingDocumentTypes"/> select list with the available <see cref="DocumentType"/>s.
        /// </summary>
        private void PopulateMeetingDocumentTypesSelectList()
        {
            ViewModel.MeetingDocumentTypes =
                new SelectList(
                    GetRepository<DocumentType>().Get().Where(t => t.GetType() == typeof(PaperDocumentType)),
                    "Id",
                    "Name");
        }

        /// <summary>
        /// Populate the <see cref="AllDocumentSearchViewModel.OtherDocumentTypes"/> select list with the available <see cref="DocumentType"/>s.
        /// </summary>
        private void PopulateOtherDocumentTypesSelectList()
        {
            var documentTypes = GetRepository<DocumentType>()
                .Get()
                .Where(type =>
                    type.GetType() == typeof(GeneralDocumentType)
                    || type.GetType() == typeof(ImsDocumentType));

            ViewModel.OtherDocumentTypes = new SelectList(documentTypes, "Id", "Name");
        }
    }
}