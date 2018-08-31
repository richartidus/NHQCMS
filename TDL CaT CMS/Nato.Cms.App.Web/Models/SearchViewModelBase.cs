using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Base view model for searching.
    /// </summary>
    /// <typeparam name="TSearchHitResult">The entity type to search for.</typeparam>
    public class SearchViewModelBase<TSearchHitResult>
    {
        private IEnumerable<TSearchHitResult> _results = new List<TSearchHitResult>();

        /// <summary>
        /// Gets or sets the Id of the group.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the name of the group.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Id of the meeting.
        /// </summary>
        [DisplayName("Meeting")]
        public int? MeetingId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the originator.
        /// </summary>
        [DisplayName("Originator")]
        public int? OriginatorId { get; set; }

        /// <summary>
        /// Gets or sets the meetings.
        /// </summary>
        public SelectList Meetings { get; set; }

        /// <summary>
        /// Gets or sets the Originators.
        /// </summary>
        public SelectList Originators { get; set; }

        /// <summary>
        /// Gets or sets the action type.
        /// </summary>
        public ImsDocumentActionType ActionType { get; set; }

        /// <summary>
        /// Gets or sets the search results.
        /// </summary>
        public IEnumerable<TSearchHitResult> Results
        {
            get { return _results; }
            set { _results = value; }
        }
    }
}
