using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.EntityServices.DocumentAttachments.Nhqc3s
{
    /// <summary>
    /// Service for working with <see cref="Nhqc3sDocumentReference"/>.
    /// </summary>
    public class Nhqc3sDocumentReferenceService : PositionalEntityService<Nhqc3sDocumentReference>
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
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentReferenceService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="documentRevisionService">The document revision service.</param>
        /// <param name="userPerformingAction">The user performing the action.</param>
        public Nhqc3sDocumentReferenceService(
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
        /// <param name="newNhqc3sDocumentReference">Entity to save.</param>
        public override void Save(Nhqc3sDocumentReference newNhqc3sDocumentReference)
        {
            if (newNhqc3sDocumentReference == null)
            {
                throw new ArgumentNullException(nameof(newNhqc3sDocumentReference));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    base.Save(newNhqc3sDocumentReference);

                    // Resync the current draft revision metadata.
                    var revisionToUpdate = newNhqc3sDocumentReference.Nhqc3sDocument.GetUnpublishedRevision();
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
        /// Deletes an <see cref="Nhqc3sDocumentReference"/> from the data store.
        /// </summary>
        /// <param name="nhqc3sDocumentReference">Reference to delete.</param>
        public void Delete(Nhqc3sDocumentReference nhqc3sDocumentReference)
        {
            if (nhqc3sDocumentReference == null)
            {
                throw new ArgumentNullException(nameof(nhqc3sDocumentReference));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    var revisionToUpdate = nhqc3sDocumentReference.Nhqc3sDocument.GetUnpublishedRevision();

                    // Update positions that will remain to have the correct position values, then delete the
                    // reference.
                    ReduceHigherPositions(nhqc3sDocumentReference);
                    Repository.Delete(nhqc3sDocumentReference.Id);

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
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Nhqc3sDocumentReference"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the reference will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetReferenceableRevisions(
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

            // Filter out revisions already referenced.
            referencableRevisions = referencableRevisions.Where(revision => documentReferencing.References.Any(
                nhqc3sDocumentReference => nhqc3sDocumentReference.AttachedRevision.Id == revision.Id) == false);

            // Filter to only the selected group.
            referencableRevisions = referencableRevisions.Where(revision =>
                revision.Document.Group.Id == group.Id);

            return referencableRevisions;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Nhqc3sDocumentReference"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the reference will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <param name="query">Partial Document name to match.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetReferenceableRevisionsSearch(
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
                .Where(revision => documentReferencing.References.Any(
                    nhqc3sDocumentReference => nhqc3sDocumentReference.AttachedRevision.Id == revision.Id) == false)
                .Take(50);

            return referencableRevisions;
        }

        /// <summary>
        /// Updates the position of remaining <see cref="Nhqc3sDocumentReference"/> entities after one is deleted.
        /// </summary>
        /// <param name="referenceBeingRemoved">The reference being deleted.</param>
        private void ReduceHigherPositions(Nhqc3sDocumentReference referenceBeingRemoved)
        {
            // Get all references in the same document which have a higher position than the one passed in.
            var higherReferences = referenceBeingRemoved.Nhqc3sDocument.References.Where(nhqc3sDocumentReference =>
                nhqc3sDocumentReference.Position > referenceBeingRemoved.Position);

            // Reduce the position of each higher reference by one and save.
            foreach (var higherReference in higherReferences)
            {
                higherReference.Position--;
                base.Save(higherReference);
            }
        }
    }
}
