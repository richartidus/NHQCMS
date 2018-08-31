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
    /// Controller for search for documents under comment periods or silence procedures.
    /// </summary>
    public class DocumentsUnderCommentPeriodSearchController : SearchControllerBase<DocumentSearchViewModel, DocumentSearchHitViewModel, ImsDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentsUnderCommentPeriodSearchController"/> class.
        /// </summary>
        /// <param name="logger">The logger to pass to the base controller.</param>
        /// <param name="unitOfWork">The unit of work to pass to the base controller.</param>
        public DocumentsUnderCommentPeriodSearchController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base (logger, unitOfWork)
        {
        }

        /// <summary>
        /// Gets the name of the main view of the searching.
        /// </summary>
        protected override string MainSearchViewName => "DocumentsUnderCommentOrSilence";

        /// <summary>
        /// Gets the name of the results view.
        /// </summary>
        protected override string ResultsPartialViewName => "_DocumentsUnderCommentOrSilencePartial";

        /// <summary>
        /// Method for building a specification to search for the documents.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add the specifications to.</param>
        protected override void AddConcreteSpecificationsToBuilder(SpecificationBuilder<ImsDocument> specificationBuilder)
        {
            specificationBuilder.AddAnd(document => (document.ActionType == ImsDocumentActionType.CommentPeriod
            || document.ActionType == ImsDocumentActionType.UnderSilence) && document.EndOfCommentOrSilence >= DateTime.UtcNow);
        }

        /// <summary>
        /// Method for converting the document model into a document search view model.
        /// </summary>
        /// <param name="document">The document to convert into a view model.</param>
        /// <returns>A view model constructed from a <see cref="ImsDocument"/>.</returns>
        protected override DocumentSearchHitViewModel ConvertToSearchHitViewModel(ImsDocument document)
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
                Classification = document.GetLatestPublishedRevision().Classification.Name,
                MeetingNumber = document.GetLatestPublishedRevision().Meeting.Number,
                MeetingSubmittedAtId = document.GetLatestPublishedRevision().Meeting.Id,
                ActionType = document.ActionType,
                EndOfCommentPeriodOrSilenceProcedure = document.EndOfCommentOrSilence
            };
        }

        /// <summary>
        /// Method for returning properties that should be eager lodaded as part of the search.
        /// </summary>
        /// <returns>The properties that should be eager loaded.</returns>
        protected override string GetDocumentPropertiesToEagerLoad()
        {
            return "Revisions";
        }

        /// <summary>
        /// Method for checking the group permissions of a user.
        /// </summary>
        /// <param name="groupId">The Id of the group to perform the permission check on.</param>
        protected override void PermissionCheck(int groupId)
        {
            var group = GetRepository<Group>().Get(groupId);
            RequireCurrentUserHasGroupPermission(group, Permission.DocumentsSearch);
        }

        /// <summary>
        /// Method for populating the view model with concrete specifications.
        /// </summary>
        protected override void PopulateConcreteViewModelSpecificProperties()
        {
            PopulateDocumentTypesSelectList();
        }

        /// <summary>
        /// Method for sorting the results of a query.
        /// </summary>
        /// <param name="results">The results to sort.</param>
        /// <returns>Sorted results.</returns>
        protected override IEnumerable<ImsDocument> SortResults(IEnumerable<ImsDocument> results)
        {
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
                    type.GetType() == typeof(ImsDocumentType));

            ViewModel.Types = new SelectList(documentTypes, "Id", "Name");
        }
    }
}