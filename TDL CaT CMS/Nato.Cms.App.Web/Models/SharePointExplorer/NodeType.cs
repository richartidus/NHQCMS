using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Controllers;

namespace Nato.Cms.App.Web.Models.SharePointExplorer
{
    /// <summary>
    /// Represents the different types of node used in <see cref="SharePointExplorerController"/>.
    /// </summary>
    public enum NodeType
    {
        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.ClientContext"/>.
        /// </summary>
        ClientContext = 1,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.Site"/>.
        /// </summary>
        Site = 2,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.Web"/>.
        /// </summary>
        Web = 3,

        /// <summary>
        /// Represents a <see cref="ContentType"/> in a <see cref="Microsoft.SharePoint.Client.List"/>.
        /// </summary>
        ListContentType = 4,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.List"/>.
        /// </summary>
        List = 5,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.Field"/>.
        /// </summary>
        Field = 6,

        /// <summary>
        /// Represents a <see cref="ContentType"/> in <see cref="Microsoft.SharePoint.Client.Web.ContentTypes"/>.
        /// </summary>
        WebContentType = 7,

        /// <summary>
        /// Represents a <see cref="ContentType"/> in
        /// <see cref="Microsoft.SharePoint.Client.Web.AvailableContentTypes"/>.
        /// </summary>
        AvailableWebContentType = 8,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.FieldLink"/>.
        /// </summary>
        FieldLink = 9,

        /// <summary>
        /// Represents a <see cref="Folder"/> in the root of a <see cref="Microsoft.SharePoint.Client.List"/>.
        /// </summary>
        RootFolder = 10,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.File"/>.
        /// </summary>
        File = 11,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.Field"/> in
        /// <see cref="Microsoft.SharePoint.Client.Web.AvailableFields"/>.
        /// </summary>
        AvailableField = 12,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.User"/>.
        /// </summary>
        User = 13
    }
}