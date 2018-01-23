using System.Collections.Generic;
using Nato.Cms.App.Web.Models.ActionItemStatusList;
using Nato.Cms.App.Web.Models.MeetingDocument;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View-model for Action Item Status List views.
    /// </summary>
    public class ActionItemListViewModel : MeetingDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemListViewModel"/> class.
        /// </summary>
        /// <param name="meeting">Meeting to construct the view model from.</param>
        public ActionItemListViewModel(Meeting meeting)
            : base(meeting)
        {
            HasRecordOfMeeting = meeting.RecordOfMeeting != null;
        }

        /// <summary>
        /// Gets or sets the action items.
        /// </summary>
        public IEnumerable<ActionItemStatusViewModel> ActionItems { get; set; }

        /// <summary>
        /// Gets or sets the meeting with action items.
        /// </summary>
        public IEnumerable<Meeting> MeetingsWithOpenActionItems { get; set; }

        /// <summary>
        /// Gets or sets the document title.
        /// </summary>
        public string DocumentTitle { get; set; }

        /// <summary>
        /// Gets or sets the current user's participating entity.
        /// </summary>
        public string ParticipatingEntity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether there is a Record of Meeting for the
        /// meeting being viewed.
        /// </summary>
        /// <remarks>Used to determine if Action Item links should target an Agenda or Record of Meeting.</remarks>
        public bool HasRecordOfMeeting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current logged in user is a Group Manager.
        /// </summary>
        public bool UserIsGroupManager { get; set; }
    }
}
