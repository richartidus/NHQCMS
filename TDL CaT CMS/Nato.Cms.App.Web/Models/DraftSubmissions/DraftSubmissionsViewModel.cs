using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.DraftSubmissions
{
    /// <summary>
    /// Responsible for the displaying of Draft Submissions for NHQC3S users.
    /// </summary>
    public class DraftSubmissionsViewModel
    {
        /// <summary>
        /// Gets or sets whether Draft IMS Submission should be shown.
        /// </summary>
        public bool ShowDraftImsSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the Draft Group Submissions.
        /// </summary>
        public IEnumerable<Document> GroupDraftSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the Draft IMS Submissions that the user has created.
        /// </summary>
        public IEnumerable<ImsDocument> YourDraftImsSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the Draft IMS Submission that other NHQC3CS staff have created.
        /// </summary>
        public IEnumerable<ImsDocument> OtherDraftImsSubmissions { get; set; }
    }
}