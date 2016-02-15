using System.ComponentModel;
using Nato.Cms.App.Web.Models.Documents;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Contains display data on a paper that matched the search criteria 
    /// </summary>
    public class PaperSearchHitViewModel : DocumentSearchBaseViewModel
    {
        /// <summary>
        /// Unique document number for the paper.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Whether the document is a Presentation/Working Paper/Presentation etc.
        /// </summary>
        [DisplayName("Document Type")]
        public string DocumentType { get; set; }
    }
}
