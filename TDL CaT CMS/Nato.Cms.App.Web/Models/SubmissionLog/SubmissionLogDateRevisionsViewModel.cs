using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.SubmissionLog
{
    /// <summary>
    /// View-model for Submission Log published <see cref="Revision"/>s for a <see cref="DateTime.Date"/>.
    /// </summary>
    public class SubmissionLogDateRevisionsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SubmissionLogDateRevisionsViewModel"/> class.
        /// </summary>
        /// <param name="publishedRevision">The published <see cref="Revision"/> to add.</param>
        public SubmissionLogDateRevisionsViewModel(Revision publishedRevision)
        {
            PublishedDate = publishedRevision.ApprovedDate.Value.Date;
            PublishedRevisions = new List<Revision> { publishedRevision };
        }

        /// <summary>
        /// Gets the published <see cref="DateTime.Date"/> of the <see cref="Revision"/>s.
        /// </summary>
        public DateTime PublishedDate { get; private set; }

        /// <summary>
        /// Gets or sets the published <see cref="Revision"/>s.
        /// </summary>
        public List<Revision> PublishedRevisions { get; set; }
    }
}
