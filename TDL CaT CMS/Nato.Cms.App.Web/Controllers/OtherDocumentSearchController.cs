using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for search for other documents - Ims Documents and General Documents.
    /// </summary>
    public class OtherDocumentSearchController : SearchControllerBase<DocumentSearchViewModel, DocumentSearchHitViewModel, Document>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OtherDocumentSearchController"/> class.
        /// </summary>
        /// <param name="logger">Logger for interaction with the database.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public OtherDocumentSearchController(ILogger logger, UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Gets the name of the main view of the searching.
        /// </summary>
        protected override string MainSearchViewName
        {
            get
            {
                return "OtherDocuments";
            }
        }

        /// <summary>
        /// Gets the name of the main view of the searching.
        /// </summary>
        protected override string ResultsParialViewName
        {
            get
            {
                return "_OtherDocumentsPartial";
            }
        }

        /// <summary>
        /// Builds specification to search for documents in database.
        /// </summary>
        /// <param name="specificationBuilder">The builder to add specification to.</param>
        protected override void AddConcreteSpecificationsToBuilder(SpecificationBuilder<Document> specificationBuilder)
        {
            var generalDocumentType = GetRepository<GeneralDocumentType>().GetGeneralDocumentType();
            var imsDocumentType = GetRepository<ImsDocumentType>().GetImsmDocumentType();
            if (ViewModel.TypeId != null)
            {
                specificationBuilder.AddAnd(p => p.Type.Id == ViewModel.TypeId);
            }
            else
            {
                specificationBuilder.AddAnd(p => p is ImsDocument || (p.Group.Id == ViewModel.GroupId && p is GeneralDocument));
            }
        }

        /// <summary>
        /// Converts the document model into a document search view model.
        /// </summary>
        /// <param name="document">Document to convert into a view model.</param>
        /// <returns>View model, constructed from a <see cref="Paper"/>.</returns>
        protected override DocumentSearchHitViewModel ConvertToSearchHitViewModel(Document document)
        {
            return new DocumentSearchHitViewModel()
            {
                Id = document.Id,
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
            PopulateDocumentTypesSelectList();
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
        /// Set the <see cref="Group"/> being used in the query.
        /// </summary>
        /// <param name="viewModel">View model that has been sent as a query.</param>
        protected override void SetGroup(DocumentSearchViewModel viewModel)
        {
            if (viewModel.TypeId.HasValue)
            {
                var requestedDocumentType = GetRepository<DocumentType>().Get(viewModel.TypeId.Value);
                if (requestedDocumentType.GetType() != typeof(ImsDocumentType))
                {
                    Group = GetRepository<Group>().Get(viewModel.GroupId);
                }
            }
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
    }
}