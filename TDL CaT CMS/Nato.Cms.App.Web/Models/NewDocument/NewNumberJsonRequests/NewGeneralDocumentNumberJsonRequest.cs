using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests
{
    /// <summary>
    /// Request for retrieving a new General Document.
    /// </summary>
    public class NewGeneralDocumentNumberJsonRequest
    {
        /// <summary>
        /// Gets or sets the Id of the <see cref="Group"/> that the request is for.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the date of the document.
        /// </summary>
        public DateTimeOffset DateOfDocument { get; set; }
    }
}