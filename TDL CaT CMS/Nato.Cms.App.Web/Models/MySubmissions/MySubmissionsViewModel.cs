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
        /// Gets or sets the submitted <see cref="ChangeProposal"/> documents for a user's Participating Entity.
        /// </summary>
        public List<MySubmissionsChangeProposalViewModel> ChangeProposalsViewModels { get; set; }

        /// <summary>
        /// Gets or sets the submitted <see cref="CommentSheet"/> documents for a user's Participating Entity.
        /// </summary>
        public List<MySubmissionsCommentSheetViewModel> CommentSheetViewModels { get; set; }

        /// <summary>
        /// Gets or sets the submitted <see cref="Paper"/> documents for a user's Participating Entity.
        /// </summary>
        public List<MySubmissionsPaperViewModel> PaperViewModels { get; set; }
    }
}
