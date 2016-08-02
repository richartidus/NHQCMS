using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.MySubmissions
{
    /// <summary>
    /// Represents the base class for a document within the My Submissions view.
    /// </summary>
    public abstract class MySubmissionsDocumentViewModelBase
    {
        /// <summary>
        /// User that the document is checked out to.
        /// </summary>
        /// <remarks>Can be null to represent that the document is not checked out.</remarks>
        private readonly User _checkedOutTo;

        /// <summary>
        /// The status of the draft SharePoint file.
        /// </summary>
        private readonly DraftSharePointFileStatus _checkOutStatus;

        /// <summary>
        /// Initializes a new instance of the <see cref="MySubmissionsDocumentViewModelBase"/> class.
        /// </summary>
        /// <param name="checkedOutTo">User that the document is checked out to.</param>
        /// <param name="fileStatus">The status of the file.</param>
        protected MySubmissionsDocumentViewModelBase(User checkedOutTo, DraftSharePointFileStatus fileStatus)
        {
            _checkedOutTo = checkedOutTo;
            _checkOutStatus = fileStatus;
        }

        /// <summary>
        /// Gets the status as to whether the document is checked out.
        /// </summary>
        public string CheckedOutStatus
        {
            get
            {
                var checkedOutStatus = string.Empty;
                switch (_checkOutStatus)
                {
                    case DraftSharePointFileStatus.FileNotFound:
                        checkedOutStatus = "File Not Found";
                        break;
                    case DraftSharePointFileStatus.CheckedIn:
                        checkedOutStatus = "Checked In";
                        break;
                    case DraftSharePointFileStatus.CheckedOut:
                        checkedOutStatus = $"Checked Out To {_checkedOutTo.FullName}";
                        break;
                }

                return checkedOutStatus;
            }
        }
    }
}