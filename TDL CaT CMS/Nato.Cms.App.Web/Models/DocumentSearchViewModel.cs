using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for a search view.
    /// </summary>
    public class DocumentSearchViewModel : SearchViewModelBase<DocumentSearchHitViewModel>
    {
        /// <summary>
        /// Gets or sets the selected type for the search view.
        /// </summary>
        [DisplayName("Document Type")]
        public int? TypeId { get; set; }

        /// <summary>
        /// Gets or sets the available types for the search view.
        /// </summary>
        public SelectList Types { get; set; }
    }
}
