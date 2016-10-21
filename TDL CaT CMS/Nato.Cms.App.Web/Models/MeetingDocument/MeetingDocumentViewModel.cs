using System;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingDocument
{
    /// <summary>
    /// View-model for MeetingDocument views.
    /// </summary>
    public class MeetingDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingDocumentViewModel"/> class.
        /// </summary>
        /// <param name="meeting">Meeting to construct the view model from.</param>
        public MeetingDocumentViewModel(Meeting meeting)
        {
            if (meeting == null)
            {
                throw new ArgumentNullException(nameof(meeting), "Meeting cannot be null.");
            }

            MeetingId = meeting.Id;
            Meeting = meeting;
            AvailableMeetings = new SelectList(meeting.Group.GetAllNewOpenAndClosedMeetings(), "Id", "Number");
        }

        /// <summary>
        /// Gets or sets selected <see cref="Meeting"/> identifer.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets selected <see cref="Meeting"/>.
        /// </summary>
        public Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets available <see cref="Meeting"/>s to choose from.
        /// </summary>
        public SelectList AvailableMeetings { get; set; }
    }
}
