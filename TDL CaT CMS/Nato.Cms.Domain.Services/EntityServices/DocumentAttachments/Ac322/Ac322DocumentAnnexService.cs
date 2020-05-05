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
    /// Service for working with <see cref="Ac322DocumentAnnex"/>.
    /// </summary>
    public class Ac322DocumentAnnexService : PositionalEntityService<Ac322DocumentAnnex>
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
        /// Initializes a new instance of the <see cref="Ac322DocumentAnnexService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="documentRevisionService">The document revision service.</param>
        /// <param name="userPerformingAction">The user performing the action.</param>
        public Ac322DocumentAnnexService(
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
        /// <param name="newAc322DocumentAnnex">Entity to save.</param>
        public override void Save(Ac322DocumentAnnex newAc322DocumentAnnex)
        {
            if (newAc322DocumentAnnex == null)
            {
                throw new ArgumentNullException(nameof(newAc322DocumentAnnex));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    base.Save(newAc322DocumentAnnex);

                    // Resync the current draft revision metadata.
                    var revisionToUpdate = newAc322DocumentAnnex.Ac322Document.GetUnpublishedRevision();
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
        /// Deletes an <see cref="Ac322DocumentAnnex"/> from the data store.
        /// </summary>
        /// <param name="ac322DocumentAnnex">Annex to delete.</param>
        public void Delete(Ac322DocumentAnnex ac322DocumentAnnex)
        {
            if (ac322DocumentAnnex == null)
            {
                throw new ArgumentNullException(nameof(ac322DocumentAnnex));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    var revisionToUpdate = ac322DocumentAnnex.Ac322Document.GetUnpublishedRevision();

                    // Update positions that will remain to have the correct position values, then delete the annex.
                    ReduceHigherPositions(ac322DocumentAnnex);
                    Repository.Delete(ac322DocumentAnnex.Id);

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
                revision.Document.Group.Id == group.Id);

            return referencableRevisions;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Ac322DocumentAnnex"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the annex will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetAnnexableRevisionsSearch(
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
                .Where(revision => documentReferencing.Annexes.Any(
                    ac322DocumentAnnex => ac322DocumentAnnex.AttachedRevision.Id == revision.Id) == false)
                .Take(50);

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
                base.Save(higherAnnex);
            }
        }
    }
}
