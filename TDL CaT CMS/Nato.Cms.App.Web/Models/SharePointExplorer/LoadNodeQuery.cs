using System;
using Nato.Cms.App.Web.Controllers;

namespace Nato.Cms.App.Web.Models.SharePointExplorer
{
    /// <summary>
    /// Model for loading a node in <see cref="SharePointExplorerController.LoadNode"/>.
    /// </summary>
    public class LoadNodeQuery
    {
        /// <summary>
        /// Gets or sets the type of SharePoint object the node represents.
        /// </summary>
        public NodeType NodeType { get; set; }

        /// <summary>
        /// Gets or sets the type of the parent of a <see cref="SharePointExplorer.NodeType.Field"/>.
        /// </summary>
        /// <remarks>
        /// Only used when <see cref="NodeType"/> is <see cref="SharePointExplorer.NodeType.Field"/>.
        /// </remarks>
        public NodeType? FieldParentType { get; set; }

        /// <summary>
        /// Gets or sets the ID of a <see cref="Microsoft.SharePoint.Client.Web"/> to load.
        /// </summary>
        public Guid WebId { get; set; }

        /// <summary>
        /// Gets or sets the ID of a <see cref="Microsoft.SharePoint.Client.List"/> to load.
        /// </summary>
        public Guid ListId { get; set; }

        /// <summary>
        /// Gets or sets the ID of a <see cref="Microsoft.SharePoint.Client.Field"/> to load.
        /// </summary>
        public Guid FieldId { get; set; }

        /// <summary>
        /// Gets or sets the ID of a <see cref="Microsoft.SharePoint.Client.ContentType"/> to load.
        /// </summary>
        public string ContentTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of a <see cref="Microsoft.SharePoint.Client.File"/> to load.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Gets or sets the ID of a <see cref="Microsoft.SharePoint.Client.User"/> to load.
        /// </summary>
        public int UserId { get; set; }
    }
}