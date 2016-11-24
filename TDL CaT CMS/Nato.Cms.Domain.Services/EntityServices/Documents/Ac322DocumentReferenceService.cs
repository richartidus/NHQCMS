using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Documents
{
    /// <summary>
    /// Service for working with <see cref="Ac322DocumentReference"/>.
    /// </summary>
    public class Ac322DocumentReferenceService : PositionalEntityService<Ac322DocumentReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReferenceService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public Ac322DocumentReferenceService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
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

            using (var transaction = UnitOfWork.GetRepository<Ac322DocumentReference>().BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the
                    // reference.
                    ReduceHigherPositions(ac322DocumentReference);
                    UnitOfWork.GetRepository<Ac322DocumentReference>().Delete(ac322DocumentReference.Id);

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
                revision.Document.SubmittedTo().Id == group.Id);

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
                Save(higherReference);
            }
        }
    }
}
