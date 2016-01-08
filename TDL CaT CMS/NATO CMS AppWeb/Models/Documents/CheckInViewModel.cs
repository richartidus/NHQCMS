using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used when uploading and checking in a draft document.
    /// </summary>
    public class CheckInViewModel
    {
        /// <summary>
        /// Database ID of the document that the check in is for.
        /// </summary>
        [Required]
        public int DocumentId { get; set; }

        /// <summary>
        /// File that the user has uploaded for checking in to the document.
        /// </summary>
        [Required]
        [DataType(DataType.Upload)]
        [DisplayName("Document File")]
        public HttpPostedFileBase UploadedFile { get; set; }

        /// <summary>
        /// Check in message provided by the user describing their changes.
        /// </summary>
        [Required]
        [DisplayName("Check In Message")]
        public string CheckInMessage { get; set; }
    }
}
