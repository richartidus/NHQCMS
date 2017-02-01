using System;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.App.Web.Models.SharePointExplorer
{
    /// <summary>
    /// Wrapper for a <see cref="File"/> so it can hold extra properties needed to locate the web from a
    /// <see cref="ClientContext"/>.
    /// </summary>
    public class FileWrapper
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Microsoft.SharePoint.Client.Web"/> containing the folder.
        /// </summary>
        public Guid WebId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="File"/>.
        /// </summary>
        public File File { get; set; }
    }
}