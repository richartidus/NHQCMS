using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model for creating a new comment sheet for a Single Document Change proposal.
    /// </summary>
    public class NewCommentViewModel : NewCommentBaseViewModel
    {
        /// <summary>
        /// ID of the document to create a new comment sheet for.
        /// </summary>
        [Required]
        public int DocumentId { get; set; }

        /// <summary>
        /// The number of the document the comment sheet will be for. Used for display only.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }
    }
}
