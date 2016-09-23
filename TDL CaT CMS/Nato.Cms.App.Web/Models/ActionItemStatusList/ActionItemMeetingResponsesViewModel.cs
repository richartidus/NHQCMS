using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ActionItemStatusList
{
    /// <summary>
    /// View model representing the <see cref="ActionItemResponse"/>s submitted for a <see cref="Meeting"/>.
    /// </summary>
    public class ActionItemMeetingResponsesViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemMeetingResponsesViewModel"/> class.
        /// </summary>
        /// <param name="meeting">Meeting that the view model represents.</param>
        /// <param name="responses">Responses for the meeting.</param>
        public ActionItemMeetingResponsesViewModel(Meeting meeting, IEnumerable<ActionItemResponse> responses)
        {
            Meeting = meeting;
            Responses = responses.Where(response => response.Meeting.Id == meeting.Id);
        }

        /// <summary>
        /// Gets or sets the Meeting that the responses were made for.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets the responses for the meeting.
        /// </summary>
        public IEnumerable<ActionItemResponse> Responses { get; set; }
    }
}