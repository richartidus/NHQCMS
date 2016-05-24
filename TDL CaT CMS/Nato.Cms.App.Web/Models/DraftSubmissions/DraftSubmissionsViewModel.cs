using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.DraftSubmissions
{
    /// <summary>
    /// Responsible for the displaying of Draft Submissions for NHQC3S users.
    /// </summary>
    public class DraftSubmissionsViewModel
    {
        /// <summary>
        /// Gets or sets the Draft Submissions that the user has created.
        /// </summary>
        public IEnumerable<ImsDocument> YourDraftSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the Draft Submission that other NHQC3CS staff have created.
        /// </summary>
        public IEnumerable<ImsDocument> OtherDraftSubmissions { get; set; }
    }
}