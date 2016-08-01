using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.MySubmissions
{
    /// <summary>
    /// Represents a <see cref="ChangeProposal"/> submitted by the current user.
    /// </summary>
    public class MySubmissionsCommentSheetViewModel : MySubmissionsDocumentViewModelBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MySubmissionsCommentSheetViewModel"/> class.
        /// </summary>
        /// <param name="commentSheet">Comment Sheet that the view model represents.</param>
        /// <param name="checkedOutTo">User that the document is checked out to.</param>
        /// <param name="fileStatus">Status of the file.</param>
        public MySubmissionsCommentSheetViewModel(CommentSheet commentSheet, User checkedOutTo, DraftSharePointFileStatus fileStatus)
             : base(checkedOutTo, fileStatus)
        {
            CommentSheet = commentSheet;
        }

        /// <summary>
        /// Gets or sets the Comment Sheet that the view model represents.,
        /// </summary>
        public CommentSheet CommentSheet { get; set; }
    }
}