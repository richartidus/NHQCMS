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
    /// Service for working with <see cref="Ac322DocumentEnclosure"/>.
    /// </summary>
    public class Ac322DocumentEnclosureService : PositionalEntityService<Ac322DocumentEnclosure>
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
        /// Initializes a new instance of the <see cref="Ac322DocumentEnclosureService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        /// <param name="documentRevisionService">The document revision service.</param>
        /// <param name="userPerformingAction">The user performing the action.</param>
        public Ac322DocumentEnclosureService(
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
        /// <param name="newAc322DocumentEnclosure">Entity to save.</param>
        public override void Save(Ac322DocumentEnclosure newAc322DocumentEnclosure)
        {
            if (newAc322DocumentEnclosure == null)
            {
                throw new ArgumentNullException(nameof(newAc322DocumentEnclosure));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    base.Save(newAc322DocumentEnclosure);

                    // Resync the current draft revision metadata.
                    var revisionToUpdate = newAc322DocumentEnclosure.Ac322Document.GetUnpublishedRevision();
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
        /// Deletes an <see cref="Ac322DocumentEnclosure"/> from the data store.
        /// </summary>
        /// <param name="ac322DocumentEnclosure">Enclosure to delete.</param>
        public void Delete(Ac322DocumentEnclosure ac322DocumentEnclosure)
        {
            if (ac322DocumentEnclosure == null)
            {
                throw new ArgumentNullException(nameof(ac322DocumentEnclosure));
            }

            using (var transaction = Repository.BeginTransaction())
            {
                try
                {
                    var revisionToUpdate = ac322DocumentEnclosure.Ac322Document.GetUnpublishedRevision();

                    // Update positions that will remain to have the correct position values, then delete the
                    // enclosure.
                    ReduceHigherPositions(ac322DocumentEnclosure);
                    Repository.Delete(ac322DocumentEnclosure.Id);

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
                revision.Document.Group.Id == group.Id);

            return referencableRevisions;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="Ac322DocumentEnclosure"/>.
        /// </summary>
        /// <param name="documentReferencing">The document the enclosure will be attached to.</param>
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <param name="query">Partial Document name to match.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetEnclosableRevisionsSearch(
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
                .Where(revision => documentReferencing.Enclosures.Any(
                    ac322DocumentEnclosure => ac322DocumentEnclosure.AttachedRevision.Id == revision.Id) == false)
                .Take(50);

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
                base.Save(higherEnclosure);
            }
        }
    }
}
