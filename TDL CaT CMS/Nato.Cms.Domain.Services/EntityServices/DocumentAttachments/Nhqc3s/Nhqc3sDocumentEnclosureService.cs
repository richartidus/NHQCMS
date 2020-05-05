using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.DocumentAttachments.Nhqc3s
{
    /// <summary>
    /// Service for working with <see cref="Nhqc3sDocumentEnclosure"/>.
    /// </summary>
    public class Nhqc3sDocumentEnclosureService : PositionalEntityService<Nhqc3sDocumentEnclosure>
    {
        /// <summary>
        /// The document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// The user performing the action.
        /// </summary>
        private readonly User _userPerformingAction;

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentEnclosureService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="documentRevisionService">The document revision service.</param>
        /// <param name="userPerformingAction">The user performing the action.</param>
        public Nhqc3sDocumentEnclosureService(
            UnitOfWork unitOfWork,
            IDocumentRevisionService documentRevisionService,
            User userPerformingAction)
            : base(unitOfWork)
        {
            _documentRevisionService = documentRevisionService;
            _userPerformingAction = userPerformingAction;
        }

        /// <summary>
        /// Saves change to a new or modified entity.
        /// </summary>
        /// <param name="newNhqc3sDocumentEnclosure">Entity to save.</param>
        public override void Save(Nhqc3sDocumentEnclosure newNhqc3sDocumentEnclosure)
        {
            if (newNhqc3sDocumentEnclosure == null)
            {
                throw new ArgumentNullException(nameof(newNhqc3sDocumentEnclosure));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    base.Save(newNhqc3sDocumentEnclosure);

                    // Resync the current draft revision metadata.
                    var revisionToUpdate = newNhqc3sDocumentEnclosure.Nhqc3sDocument.GetUnpublishedRevision();
                    _documentRevisionService.DraftResyncMetadata(revisionToUpdate, _userPerformingAction);

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Deletes an <see cref="Nhqc3sDocumentEnclosure"/> from the data store.
        /// </summary>
        /// <param name="nhqc3sDocumentEnclosure">Enclosure to delete.</param>
        public void Delete(Nhqc3sDocumentEnclosure nhqc3sDocumentEnclosure)
        {
            if (nhqc3sDocumentEnclosure == null)
            {
                throw new ArgumentNullException(nameof(nhqc3sDocumentEnclosure));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    var revisionToUpdate = nhqc3sDocumentEnclosure.Nhqc3sDocument.GetUnpublishedRevision();

                    // Update positions that will remain to have the correct position values, then delete the
                    // enclosure.
                    ReduceHigherPositions(nhqc3sDocumentEnclosure);
                    Repository.Delete(nhqc3sDocumentEnclosure.Id);

                    // Resync the current draft revision metadata.
                    _documentRevisionService.DraftResyncMetadata(revisionToUpdate, _userPerformingAction);

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Nhqc3sDocumentEnclosure"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the enclosure will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetEnclosableRevisions(
            Nhqc3sDocument documentReferencing,
            Group group,
            DocumentType documentType)
        {
            if (documentReferencing == null)
            {
                throw new ArgumentNullException(nameof(documentReferencing));
            }

            if (group == null)
            {
                throw new ArgumentNullException(nameof(group));
            }

            if (documentType == null)
            {
                throw new ArgumentNullException(nameof(documentType));
            }

            // Get approved revisions matching document type.
            var referencableRevisions = UnitOfWork.GetRepository<Revision>().Get(revision =>
                revision.Status == RevisionStatus.Approved
                && revision.Document.Type.Id == documentType.Id);

            // Filter out revisions already enclosed.
            referencableRevisions = referencableRevisions.Where(revision => documentReferencing.Enclosures.Any(
                nhqc3sDocumentEnclosure => nhqc3sDocumentEnclosure.AttachedRevision.Id == revision.Id) == false);

            // Filter to only the selected group.
            referencableRevisions = referencableRevisions.Where(revision =>
                revision.Document.Group.Id == group.Id);

            return referencableRevisions;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Nhqc3sDocumentEnclosure"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the enclosure will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <param name="query">Partial Document name to match.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetEnclosableRevisionsSearch(
            Nhqc3sDocument documentReferencing,
            Group group,
            DocumentType documentType,
            string query)
        {
            if (documentReferencing == null)
            {
                throw new ArgumentNullException(nameof(documentReferencing));
            }

            if (group == null)
            {
                throw new ArgumentNullException(nameof(group));
            }

            if (documentType == null)
            {
                throw new ArgumentNullException(nameof(documentType));
            }

            // Get approved revisions matching document type.
            var referencableRevisions = UnitOfWork.GetRepository<Revision>().Get(revision =>
                revision.Status == RevisionStatus.Approved
                && revision.Document.Type.Id == documentType.Id
                && revision.Document.Group.Id == group.Id
                && revision.Document.Title.Contains(query))
                .Where(revision => documentReferencing.Enclosures.Any(
                    nhqc3sDocumentEnclosure => nhqc3sDocumentEnclosure.AttachedRevision.Id == revision.Id) == false)
                .Take(50);

            return referencableRevisions;
        }

        /// <summary>
        /// Updates the position of remaining <see cref="Nhqc3sDocumentEnclosure"/> entities after one is deleted.
        /// </summary>
        /// <param name="enclosureBeingRemoved">The enclosure being deleted.</param>
        private void ReduceHigherPositions(Nhqc3sDocumentEnclosure enclosureBeingRemoved)
        {
            // Get all enclosures in the same document which have a higher position than the one passed in.
            var higherEnclosures = enclosureBeingRemoved.Nhqc3sDocument.Enclosures.Where(nhqc3sDocumentEnclosure =>
                nhqc3sDocumentEnclosure.Position > enclosureBeingRemoved.Position);

            // Reduce the position of each higher enclosure by one and save.
            foreach (var higherEnclosure in higherEnclosures)
            {
                higherEnclosure.Position--;
                base.Save(higherEnclosure);
            }
        }
    }
}
