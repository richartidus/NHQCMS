using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Models.SharePointExplorer
{
    /// <summary>
    /// Wrapper for a <see cref="ContentType"/> so it can hold extra properties needed to locate the content type from
    /// a <see cref="ClientContext"/>.
    /// </summary>
    public class ContentTypeWrapper
    {
        /// <summary>
        /// Gets or sets the location type of <see cref="ContentType"/>.
        /// </summary>
        public SharePointType ContentTypeType { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="Web"/> containing the content type.
        /// </summary>
        public Guid WebId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="List"/> containing the content type.
        /// </summary>
        /// <remarks>
        /// Nullable since <see cref="SharePointType.WebContentType"/> won't be associated with a list.
        /// </remarks>
        public Guid? ListId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Microsoft.SharePoint.Client.ContentType"/>.
        /// </summary>
        public ContentType ContentType { get; set; }
    }
}