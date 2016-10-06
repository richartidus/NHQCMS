using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Service for working with <see cref="RecordReference"/>.
    /// </summary>
    public class RecordReferenceService : BaseDbEntityService<RecordReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferenceService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordReferenceService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="RecordReference"/> from the data store.
        /// </summary>
        /// <param name="recordReference">Reference to delete.</param>
        public void Delete(RecordReference recordReference)
        {
            if (recordReference == null)
            {
                throw new ArgumentNullException(nameof(recordReference));
            }

            using (var transaction = UnitOfWork.GetRepository<RecordReference>().BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the
                    // reference.
                    ReduceHigherPositions(recordReference);
                    UnitOfWork.GetRepository<RecordReference>().Delete(recordReference.Id);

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
        /// Swaps the <see cref="BaseReference.Position"/> values of two <see cref="RecordReference"/> entities.
        /// </summary>
        /// <param name="referenceA">First <see cref="RecordReference"/> to swap.</param>
        /// <param name="referenceB">Second <see cref="RecordReference"/> to swap.</param>
        public void SwapPositions(RecordReference referenceA, RecordReference referenceB)
        {
            if (referenceA == null)
            {
                throw new ArgumentNullException(nameof(referenceA));
            }

            if (referenceB == null)
            {
                throw new ArgumentNullException(nameof(referenceB));
            }

            // Ensure references are part of the same agenda item.
            if (referenceA.RecordAgendaItem.Id != referenceB.RecordAgendaItem.Id)
            {
                throw new DifferentAgendaItemException<BaseReference>(referenceA, referenceB);
            }

            // Store the reference A position since it will be overwritten with the position of reference B.
            var initialPositionA = referenceA.Position;

            // Swap the positions.
            referenceA.Position = referenceB.Position;
            referenceB.Position = initialPositionA;

            // Save the changes to the data store.
            Save(referenceA);
            Save(referenceB);
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="RecordReference"/>.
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

            var filteredRevisions = new List<Revision>();
            foreach (var meetingToFilterBy in meetingsToFilterBy)
            {
                filteredRevisions.AddRange(UnitOfWork.GetRepository<Revision>().Get(revision =>
                    revision.Meeting.Id == meetingToFilterBy.Id
                    && revision.Document.Type.Id == documentType.Id));
            }

            return filteredRevisions;
        }

        /// <summary>
        /// Updates the position of remaining <see cref="RecordReference"/> entities after one is deleted.
        /// </summary>
        /// <param name="referenceBeingRemoved">The reference being deleted.</param>
        private void ReduceHigherPositions(RecordReference referenceBeingRemoved)
        {
            // Get all record references in the same agenda item which have a higher position than the one passed in.
            var higherReferences = referenceBeingRemoved.RecordAgendaItem.ReportReferences.Where(recordReference =>
                recordReference.Position > referenceBeingRemoved.Position);

            // Reduce the position of each higher reference by one and save.
            foreach (var higherReference in higherReferences)
            {
                higherReference.Position--;
                Save(higherReference);
            }
        }
    }
}
