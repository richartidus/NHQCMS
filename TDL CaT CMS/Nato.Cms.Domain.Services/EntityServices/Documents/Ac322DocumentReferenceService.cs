using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Documents
{
    /// <summary>
    /// Service for working with <see cref="Ac322DocumentReference"/>.
    /// </summary>
    public class Ac322DocumentReferenceService : BaseDbEntityService<Ac322DocumentReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentReferenceService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public Ac322DocumentReferenceService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            PositionalEntityService = new PositionalEntityService<Ac322DocumentReference>(unitOfWork);
        }

        /// <summary>
        /// Gets the service for manipulating the positions of <see cref="Ac322DocumentReference"/> entities.
        /// </summary>
        public PositionalEntityService<Ac322DocumentReference> PositionalEntityService { get; private set; }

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
        /// <param name="group">Group to filter by.</param>
        /// <param name="documentType">Document type to filter by.</param>
        /// <returns>List of <see cref="Revision"/> matching criteria.</returns>
        public IEnumerable<Revision> GetReferenceableRevisions(Group group, DocumentType documentType)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group));
            }

            if (documentType == null)
            {
                throw new ArgumentNullException(nameof(documentType));
            }

            var meetingsToFilterBy = new List<Meeting>();
            meetingsToFilterBy.Add(group.CurrentMeeting);
            if (group.CurrentMeeting.PreviousMeeting != null)
            {
                meetingsToFilterBy.Add(group.CurrentMeeting.PreviousMeeting);

                if (group.CurrentMeeting.PreviousMeeting.PreviousMeeting != null)
                {
                    meetingsToFilterBy.Add(group.CurrentMeeting.PreviousMeeting.PreviousMeeting);
                }
            }

            // @todo: Disable 2 previous meeting filtering for now, remove this line below once go-live.
            meetingsToFilterBy = group.Meetings.ToList();

            var filteredRevisions = new List<Revision>();
            foreach (var meetingToFilterBy in meetingsToFilterBy)
            {
                filteredRevisions.AddRange(UnitOfWork.GetRepository<Revision>().Get(revision =>
                    revision.Meeting.Id == meetingToFilterBy.Id
                    && revision.Status == RevisionStatus.Approved
                    && revision.Document.Type.Id == documentType.Id));
            }

            return filteredRevisions;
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
