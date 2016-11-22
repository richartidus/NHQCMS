using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Documents
{
    /// <summary>
    /// Service for working with <see cref="Ac322DocumentAnnex"/>.
    /// </summary>
    public class Ac322DocumentAnnexService : PositionalEntityService<Ac322DocumentAnnex>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAnnexService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public Ac322DocumentAnnexService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="Ac322DocumentAnnex"/> from the data store.
        /// </summary>
        /// <param name="ac322DocumentAnnex">Annex to delete.</param>
        public void Delete(Ac322DocumentAnnex ac322DocumentAnnex)
        {
            if (ac322DocumentAnnex == null)
            {
                throw new ArgumentNullException(nameof(ac322DocumentAnnex));
            }

            using (var transaction = UnitOfWork.GetRepository<Ac322DocumentAnnex>().BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the annex.
                    ReduceHigherPositions(ac322DocumentAnnex);
                    UnitOfWork.GetRepository<Ac322DocumentAnnex>().Delete(ac322DocumentAnnex.Id);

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
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Ac322DocumentAnnex"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the annex will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetAnnexableRevisions(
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

            // Filter out revisions already annexed.
            referencableRevisions = referencableRevisions.Where(revision => documentReferencing.Annexes.Any(
                ac322DocumentAnnex => ac322DocumentAnnex.AttachedRevision.Id == revision.Id) == false);

            // Filter to only the selected group.
            referencableRevisions = referencableRevisions.Where(revision =>
                revision.Document.SubmittedTo().Id == group.Id);

            return referencableRevisions;
        }

        /// <summary>
        /// Updates the position of remaining <see cref="Ac322DocumentAnnex"/> entities after one is deleted.
        /// </summary>
        /// <param name="annexBeingRemoved">The annex being deleted.</param>
        private void ReduceHigherPositions(Ac322DocumentAnnex annexBeingRemoved)
        {
            // Get all annexes in the same document which have a higher position than the one passed in.
            var higherAnnexes = annexBeingRemoved.Ac322Document.Annexes.Where(ac322DocumentAnnex =>
                ac322DocumentAnnex.Position > annexBeingRemoved.Position);

            // Reduce the position of each higher annex by one and save.
            foreach (var higherAnnex in higherAnnexes)
            {
                higherAnnex.Position--;
                Save(higherAnnex);
            }
        }
    }
}
