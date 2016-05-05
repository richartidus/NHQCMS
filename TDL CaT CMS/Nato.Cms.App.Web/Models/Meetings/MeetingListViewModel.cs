using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Meetings
{
    /// <summary>
    /// View model for list views of meetings.
    /// </summary>
    public class MeetingListViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingListViewModel"/> class.
        /// </summary>
        public MeetingListViewModel()
        {
            Meetings = new List<MeetingViewModel>();
        }

        /// <summary>
        /// Gets or sets the database ID of the group the meetings are for.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the name of the group.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the meetings for the group.
        /// </summary>
        public IEnumerable<MeetingViewModel> Meetings { get; set; }
    }
}
