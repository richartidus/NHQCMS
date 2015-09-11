using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    public class VotingPeriodIndexViewModel
    {
        /// <summary>
        /// A voting period should only be manageable for the current meeting.
        /// Thus, the current meeting is passed in here.
        /// </summary>
        public int MeetingdId { get; set; }
        public string GroupName { get; set; }
        public int GroupId { get; set; }
    }
}