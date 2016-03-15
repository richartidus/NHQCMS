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
    public class MeetingDropdownHelper
    {
        /// <summary>
        /// Pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDropdownHelper"/> class.
        /// </summary>
        /// <param name="unitOfWork">Pipeline to the database.</param>
        public MeetingDropdownHelper(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Get meetings that are not planned.
        /// </summary>
        /// <returns>A list of meetings that are not planned.</returns>
        public List<Meeting> GetMeetings()
        {
            return _unitOfWork.GetRepository<Meeting>().Get()
                .Where(meeting => meeting.Status != MeetingStatus.Planned)
                .ToList();
        }
    }
}