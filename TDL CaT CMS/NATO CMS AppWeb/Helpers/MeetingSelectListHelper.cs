using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Responsible for ensuring drop down selections don't list planned meetings.
    /// </summary>
    public class MeetingSelectListHelper
    {
        /// <summary>
        /// Pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Only return Meetings on or after this date.
        /// </summary>
        private readonly DateTime _meetingDateTimeCutoff = new DateTime(2011, 10, 16);

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingSelectListHelper"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public MeetingSelectListHelper(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Get meetings that are not planned and are after.
        /// </summary>
        /// <returns>A list of meetings that are not planned.</returns>
        public IEnumerable<Meeting> GetMeetingsAfterCutOffDate()
        {
            return GetMeetingsWithoutCutOffDate()
                .Where(meeting => meeting.Start >= _meetingDateTimeCutoff);
        }

        /// <summary>
        /// Get the meetings but without applying the cut off date.
        /// </summary>
        /// <returns>All the meetings that are not planned.</returns>
        public IEnumerable<Meeting> GetMeetingsWithoutCutOffDate()
        {
            return _unitOfWork.GetRepository<Meeting>().Get()
                .Where(meeting => meeting.Status != MeetingStatus.Planned)
                .OrderByDescending(m => m.End);
        }
    }
}
