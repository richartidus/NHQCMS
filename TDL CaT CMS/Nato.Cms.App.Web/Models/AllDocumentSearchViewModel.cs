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
        /// Gets or sets a value indicating whether to search Current Group Only for the search view.
        /// </summary>
        [DisplayName("Search current group only")]
        public bool CurrentGroupOnly { get; set; }

        /// <summary>
        /// Gets or sets the selected Document Category for the search view.
        /// </summary>
        [DisplayName("Category")]
        public int? DocumentCategoryId { get; set; }

        /// <summary>
        /// Gets or sets a list of Document Categories for the search view.
        /// </summary>
        public SelectList DocumentCategories { get; set; }

        /// <summary>
        /// Gets or sets the selected Meeting Document type for the search view.
        /// </summary>
        [DisplayName("Type")]
        public int? MeetingDocumentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the available Meeting Document types for the search view.
        /// </summary>
        public SelectList MeetingDocumentTypes { get; set; }

        /// <summary>
        /// Gets or sets the selected Other Document type for the search view.
        /// </summary>
        [DisplayName("Type")]
        public int? OtherDocumentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the available Other Document types for the search view.
        /// </summary>
        public SelectList OtherDocumentTypes { get; set; }
    }
}