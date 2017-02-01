using System;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.App.Web.Models.SharePointExplorer
{
    /// <summary>
    /// Wrapper for a <see cref="Folder"/> so it can hold extra properties needed to locate the folder from a
    /// <see cref="ClientContext"/>.
    /// </summary>
    public class RootFolderWrapper
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Microsoft.SharePoint.Client.Web"/> containing the folder.
        /// </summary>
        public Guid WebId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="List"/> containing the folder.
        /// </summary>
        public Guid ListId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Folder"/>.
        /// </summary>
        public Folder RootFolder { get; set; }
    }
}