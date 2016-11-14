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
            PositionalEntityService = new PositionalEntityService<RecordReference>(unitOfWork);
        }

        /// <summary>
        /// Gets the service for manipulating the positions of <see cref="RecordReference"/> entities.
        /// </summary>
        public PositionalEntityService<RecordReference> PositionalEntityService { get; private set; }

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
    }
}
