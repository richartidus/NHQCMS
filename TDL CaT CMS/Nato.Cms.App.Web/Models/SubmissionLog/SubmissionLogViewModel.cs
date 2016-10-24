using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.SubmissionLog
{
    /// <summary>
    /// View-model for Submission Log views.
    /// </summary>
    public class SubmissionLogViewModel
    {
        /// <summary>
        /// Gets or sets selected <see cref="Meeting"/> identifier.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets selected <see cref="Meeting"/> number.
        /// </summary>
        public int MeetingNumber { get; set; }

        /// <summary>
        /// Gets or sets selected <see cref="Meeting"/>'s <see cref="Group"/> name.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets available <see cref="Meeting"/>s to choose from.
        /// </summary>
        public SelectList AvailableMeetings { get; set; }

        /// <summary>
        /// Gets or sets available <see cref="DocumentTypes"/>s to display.
        /// </summary>
        public IEnumerable<DocumentType> DocumentTypes { get; set; }

        /// <summary>
        /// Gets or sets the published <see cref="Revision"/>s group by <see cref="DateTime.Date"/>.
        /// </summary>
        public List<SubmissionLogDateRevisionsViewModel> PublishedRevisionsForDate { get; set; }
    }
}
