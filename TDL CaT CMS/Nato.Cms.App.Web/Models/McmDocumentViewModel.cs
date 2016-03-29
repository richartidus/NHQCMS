using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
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
        [DisplayName("TTE Number")]
        [DisplayFormat(
            DataFormatString = "{0:D6}", // Pad to 6 digits.
            NullDisplayText = "Not Specified")]
        public int? TteNumber { get; set; }
    }
}
