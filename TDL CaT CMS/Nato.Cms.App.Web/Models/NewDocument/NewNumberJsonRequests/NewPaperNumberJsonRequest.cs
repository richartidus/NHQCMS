using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests
{
    /// <summary>
    /// Represents a Json request for a new <see cref="Paper"/> document.
    /// </summary>
    public class NewPaperNumberJsonRequest
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="PaperDocumentType"/>.
        /// </summary>
        public int PaperDocumentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Meeting"/> for the <see cref="Paper"/>.
        /// </summary>
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to retrieve the full number.
        /// </summary>
        public bool GetFullNumber { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether to retrieve the full number.
        /// </summary>
        public int DocumentOwnerId { get; set; }
    }
}