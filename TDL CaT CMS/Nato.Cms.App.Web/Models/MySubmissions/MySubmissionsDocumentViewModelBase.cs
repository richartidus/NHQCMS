using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MySubmissions
{
    /// <summary>
    /// Represents the base class for a document within the My Submissions view.
    /// </summary>
    public abstract class MySubmissionsDocumentViewModelBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MySubmissionsDocumentViewModelBase"/> class.
        /// </summary>
        /// <param name="checkedOutTo">User that the document is checked out to.</param>
        protected MySubmissionsDocumentViewModelBase(User checkedOutTo)
        {
            CheckedOutTo = checkedOutTo;
        }

        /// <summary>
        /// Gets the user that the document is checked out to.
        /// </summary>
        /// <remarks>Can be null to represent that the document is not checked out.</remarks>
        public User CheckedOutTo { get; private set; }
    }
}