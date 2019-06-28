using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Meetings
{
    /// <summary>
    /// View model for list views of meetings.
    /// </summary>
    public class MeetingSimpleListViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingSimpleListViewModel"/> class.
        /// </summary>
        public MeetingSimpleListViewModel()
        {
            Meetings = new List<MeetingSimpleViewModel>();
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
        public IEnumerable<MeetingSimpleViewModel> Meetings { get; set; }
    }
}