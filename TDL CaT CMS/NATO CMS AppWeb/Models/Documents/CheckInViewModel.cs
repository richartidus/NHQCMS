using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used when uploading and checking in a draft document.
    /// </summary>
    public class CheckInViewModel
    {
        /// <summary>
        /// Paramaterless constructor used by MVC model binding.
        /// </summary>
        public CheckInViewModel()
        {
        }

        /// <summary>
        /// Creates a new check in model for the passed document.
        /// </summary>
        /// <param name="documentCheckingInTo">The document being checked in to.</param>
        public CheckInViewModel(Document documentCheckingInTo)
        {
            PopulateInformationProperties(documentCheckingInTo);
        }

        /// <summary>
        /// Database ID of the document that the check in is for.
        /// </summary>
        [Required]
        public int DocumentId { get; set; }

        /// <summary>
        /// The document number for the draft revision (used in views only).
        /// </summary>
        [ReadOnly(true)]
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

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
        [MaxLength(SharePointValidation.CHECK_IN_MAX_LENGTH, ErrorMessage = "{0} cannot exceed {1} characters.")]
        public string CheckInMessage { get; set; }

        /// <summary>
        /// Populates properties which used for displaying information in views.
        /// </summary>
        /// <param name="documentCheckingInTo">The document being checked in to.</param>
        public void PopulateInformationProperties(Document documentCheckingInTo)
        {
            DocumentId = documentCheckingInTo.Id;
            DocumentNumber = documentCheckingInTo.Draft.DocumentNumberForRevision;
        }
    }
}
