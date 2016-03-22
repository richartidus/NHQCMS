using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used for displaying <see cref="McmDocument"/> details.
    /// </summary>
    public class McmDocumentViewModel : StandardImsDocumentViewModel
    {
        /// <summary>
        /// Gets or sets the TTE number of the document.
        /// </summary>
        public int? TteNumber { get; set; }
    }
}