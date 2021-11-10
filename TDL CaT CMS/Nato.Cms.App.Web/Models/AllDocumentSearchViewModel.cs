using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for a search view.
    /// </summary>
    public class AllDocumentSearchViewModel : SearchViewModelBase<DocumentSearchHitViewModel>
    {
        /// <summary>
        /// Gets or sets the name of the Category.
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the selected Meeting Document type for the search view.
        /// </summary>
        [DisplayName("Document Type")]
        public int? TypeId { get; set; }

        /// <summary>
        /// Gets or sets the available Meeting Document types for the search view.
        /// </summary>
        public IEnumerable<SelectListItem> Types { get; set; }
    }
}