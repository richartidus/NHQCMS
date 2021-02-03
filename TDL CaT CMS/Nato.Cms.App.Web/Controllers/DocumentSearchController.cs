using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for search for all documents.
    /// </summary>
    public class DocumentSearchController : SearchControllerBase<AllDocumentSearchViewModel, DocumentSearchHitViewModel, Document>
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
        /// Method for getting the results of the search.
        /// </summary>
        /// <param name="criteria">The criteria to search for.</param>
        /// <returns>The search results of the search performed.</returns>
        public override JsonResult GetResults(AllDocumentSearchViewModel criteria)
        {
            PermissionCheck(criteria.GroupId);

            ViewModel = criteria;

            var results = default(IEnumerable<DocumentSearchHitViewModel>);

            if (criteria.CurrentGroupOnly)
            {
                SetGroup(criteria);

                var specification = BuildSearchSpecificationFromViewModel();

                var retrievedDocuments = default(IEnumerable<Document>);

                var propertiesToEagerLoad = GetDocumentPropertiesToEagerLoad();
                if (propertiesToEagerLoad == string.Empty)
                {
                    retrievedDocuments = GetRepository<Document>()
                        .GetPublished<Document>(Group, specification, noTracking: true);
                }
                else
                {
                    retrievedDocuments = GetRepository<Document>()
                        .GetPublished<Document>(Group, specification, propertiesToEagerLoad, true);
                }

                retrievedDocuments = SortResults(retrievedDocuments);

                results = retrievedDocuments.Select(ConvertToSearchHitViewModel);
            }
            else
            {
                var currentUser = GetCurrentUser();
                var groups = currentUser.GetActiveGroups();

                foreach (var group in groups)
                {
                    var specification = BuildSearchSpecificationFromViewModel();

                    var retrievedDocuments = default(IEnumerable<Document>);

                    var propertiesToEagerLoad = GetDocumentPropertiesToEagerLoad();
                    if (propertiesToEagerLoad == string.Empty)
                    {
                        retrievedDocuments = GetRepository<Document>()
                            .GetPublished<Document>(Group, specification, noTracking: true);
                    }
                    else
                    {
                        retrievedDocuments = GetRepository<Document>()
                            .GetPublished<Document>(Group, specification, propertiesToEagerLoad, true);
                    }

                    retrievedDocuments = SortResults(retrievedDocuments);

                    results = results.Concat(retrievedDocuments.Select(ConvertToSearchHitViewModel));
                }
            }

            return Json(results);
        }

        /// <summary>
        /// Builds specification to search for documents in database.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add specification to.</param>
        protected override void AddConcreteSpecificationsToBuilder(SpecificationBuilder<Document> specificationBuilder)
        {
            if (ViewModel.TypeId != null)
            {
                specificationBuilder.AddAnd(document => document.Type.Id == ViewModel.TypeId);
            }
            else
            {
                specificationBuilder.AddAnd(
                    document => document is ImsDocument
                    || (document.Group.Id == ViewModel.GroupId && document is GeneralDocument));

                specificationBuilder.AddOr(
                    document => document.Group.Id == ViewModel.GroupId && document is Paper);
            }
        }

        /// <summary>
        /// Converts the document model into a document search view model.
        /// </summary>
        /// <param name="document">Document to convert into a view model.</param>
        /// <returns>View model, constructed from a <see cref="Paper"/>.</returns>
        protected override DocumentSearchHitViewModel ConvertToSearchHitViewModel(Document document)
        {
            var meeting = document.GetLatestPublishedRevision().Meeting;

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
                MeetingNumber =
                    document.GetLatestPublishedRevision().Meeting != null
                        ? meeting.Number
                        : (int?)null,
                MeetingSubmittedAtId =
                    document.GetLatestPublishedRevision().Meeting != null
                        ? meeting.Id
                        : (int?)null,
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
            PopulateSearchViewModelSelectLists();
            PopulateMeetingDocumentTypesSelectList();
            PopulateOtherDocumentTypesSelectList();
            SetCurrentGroupOnlyState();
        }

        /// <summary>
        /// Sort the results of a query.
        /// </summary>
        /// <param name="results">The results to sort.</param>
        /// <returns>Sorted query results.</returns>
        protected override IEnumerable<Document> SortResults(IEnumerable<Document> results)
        {
            return results;
        }

        /// <summary>
        /// Sets the group propoerty of the object to the supplied view model.
        /// </summary>
        /// <param name="viewModel">The view model used to construct the query.</param>
        protected override void SetGroup(AllDocumentSearchViewModel viewModel)
        {
            Group = GetRepository<Group>().Get(viewModel.GroupId);
        }

        /// <summary>
        /// Set the state of the <see cref="AllDocumentSearchViewModel.CurrentGroupOnly"/>.
        /// </summary>
        private void SetCurrentGroupOnlyState()
        {
            ViewModel.CurrentGroupOnly = true;
        }

        /// <summary>
        /// Builds the view model to be returned.
        /// </summary>
        /// <param name="groupId">The Id of the group to build the view model with.</param>
        private void BuildViewModel(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            ViewModel = new AllDocumentSearchViewModel { GroupId = group.Id, GroupName = group.Name };
            PopulateConcreteViewModelSpecificProperties();
        }

        /// <summary>
        /// Populates the originators select list.
        /// </summary>
        private void PopulateOriginatorSelectList()
        {
            ViewModel.Originators =
                new SelectList(
                    GetRepository<DocumentOwner>().Get().OrderBy(o => o.GetType().Name).ThenBy(o => o.Name),
                    "Id",
                    "Name");
        }

        /// <summary>
        /// Populates the select lists common to all search view models.
        /// </summary>
        private void PopulateSearchViewModelSelectLists()
        {
            PopulateOriginatorSelectList();
            PopulateMeetingSelectList();
        }

        /// <summary>
        /// Populates the meeting select list.
        /// </summary>
        private void PopulateMeetingSelectList()
        {
            var group = GetRepository<Group>().Get(ViewModel.GroupId);
            ViewModel.Meetings =
                new SelectList(
                    group.GetAllOpenAndClosedMeetings(),
                    "Id",
                    "Number");
        }

        /// <summary>
        /// Populate the <see cref="AllDocumentSearchViewModel.Types"/> select list with the available Meeting <see cref="DocumentType"/>s.
        /// </summary>
        private void PopulateMeetingDocumentTypesSelectList()
        {
            var group = new SelectListGroup() { Name = "Meeting" };

            var documentTypes = GetRepository<DocumentType>().Get()
                .Where(t => t.GetType() == typeof(PaperDocumentType))
                .Select(i => new SelectListItem() { Value = $"{i.Id}", Text = $"{i.Name}", Group = group });

            ViewModel.Types = documentTypes;
        }

        /// <summary>
        /// Populate the <see cref="AllDocumentSearchViewModel.Types"/> select list with the available NATO <see cref="DocumentType"/>s.
        /// </summary>
        private void PopulateOtherDocumentTypesSelectList()
        {
            var group = new SelectListGroup() { Name = "NATO" };

            var documentTypes = GetRepository<DocumentType>()
                .Get()
                .Where(type =>
                    type.GetType() == typeof(GeneralDocumentType)
                    || type.GetType() == typeof(ImsDocumentType))
                    .Select(i => new SelectListItem() { Value = $"{i.Id}", Text = $"{i.Name}", Group = group });

            ViewModel.Types = ViewModel.Types.Concat(documentTypes);
        }
    }
}