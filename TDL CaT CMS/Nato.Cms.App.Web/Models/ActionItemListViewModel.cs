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
    }
}
