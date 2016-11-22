using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Documents
{
    /// <summary>
    /// Service for working with <see cref="Ac322DocumentEnclosure"/>.
    /// </summary>
    public class Ac322DocumentEnclosureService : PositionalEntityService<Ac322DocumentEnclosure>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentEnclosureService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public Ac322DocumentEnclosureService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="Ac322DocumentEnclosure"/> from the data store.
        /// </summary>
        /// <param name="ac322DocumentEnclosure">Enclosure to delete.</param>
        public void Delete(Ac322DocumentEnclosure ac322DocumentEnclosure)
        {
            if (ac322DocumentEnclosure == null)
            {
                throw new ArgumentNullException(nameof(ac322DocumentEnclosure));
            }

            using (var transaction = UnitOfWork.GetRepository<Ac322DocumentEnclosure>().BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the
                    // enclosure.
                    ReduceHigherPositions(ac322DocumentEnclosure);
                    UnitOfWork.GetRepository<Ac322DocumentEnclosure>().Delete(ac322DocumentEnclosure.Id);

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
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Ac322DocumentEnclosure"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the enclosure will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetEnclosableRevisions(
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

            // Filter out revisions already enclosed.
            referencableRevisions = referencableRevisions.Where(revision => documentReferencing.Enclosures.Any(
                ac322DocumentEnclosure => ac322DocumentEnclosure.AttachedRevision.Id == revision.Id) == false);

            // Filter to only the selected group.
            referencableRevisions = referencableRevisions.Where(revision =>
                revision.Document.SubmittedTo().Id == group.Id);

            return referencableRevisions;
        }

        /// <summary>
        /// Updates the position of remaining <see cref="Ac322DocumentEnclosure"/> entities after one is deleted.
        /// </summary>
        /// <param name="enclosureBeingRemoved">The enclosure being deleted.</param>
        private void ReduceHigherPositions(Ac322DocumentEnclosure enclosureBeingRemoved)
        {
            // Get all enclosures in the same document which have a higher position than the one passed in.
            var higherEnclosures = enclosureBeingRemoved.Ac322Document.Enclosures.Where(ac322DocumentEnclosure =>
                ac322DocumentEnclosure.Position > enclosureBeingRemoved.Position);

            // Reduce the position of each higher enclosure by one and save.
            foreach (var higherEnclosure in higherEnclosures)
            {
                higherEnclosure.Position--;
                Save(higherEnclosure);
            }
        }
    }
}
