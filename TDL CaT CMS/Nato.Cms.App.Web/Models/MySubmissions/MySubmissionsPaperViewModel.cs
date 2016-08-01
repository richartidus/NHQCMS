using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.MySubmissions
{
    /// <summary>
    /// Represents a <see cref="Paper"/> submitted by the current user.
    /// </summary>
    public class MySubmissionsPaperViewModel : MySubmissionsDocumentViewModelBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MySubmissionsPaperViewModel"/> class.
        /// </summary>
        /// <param name="paper">Paper that the view model represents.</param>
        /// <param name="checkedOutTo">User that the document is checked out to.</param>
        /// <param name="fileStatus">File status </param>
        public MySubmissionsPaperViewModel(Paper paper, User checkedOutTo, DraftSharePointFileStatus fileStatus)
            : base(checkedOutTo, fileStatus)
        {
            Paper = paper;
        }

        /// <summary>
        /// Gets or sets the Paper that the view model represents.
        /// </summary>
        public Paper Paper { get; set; }
    }
}