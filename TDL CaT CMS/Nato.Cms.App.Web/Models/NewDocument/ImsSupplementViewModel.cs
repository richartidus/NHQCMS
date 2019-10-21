using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// A view representing a supplementary <see cref="ImsDocument" />.
    /// </summary>
    public class ImsSupplementViewModel : NewExternalImsDocumentViewModel
    {
        /// <summary>
        /// The Id of the <see cref="ImsDocument" /> that this view is is a supplement of.
        /// </summary>
        public int ParentDocumentId { get; set; }

        /// <summary>
        /// If required, contains a warning that the parent has draft supplements awaiting publishing.
        /// </summary>
        public string WarningMessage { get; set; }
    }
}