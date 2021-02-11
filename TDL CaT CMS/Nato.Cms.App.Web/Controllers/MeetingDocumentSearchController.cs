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
    /// Controller responsible for searching of documents
    /// </summary>
    public class MeetingDocumentSearchController : SearchControllerBase<MeetingDocumentSearchViewModel, MeetingDocumentSearchHitViewModel, Paper>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentSearchController"/> class.
        /// </summary>
        /// <param name="logger">Logger the controller will use.</param>
        /// <param name="unitOfWork">Unit of work controller will use</param>
        public MeetingDocumentSearchController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Gets the name of the main view for searching.
        /// </summary>
        protected override string MainSearchViewName
        {
            get { return "MeetingDocuments"; }
        }

        /// <summary>
        /// Gets the name of the main reults view of a search operation.
        /// </summary>
        protected override string ResultsPartialViewName
        {
            get { return "_MeetingDocumentsPartial"; }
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
            PopulateDocumentTypesSelectList();
        }

        /// <summary>
        /// Converts paper domain model into paper search view model
        /// </summary>
        /// <param name="paper">Paper to convert into a view model.</param>
        /// <returns>View model, constructed from a <see cref="Paper"/>.</returns>
        protected override MeetingDocumentSearchHitViewModel ConvertToSearchHitViewModel(Paper paper)
        {
            return new MeetingDocumentSearchHitViewModel()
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
        /// Builds specification to search for papers in database.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add specification to.</param>
        protected override void AddConcreteSpecificationsToBuilder(SpecificationBuilder<Paper> specificationBuilder)
        {
            if (ViewModel.TypeId != null)
            {
                specificationBuilder.AddAnd(p => p.Type.Id == ViewModel.TypeId);
            }
        }

        /// <summary>
        /// Sort the results provided.
        /// </summary>
        /// <param name="results">Results to sort.</param>
        /// <returns>Sorted results.</returns>
        protected override IEnumerable<Paper> SortResults(IEnumerable<Paper> results)
        {
            return results;
        }

        /// <summary>
        /// Returns properties that should be eager loaded as part of the search
        /// </summary>
        /// <returns>The properties that should be eager loaded.</returns>
        protected override string GetDocumentPropertiesToEagerLoad()
        {
            return "Revisions";
        }

        /// <summary>
        /// Populates the document types select list
        /// </summary>
        private void PopulateDocumentTypesSelectList()
        {
            ViewModel.Types =
                new SelectList(
                    GetRepository<DocumentType>().Get().Where(t => t.GetType() == typeof(PaperDocumentType)),
                    "Id",
                    "Name");
        }
    }
}
