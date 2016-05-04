using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Meetings
{
    /// <summary>
    /// View Model for the index page of meetings
    /// </summary>
    public class MeetingIndexViewModel
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public MeetingIndexViewModel()
        {
            Meetings = new List<MeetingViewModel>();
        }

        /// <summary>
        /// Id of the group the meetings are for
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Name of the group
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Meetings for the group
        /// </summary>
        public IEnumerable<MeetingViewModel> Meetings { get; set; }
    }
}
