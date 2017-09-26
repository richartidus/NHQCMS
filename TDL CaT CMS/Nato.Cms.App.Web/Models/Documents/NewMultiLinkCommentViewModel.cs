using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used for creating a new comment sheet for a document.
    /// </summary>
    public class NewMultiLinkCommentViewModel : NewCommentBaseViewModel
    {
        /// <summary>
        /// ID of the Multi Document group to create a new comment sheet for.
        /// </summary>
        [Required]
        public int MultiLinkGroupId { get; set; }

        /// <summary>
        /// The number of the Multi Document group the comment sheet will be for. Used for display only.
        /// </summary>
        [DisplayName("Multi Document Group Number")]
        public string MultiLinkGroupNumber { get; set; }
    }
}
