using System;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Models.SharePointDiagnostics
{
    /// <summary>
    /// Model for querying a node.
    /// </summary>
    public class LoadNodeQuery
    {
        /// <summary>
        /// Gets or sets the type of SharePoint object a node represents.
        /// </summary>
        public SharePointType NodeType { get; set; }

        public SharePointType FieldParentType { get; set; }

        /// <summary>
        /// Gets or sets the ID of a <see cref="Microsoft.SharePoint.Client.Web"/> to load.
        /// </summary>
        public Guid WebId { get; set; }

        public Guid ListId { get; set; }

        public Guid FieldId { get; set; }

        public string ContentTypeId { get; set; }
    }
}