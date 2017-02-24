using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Meetings;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Handles conversions between Meeting domain and view models
    /// </summary>
    public class MeetingModelConverter
    {
        /// <summary>
        /// Conversion from meeting entity to view model.
        /// </summary>
        /// <returns>Meeting view model</returns>
        public MeetingViewModel ConvertToViewModel(Meeting meeting, IEnumerable<Record> report)
        {
            var viewModel = new MeetingViewModel
            {
                Id = meeting.Id,
                Number = meeting.Number,
                HostId = meeting.HostId,
                HostName = meeting.Host.Name,
                Start = meeting.Start,
                End = meeting.End,
                GroupId = meeting.Group.Id,
                Location = meeting.Location,
                MeetingState = meeting.Status,
                HasRecordOfMeeting = report.Any(),
                MeetingDropDownModel = new MeetingDropDownViewModel(meeting)
            };

            return viewModel;
        }
    }
}
