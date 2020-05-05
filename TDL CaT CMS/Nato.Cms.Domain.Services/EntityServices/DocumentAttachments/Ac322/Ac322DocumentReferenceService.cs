using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices.DocumentAttachments.Ac322
{
    /// <summary>
    /// Service for working with <see cref="Ac322DocumentReference"/>.
    /// </summary>
    public class Ac322DocumentReferenceService : PositionalEntityService<Ac322DocumentReference>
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
        /// Initializes a new instance of the <see cref="Ac322DocumentReferenceService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="documentRevisionService">The document revision service.</param>
        /// <param name="userPerformingAction">The user performing the action.</param>
        public Ac322DocumentReferenceService(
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
        /// <param name="newAc322DocumentReference">Entity to save.</param>
        public override void Save(Ac322DocumentReference newAc322DocumentReference)
        {
            if (newAc322DocumentReference == null)
            {
                throw new ArgumentNullException(nameof(newAc322DocumentReference));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    base.Save(newAc322DocumentReference);

                    // Resync the current draft revision metadata.
                    var revisionToUpdate = newAc322DocumentReference.Ac322Document.GetUnpublishedRevision();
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
        /// Deletes an <see cref="Ac322DocumentReference"/> from the data store.
        /// </summary>
        /// <param name="ac322DocumentReference">Reference to delete.</param>
        public void Delete(Ac322DocumentReference ac322DocumentReference)
        {
            if (ac322DocumentReference == null)
            {
                throw new ArgumentNullException(nameof(ac322DocumentReference));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    var revisionToUpdate = ac322DocumentReference.Ac322Document.GetUnpublishedRevision();

                    // Update positions that will remain to have the correct position values, then delete the
                    // reference.
                    ReduceHigherPositions(ac322DocumentReference);
                    Repository.Delete(ac322DocumentReference.Id);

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
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Ac322DocumentReference"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the reference will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetReferenceableRevisions(
            Ac322Document documentReferencing,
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
                ac322DocumentReference => ac322DocumentReference.AttachedRevision.Id == revision.Id) == false);

            // Filter to only the selected group.
            referencableRevisions = referencableRevisions.Where(revision =>
                revision.Document.Group.Id == group.Id);

            return referencableRevisions;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Ac322DocumentReference"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the reference will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <param name="query">Partial Document name to match.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetReferenceableRevisionsSearch(
            Ac322Document documentReferencing,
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
                    ac322DocumentReference => ac322DocumentReference.AttachedRevision.Id == revision.Id) == false)
                .Take(50);

            return referencableRevisions;
        }

        /// <summary>
        /// Updates the position of remaining <see cref="Ac322DocumentReference"/> entities after one is deleted.
        /// </summary>
        /// <param name="referenceBeingRemoved">The reference being deleted.</param>
        private void ReduceHigherPositions(Ac322DocumentReference referenceBeingRemoved)
        {
            // Get all references in the same document which have a higher position than the one passed in.
            var higherReferences = referenceBeingRemoved.Ac322Document.References.Where(ac322DocumentReference =>
                ac322DocumentReference.Position > referenceBeingRemoved.Position);

            // Reduce the position of each higher reference by one and save.
            foreach (var higherReference in higherReferences)
            {
                higherReference.Position--;
                base.Save(higherReference);
            }
        }
    }
}
