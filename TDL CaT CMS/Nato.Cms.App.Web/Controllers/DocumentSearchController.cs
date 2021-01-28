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
    public class DocumentSearchController : CmsController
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
        /// Gets or sets the group the document search is being initiated for.
        /// </summary>
        protected Group Group { get; set; }

        /// <summary>
        /// Gets or sets the view model that will be returned.
        /// </summary>
        protected AllDocumentSearchViewModel ViewModel { get; set; }

        /// <summary>
        /// Gets the name of the main view of the searching.
        /// </summary>
        protected string MainSearchViewName => "DocumentSearch";

        /// <summary>
        /// Gets the name of the main view of the searching.
        /// </summary>
        protected string ResultsPartialViewName => "_DocumentsPartial";

        /// <summary>
        /// Method for returning the main view.
        /// </summary>
        /// <param name="groupId">The Id of the group to perform permission checks and build the view model.</param>
        /// <returns>The main view.</returns>
        [GroupSideBar("groupId")]
        public ActionResult Search(int groupId)
        {
            PermissionCheck(groupId);

            BuildViewModel(groupId);
            return View(MainSearchViewName, ViewModel);
        }

        /// <summary>
        /// Method for getting the results of the search.
        /// </summary>
        /// <param name="criteria">The criteria to search for.</param>
        /// <returns>The search results of the search performed.</returns>
        public JsonResult GetResults(AllDocumentSearchViewModel criteria)
        {
            ViewModel = criteria;
            SetGroup(criteria);

            var results = default(IEnumerable<DocumentSearchHitViewModel>);

            var propertiesToEagerLoad = GetDocumentPropertiesToEagerLoad();

            if (criteria.CurrentGroupOnly)
            {
                PermissionCheck(criteria.GroupId);

                if (criteria.DocumentCategoryId == 1 || criteria.DocumentCategoryId == null)
                {
                    results = GetResultsForMeetingDocuments(Group, propertiesToEagerLoad, results);
                }

                if (criteria.DocumentCategoryId == 2 || criteria.DocumentCategoryId == null)
                {
                    results = GetResultsForOtherDocuments(Group, propertiesToEagerLoad, results);
                }
            }
            else
            {
                var currentUser = GetCurrentUser();
                var groups = currentUser.GetActiveGroups();

                foreach (var group in groups)
                {
                    if (criteria.DocumentCategoryId == 1 || criteria.DocumentCategoryId == null)
                    {
                        results = GetResultsForMeetingDocuments(group, propertiesToEagerLoad, results);
                    }

                    if (criteria.DocumentCategoryId == 2 || criteria.DocumentCategoryId == null)
                    {
                        results = GetResultsForOtherDocuments(group, propertiesToEagerLoad, results);
                    }
                }
            }

            return Json(results);
        }

        /// <summary>
        /// Code executed before any public actions (in base class) to check permissions.
        /// </summary>
        /// <param name="groupId">The database ID of the group the search is for.</param>
        private void PermissionCheck(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            RequireCurrentUserHasGroupPermission(group, Permission.DocumentsSearch);
        }

        /// <summary>
        /// Method for getting the results of the search for Meeting Documents.
        /// </summary>
        /// <param name="group">The group the search is for.</param>
        /// <param name="propertiesToEagerLoad">The properties that should be eager loaded as part of the search.</param>
        /// <param name="results">The current results from previous searches.</param>
        /// <returns>The results from the search</returns>
        private IEnumerable<DocumentSearchHitViewModel> GetResultsForMeetingDocuments(Group group, string propertiesToEagerLoad, IEnumerable<DocumentSearchHitViewModel> results)
        {
            var meetingDocumentSpecification = BuildSearchSpecificationFromViewModelForPaper();

            var meetingDocuments = default(IEnumerable<Paper>);

            if (propertiesToEagerLoad == string.Empty)
            {
                meetingDocuments = GetRepository<Paper>()
                    .GetPublished<Paper>(group, meetingDocumentSpecification, noTracking: true);
            }
            else
            {
                meetingDocuments = GetRepository<Paper>()
                    .GetPublished<Paper>(group, meetingDocumentSpecification, propertiesToEagerLoad, true);
            }

            return results = results != null ? results.Concat(meetingDocuments.Select(ConvertToSearchHitViewModel)) :
                meetingDocuments.Select(ConvertToSearchHitViewModel);
        }

        /// <summary>
        /// Method for getting the results of the search for Other Documents.
        /// </summary>
        /// <param name="group">The group the search is for.</param>
        /// <param name="propertiesToEagerLoad">The properties that should be eager loaded as part of the search.</param>
        /// <param name="results">The current results from previous searches.</param>
        /// <returns>The results from the search</returns>
        private IEnumerable<DocumentSearchHitViewModel> GetResultsForOtherDocuments(Group group, string propertiesToEagerLoad, IEnumerable<DocumentSearchHitViewModel> results)
        {
            var otherDocumentSpecification = BuildSearchSpecificationFromViewModelForDocument();

            var otherDocuments = default(IEnumerable<Document>);

            if (propertiesToEagerLoad == string.Empty)
            {
                otherDocuments = GetRepository<Document>()
                    .GetPublished<Document>(group, otherDocumentSpecification, noTracking: true);
            }
            else
            {
                otherDocuments = GetRepository<Document>()
                    .GetPublished<Document>(group, otherDocumentSpecification, propertiesToEagerLoad, true);
            }

            return results = results != null ? results.Concat(otherDocuments.Select(ConvertToSearchHitViewModel)) :
                otherDocuments.Select(ConvertToSearchHitViewModel);
        }

        /// <summary>
        /// Adds specification criteria common to all searches to the builder.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add common specifications to.</param>
        private void AddCommonSpecificationsToBuilder(SpecificationBuilder<Document> specificationBuilder)
        {
            if (!string.IsNullOrEmpty(ViewModel.Title))
            {
                specificationBuilder.AddAnd(p => p.Title.ToLower().Contains(ViewModel.Title.ToLower()));
            }

            if (ViewModel.MeetingId != null)
            {
                specificationBuilder.AddAnd(
                    p => p.Revisions.FirstOrDefault(r => r.RevisionNumber == 0).Meeting.Id == ViewModel.MeetingId);
            }

            if (ViewModel.OriginatorId != null)
            {
                specificationBuilder.AddAnd(p => p.Originator.Id == ViewModel.OriginatorId);
            }
        }

        /// <summary>
        /// Builds specification to search for documents in database.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add specification to.</param>
        private void AddConcreteSpecificationsToBuilder(SpecificationBuilder<Document> specificationBuilder)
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
        private void AddConcreteSpecificationsToBuilder(SpecificationBuilder<Paper> specificationBuilder)
        {
            if (ViewModel.MeetingDocumentTypeId != null)
            {
                specificationBuilder.AddAnd(p => p.Type.Id == ViewModel.MeetingDocumentTypeId);
            }
        }

        /// <summary>
        /// Adds specification criteria common to all searches to the builder.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add common specifications to.</param>
        private void AddCommonSpecificationsToBuilder(SpecificationBuilder<Paper> specificationBuilder)
        {
            if (!string.IsNullOrEmpty(ViewModel.Title))
            {
                specificationBuilder.AddAnd(p => p.Title.ToLower().Contains(ViewModel.Title.ToLower()));
            }

            if (ViewModel.MeetingId != null)
            {
                specificationBuilder.AddAnd(
                    p => p.Revisions.FirstOrDefault(r => r.RevisionNumber == 0).Meeting.Id == ViewModel.MeetingId);
            }

            if (ViewModel.OriginatorId != null)
            {
                specificationBuilder.AddAnd(p => p.Originator.Id == ViewModel.OriginatorId);
            }
        }

        /// <summary>
        /// Converts the document model into a document search view model.
        /// </summary>
        /// <param name="document">Document to convert into a view model.</param>
        /// <returns>View model, constructed from a <see cref="Paper"/>.</returns>
        private DocumentSearchHitViewModel ConvertToSearchHitViewModel(Document document)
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
                MeetingNumber = null,
                SubmittingNation = document.Originator.Abbreviation,
                Classification = document.GetLatestPublishedRevision().Classification.Name
            };
        }

        /// <summary>
        /// Converts paper domain model into paper search view model
        /// </summary>
        /// <param name="paper">Paper to convert into a view model.</param>
        /// <returns>View model, constructed from a <see cref="Paper"/>.</returns>
        private DocumentSearchHitViewModel ConvertToSearchHitViewModel(Paper paper)
        {
            return new DocumentSearchHitViewModel()
            {
                Id = paper.Id,
                Title = paper.Title,
                DocumentNumber = paper.DocumentNumber,
                DateSubmitted =
                    paper.GetLatestPublishedRevision().ApprovedDate != null
                        ? paper.GetLatestPublishedRevision().ApprovedDate.Value.Date
                        : DateTime.MinValue,
                DocumentType = paper.Type.Name,
                MeetingNumber = paper.GetLatestPublishedRevision().Meeting.Number,
                MeetingSubmittedAtId = paper.GetLatestPublishedRevision().Meeting.Id,
                SubmittingNation = paper.Originator.Abbreviation,
                Classification = paper.GetLatestPublishedRevision().Classification.Name
            };
        }

        /// <summary>
        /// Sets the group propoerty of the object to the supplied view model.
        /// </summary>
        /// <param name="viewModel">The view model used to construct the query.</param>
        private void SetGroup(AllDocumentSearchViewModel viewModel)
        {
            Group = GetRepository<Group>().Get(viewModel.GroupId);
        }

        /// <summary>
        /// Returns properties that should be eager loaded as part of the search.
        /// </summary>
        /// <returns>The properties that should be eager loaded.</returns>
        private string GetDocumentPropertiesToEagerLoad()
        {
            return "Revisions";
        }

        /// <summary>
        /// Builds the specification from the view model.
        /// </summary>
        /// <returns>A built search specification.</returns>
        private SpecificationBuilder<Document> BuildSearchSpecificationFromViewModelForDocument()
        {
            var specificationBuilder = new SpecificationBuilder<Document>();

            AddCommonSpecificationsToBuilder(specificationBuilder);
            AddConcreteSpecificationsToBuilder(specificationBuilder);

            return specificationBuilder;
        }

        /// <summary>
        /// Builds the specification from the view model.
        /// </summary>
        /// <returns>A built search specification.</returns>
        private SpecificationBuilder<Paper> BuildSearchSpecificationFromViewModelForPaper()
        {
            var specificationBuilder = new SpecificationBuilder<Paper>();

            AddCommonSpecificationsToBuilder(specificationBuilder);
            AddConcreteSpecificationsToBuilder(specificationBuilder);

            return specificationBuilder;
        }

        /// <summary>
        /// Populate the view model's specific properties.
        /// </summary>
        private void PopulateConcreteViewModelSpecificProperties()
        {
            PopulateSearchViewModelSelectLists();
            PopulateDocumentCategoriesSelectList();
            PopulateMeetingDocumentTypesSelectList();
            PopulateOtherDocumentTypesSelectList();
            SetCurrentGroupOnlyState();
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