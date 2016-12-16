using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Service for working with <see cref="RecordReference"/>.
    /// </summary>
    public class RecordReferenceService : PositionalEntityService<RecordReference>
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

            var filteredRevisions = new List<Revision>();

            if (documentType.RequiresMeeting)
            {
                // @todo: Disable 2 previous meeting filtering for now, replace 'in' with commented block below once go-live.
                foreach (var meetingToFilterBy in group.Meetings.ToList() /*GetMeetingsToFilterBy(group)*/)
                {
                    filteredRevisions.AddRange(UnitOfWork.GetRepository<Revision>().Get(revision =>
                        revision.Meeting.Id == meetingToFilterBy.Id
                        && revision.Status == RevisionStatus.Approved
                        && revision.Document.Type.Id == documentType.Id));
                }
            }
            else
            {
                filteredRevisions.AddRange(UnitOfWork.GetRepository<Revision>().Get(revision =>
                    revision.Document.Group.Id == group.Id
                    && revision.Status == RevisionStatus.Approved
                    && revision.Document.Type.Id == documentType.Id));
            }

            return filteredRevisions;
        }

        /// <summary>
        /// Gets <see cref="Meeting"/>s to filter <see cref="Revision"/>s by for a <see cref="Group"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> to filter for.</param>
        /// <returns>List of <see cref="Meeting"/> to get revisions from.</returns>
        private IEnumerable<Meeting> GetMeetingsToFilterReferencesBy(Group group)
        {
            var meetingsToFilterBy = new List<Meeting>();
            var latestMeeting = group.GetLatestOpenOrClosedMeeting();

            if (latestMeeting != null)
            {
                meetingsToFilterBy.Add(group.CurrentMeeting);
                if (group.CurrentMeeting.PreviousMeeting != null)
                {
                    meetingsToFilterBy.Add(group.CurrentMeeting.PreviousMeeting);

                    if (group.CurrentMeeting.PreviousMeeting.PreviousMeeting != null)
                    {
                        meetingsToFilterBy.Add(group.CurrentMeeting.PreviousMeeting.PreviousMeeting);
                    }
                }
            }

            return meetingsToFilterBy;
        }
    }
}
