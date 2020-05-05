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
    /// Service for working with <see cref="Nhqc3sDocumentAnnex"/>.
    /// </summary>
    public class Nhqc3sDocumentAnnexService : PositionalEntityService<Nhqc3sDocumentAnnex>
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
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentAnnexService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="documentRevisionService">The document revision service.</param>
        /// <param name="userPerformingAction">The user performing the action.</param>
        public Nhqc3sDocumentAnnexService(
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
        /// <param name="newNhqc3sDocumentAnnex">Entity to save.</param>
        public override void Save(Nhqc3sDocumentAnnex newNhqc3sDocumentAnnex)
        {
            if (newNhqc3sDocumentAnnex == null)
            {
                throw new ArgumentNullException(nameof(newNhqc3sDocumentAnnex));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    base.Save(newNhqc3sDocumentAnnex);

                    // Resync the current draft revision metadata.
                    var revisionToUpdate = newNhqc3sDocumentAnnex.Nhqc3sDocument.GetUnpublishedRevision();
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
        /// Deletes an <see cref="Nhqc3sDocumentAnnex"/> from the data store.
        /// </summary>
        /// <param name="nhqc3sDocumentAnnex">Annex to delete.</param>
        public void Delete(Nhqc3sDocumentAnnex nhqc3sDocumentAnnex)
        {
            if (nhqc3sDocumentAnnex == null)
            {
                throw new ArgumentNullException(nameof(nhqc3sDocumentAnnex));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    var revisionToUpdate = nhqc3sDocumentAnnex.Nhqc3sDocument.GetUnpublishedRevision();

                    // Update positions that will remain to have the correct position values, then delete the annex.
                    ReduceHigherPositions(nhqc3sDocumentAnnex);
                    Repository.Delete(nhqc3sDocumentAnnex.Id);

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
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Nhqc3sDocumentAnnex"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the annex will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetAnnexableRevisions(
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

            // Filter out revisions already annexed.
            referencableRevisions = referencableRevisions.Where(revision => documentReferencing.Annexes.Any(
                nhqc3sDocumentAnnex => nhqc3sDocumentAnnex.AttachedRevision.Id == revision.Id) == false);

            // Filter to only the selected group.
            referencableRevisions = referencableRevisions.Where(revision =>
                revision.Document.Group.Id == group.Id);

            return referencableRevisions;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Nhqc3sDocumentAnnex"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the annex will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetAnnexableRevisionsSearch(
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
                .Where(revision => documentReferencing.Annexes.Any(
                    nhqc3sDocumentAnnex => nhqc3sDocumentAnnex.AttachedRevision.Id == revision.Id) == false)
                .Take(50);

            return referencableRevisions;
        }

        /// <summary>
        /// Updates the position of remaining <see cref="Nhqc3sDocumentAnnex"/> entities after one is deleted.
        /// </summary>
        /// <param name="annexBeingRemoved">The annex being deleted.</param>
        private void ReduceHigherPositions(Nhqc3sDocumentAnnex annexBeingRemoved)
        {
            // Get all annexes in the same document which have a higher position than the one passed in.
            var higherAnnexes = annexBeingRemoved.Nhqc3sDocument.Annexes.Where(nhqc3sDocumentAnnex =>
                nhqc3sDocumentAnnex.Position > annexBeingRemoved.Position);

            // Reduce the position of each higher annex by one and save.
            foreach (var higherAnnex in higherAnnexes)
            {
                higherAnnex.Position--;
                base.Save(higherAnnex);
            }
        }
    }
}
