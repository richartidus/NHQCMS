using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model to represent a <see cref="Paper"/>.
    /// </summary>
    public class PaperViewModel : DocumentViewModel
    {
        /// <summary>
        /// Gets or sets the display text of the <see cref="DocumentType"/> of the <see cref="Paper"/>.
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PaperType"/> of the <see cref="Paper"/>.
        /// </summary>
        public PaperType PaperType { get; set; }
    }
}
