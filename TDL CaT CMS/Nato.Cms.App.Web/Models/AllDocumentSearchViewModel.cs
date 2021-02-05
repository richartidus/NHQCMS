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
        /// Gets or sets a value indicating whether to search Current Group Only for the search view.
        /// </summary>
        [DisplayName("Search current group only")]
        public bool CurrentGroupOnly { get; set; }

        /// <summary>
        /// Gets or sets the selected Group Id type for the search view.
        /// </summary>
        [DisplayName("Group")]
        public int? SelectedGroupId { get; set; }

        /// <summary>
        /// Gets or sets the Groups.
        /// </summary>
        public SelectList Groups { get; set; }

        /// <summary>
        /// Gets or sets the selected Meeting Document type for the search view.
        /// </summary>
        [DisplayName("Type")]
        public int? TypeId { get; set; }

        /// <summary>
        /// Gets or sets the available Meeting Document types for the search view.
        /// </summary>
        public IEnumerable<SelectListItem> Types { get; set; }
    }
}