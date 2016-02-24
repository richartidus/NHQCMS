using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used when rejecting a draft document revision.
    /// </summary>
    public class DraftRejectionViewModel
    {
        /// <summary>
        /// The database ID of the draft revision being rejected.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// The reason the draft is being rejected.
        /// </summary>
        [Required]
        [DisplayName("Reason for Rejection")]
        public string Reason { get; set; }
    }
}
