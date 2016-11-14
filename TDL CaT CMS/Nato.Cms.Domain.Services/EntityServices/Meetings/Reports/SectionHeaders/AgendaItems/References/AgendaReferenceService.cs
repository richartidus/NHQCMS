using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Service for working with <see cref="AgendaReference"/>.
    /// </summary>
    public class AgendaReferenceService : BaseDbEntityService<AgendaReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaReferenceService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public AgendaReferenceService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            PositionalEntityService = new PositionalEntityService<AgendaReference>(unitOfWork);
        }

        /// <summary>
        /// Gets the service for manipulating the positions of <see cref="AgendaReference"/> entities.
        /// </summary>
        public PositionalEntityService<AgendaReference> PositionalEntityService { get; private set; }

        /// <summary>
        /// Deletes an <see cref="AgendaReference"/> from the data store.
        /// </summary>
        /// <param name="agendaReference">Reference to delete.</param>
        public void Delete(AgendaReference agendaReference)
        {
            if (agendaReference == null)
            {
                throw new ArgumentNullException(nameof(agendaReference));
            }

            using (var transaction = UnitOfWork.GetRepository<AgendaReference>().BeginTransaction())
            {
                try
                {
                    // Update positions that will remain to have the correct position values, then delete the
                    // reference.
                    ReduceHigherPositions(agendaReference);
                    UnitOfWork.GetRepository<AgendaReference>().Delete(agendaReference.Id);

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
        /// Gets a list of <see cref="Revision"/> that can be added to a <see cref="AgendaReference"/>.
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
        /// Updates the position of remaining <see cref="AgendaReference"/> entities after one is deleted.
        /// </summary>
        /// <param name="referenceBeingRemoved">The reference being deleted.</param>
        private void ReduceHigherPositions(AgendaReference referenceBeingRemoved)
        {
            // Get all agenda references in the same agenda item which have a higher position than the one passed in.
            var higherReferences = referenceBeingRemoved.AgendaAgendaItem.References.Where(agendaReference =>
                agendaReference.Position > referenceBeingRemoved.Position);

            // Reduce the position of each higher reference by one and save.
            foreach (var higherReference in higherReferences)
            {
                higherReference.Position--;
                Save(higherReference);
            }
        }
    }
}
