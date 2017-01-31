namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Represents the different types of object provided by <see cref="Microsoft.SharePoint.Client"/>.
    /// </summary>
    public enum SharePointType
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
        /// Represents a <see cref="Microsoft.SharePoint.Client.ContentType"/> in a
        /// <see cref="Microsoft.SharePoint.Client.List"/>.
        /// </summary>
        ListContentType = 4,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.List"/>.
        /// </summary>
        List = 5,

        Field = 6,

        /// <summary>
        /// Represents a <see cref="Microsoft.SharePoint.Client.ContentType"/> in a
        /// <see cref="Microsoft.SharePoint.Client.Web"/>.
        /// </summary>
        WebContentType = 7,

        AvailableWebContentType = 8,

        FieldLink = 9
    }
}