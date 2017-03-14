using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord
{
    /// <summary>
    /// Responsible for returning a list of Meetings.
    /// </summary>
    public class MeetingListHelper
    {
        /// <summary>
        /// Get a Select List of Meetings for a given Group.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to filter the Meetings by.</param>
        /// <returns>Select list of Meetings.</returns>
        public SelectList GetListOfNewMeetingsForGroup(Group group)
        {
            var meetingsSelectList = new SelectList(
                group.GetAllNewOpenAndClosedMeetings(),
                "Id",
                "Number");

            return meetingsSelectList;
        }
    }
}