using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.DocumentService.Models
{
    /// <summary>
    /// Class representing a new General Document.
    /// </summary>
    public class NewGeneralDocumentModel : DocumentModel
    {
        /// <summary>
        /// Gets or sets the date of the document.
        /// </summary>
        public DateTimeOffset DocumentDate { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Group"/> for the document.
        /// </summary>
        public Group Group { get; set; }
    }
}
