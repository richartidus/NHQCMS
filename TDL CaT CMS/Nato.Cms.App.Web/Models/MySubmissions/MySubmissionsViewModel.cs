using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MySubmissions
{
    /// <summary>
    /// Containing all the submissions for a users Participating Entity.
    /// </summary>
    public class MySubmissionsViewModel
    {
        /// <summary>
        /// Gets or sets the submitted change proposals for a user's Participating Entity.
        /// </summary>
        public List<MySubmissionChangeProposalViewModel> ChangeProposalsViewModels { get; set; }

        public List<CommentSheet> CommentSheets { get; set; }

        public List<Paper> Papers { get; set; }
    }
}
