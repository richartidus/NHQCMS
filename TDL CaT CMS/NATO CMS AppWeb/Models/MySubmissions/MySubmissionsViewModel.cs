using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.MySubmissions
{
    /// <summary>
    /// Containing all the submissions for a users Participating Entity.
    /// </summary>
    public class MySubmissionsViewModel
    {
        public List<ChangeProposal> ChangeProposals { get; set; }

        public List<CommentSheet> CommentSheets { get; set; }

        public List<Document> Papers { get; set; }
    }
}