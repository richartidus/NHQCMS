using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model for Documents under comment periods / silence procedures.
    /// </summary>
    public class DocumentsUnderCommentOrSilenceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentsUnderCommentOrSilenceViewModel"/> class.
        /// </summary>
        public DocumentsUnderCommentOrSilenceViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the documents under comment periods / silence procedures.
        /// </summary>
        public IEnumerable<DocumentUnderCommentOrSilenceDisplayViewModel> DocumentsUnderCommentOrSilence { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is an Nhqc3s user.
        /// </summary>
        public bool UserIsNhqc3s { get; set; }
    }
}