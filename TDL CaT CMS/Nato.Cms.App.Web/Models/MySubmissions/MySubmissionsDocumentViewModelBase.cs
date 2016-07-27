using Nato.Cms.Domain.Models;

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
        /// Initializes a new instance of the <see cref="MySubmissionsDocumentViewModelBase"/> class.
        /// </summary>
        /// <param name="checkedOutTo">User that the document is checked out to.</param>
        public MySubmissionsDocumentViewModelBase(User checkedOutTo)
        {
            _checkedOutTo = checkedOutTo;
        }

        /// <summary>
        /// Gets the status as to whether the document is checked out.
        /// </summary>
        public string CheckedOutStatus
        {
            get
            {
                var checkedOutStatus = "Checked In";
                if (_checkedOutTo != null)
                {
                    checkedOutStatus = $"Checked out to {_checkedOutTo.FullName}";
                }

                return checkedOutStatus;
            }
        }

    }
}