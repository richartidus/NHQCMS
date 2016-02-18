using System;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.DgwmTypes
{
    /// <summary>
    /// Base content type for the file of a DGWM document revision.
    /// </summary>
    public abstract class DgwmRevisionContentType : DocumentContentType
    {
        /// <summary>
        /// Represents a file of a DGWM document revision within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        /// <param name="contentTypeId">The ID of the content type that inherits this content type.</param>
        protected DgwmRevisionContentType(File sharePointFile, string contentTypeId)
            : base(sharePointFile, contentTypeId)
        {
        }

        /// <summary>
        /// The classification of the file.
        /// </summary>
        public string Classification
        {
            set { ListItemAllFields["Classification"] = value; }
        }

        /// <summary>
        /// The releasability of the file.
        /// </summary>
        public string Releasability
        {
            set { ListItemAllFields["Releasability"] = value; }
        }

        /// <summary>
        /// The date on the document of the file.
        /// </summary>
        public DateTime DocumentDate
        {
            set { ListItemAllFields["DocumentDate"] = value.ToString("u"); }
        }
    }
}
