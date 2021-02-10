using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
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
        public JsonResult GetMeetingIdsForGroup(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            var meetings =
                new SelectList(
                    group.GetAllOpenAndClosedMeetings(),
                    "Id",
                    "Number");
            return Json(meetings);
        }

        /// <summary>
        /// Method for getting the results of the search.
        /// </summary>
        /// <param name="criteria">The criteria to search for.</param>
        /// <returns>The search results of the search performed.</returns>
        public override JsonResult GetResults(AllDocumentSearchViewModel criteria)
        {
            PermissionCheck(criteria.GroupId);

            ViewModel = criteria;
            SetGroup(criteria);

            var retrievedDocuments = default(IEnumerable<Document>);

            if (criteria.SelectedGroupId == null)
            {
                var currentUser = GetCurrentUser();
                var groups = currentUser.GetActiveGroups();

                foreach (var group in groups)
                {
                    var specification = BuildSearchSpecificationFromViewModel();

                    var propertiesToEagerLoad = GetDocumentPropertiesToEagerLoad();
                    if (propertiesToEagerLoad == string.Empty)
                    {
                        retrievedDocuments = GetRepository<Document>()
                            .GetPublished<Document>(group, specification, noTracking: true);
                    }
                    else
                    {
                        retrievedDocuments = GetRepository<Document>()
                            .GetPublished<Document>(group, specification, propertiesToEagerLoad, true);
                    }

                    retrievedDocuments = SortResults(retrievedDocuments);
                }
            }
            else
            {
                var specification = BuildSearchSpecificationFromViewModel();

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
            }

            var results = retrievedDocuments.Select(ConvertToSearchHitViewModel);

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
                if (ViewModel.CurrentGroupOnly || ViewModel.SelectedGroupId == null)
                {
                    specificationBuilder.AddAnd(
                    document => document is ImsDocument
                    || (document.Group.Id == ViewModel.GroupId && document is GeneralDocument)
                    || (document.Group.Id == ViewModel.GroupId && document is Paper));
                }
                else
                {
                    specificationBuilder.AddAnd(
                    document => document is ImsDocument
                    || (document.Group.Id == ViewModel.SelectedGroupId && document is GeneralDocument)
                    || (document.Group.Id == ViewModel.SelectedGroupId && document is Paper));
                }
            }
        }

        /// <summary>
        /// Set the <see cref="Group"/> being used in the query.
        /// </summary>
        /// <param name="viewModel">View model that has been sent as a query.</param>
        protected override void SetGroup(AllDocumentSearchViewModel viewModel)
        {
            if (viewModel.TypeId.HasValue)
            {
                var requestedDocumentType = GetRepository<DocumentType>().Get(viewModel.TypeId.Value);
                if (requestedDocumentType.GetType() != typeof(ImsDocumentType))
                {
                    Group = GetRepository<Group>().Get(viewModel.GroupId);
                }
            }

            if (viewModel.CurrentGroupOnly == false)
            {
                Group = GetRepository<Group>().Get((int)viewModel.SelectedGroupId);
            }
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
            PopulateGroupsSelectList();
            SetCurrentGroupOnlyState();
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
        /// Converts the document model into a document search view model.
        /// </summary>
        /// <param name="document">Document to convert into a view model.</param>
        /// <returns>View model, constructed from a <see cref="Paper"/>.</returns>
        protected override DocumentSearchHitViewModel ConvertToSearchHitViewModel(Document document)
        {
            var documentSearchHitViewModel = new DocumentSearchHitViewModel()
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

            var isPaper = document as Paper != null;

            if (isPaper)
            {
                documentSearchHitViewModel.MeetingNumber =
                    document.GetLatestPublishedRevision().Meeting.Number;
                documentSearchHitViewModel.MeetingSubmittedAtId =
                    document.GetLatestPublishedRevision().Meeting.Id;
            }

            return documentSearchHitViewModel;
        }

        /// <summary>
        /// Sort the results of a query.
        /// </summary>
        /// <param name="results">The results to sort.</param>
        /// <returns>Sorted query results.</returns>
        protected override IEnumerable<Document> SortResults(IEnumerable<Document> results)
        {
            if (ViewModel.MeetingId != null)
            {
                results =
                    results.Where(r => r.GetLatestPublishedRevision().Meeting.Id == ViewModel.MeetingId);
            }

            return results;
        }

        /// <summary>
        /// Populate the <see cref="DocumentSearchViewModel.Types"/> select list with the available <see cref="DocumentType"/>s.
        /// </summary>
        private void PopulateDocumentTypesSelectList()
        {
            var documentTypes = GetRepository<DocumentType>()
                .Get()
                .Where(type =>
                    type.GetType() == typeof(GeneralDocumentType)
                    || type.GetType() == typeof(ImsDocumentType));

            ViewModel.Types = new SelectList(documentTypes, "Id", "Name");
        }

        /// <summary>
        /// Set the state of the <see cref="AllDocumentSearchViewModel.CurrentGroupOnly"/>.
        /// </summary>
        private void SetCurrentGroupOnlyState()
        {
            ViewModel.CurrentGroupOnly = true;
            ViewModel.SelectedGroupId = ViewModel.GroupId;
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
        private void PopulateGroupsSelectList()
        {
            var currentUser = GetCurrentUser();
            var groups = currentUser.GetActiveGroups();

            ViewModel.Groups =
                new SelectList(
                    groups,
                    "Id",
                    "Name");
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

        /// <summary>
        /// Populates the select lists common to all search view models.
        /// </summary>
        private void PopulateSearchViewModelSelectLists()
        {
            PopulateOriginatorSelectList();
            PopulateMeetingSelectList();
        }
    }
}
