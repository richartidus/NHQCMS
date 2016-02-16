using System;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes
{
    /// <summary>
    /// Base content type for the file of a Capability Team document revision.
    /// </summary>
    public abstract class DocumentRevisionContentType : DocumentContentType
    {
        /// <summary>
        /// Represents a file of a capability team document revision within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        /// <param name="contentTypeId">The ID of the content type that inherits this content type.</param>
        protected DocumentRevisionContentType(File sharePointFile, string contentTypeId)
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

        /// <summary>
        /// The document number of the file.
        /// </summary>
        public string DocumentNumber
        {
            set { ListItemAllFields["DocumentNumber"] = value; }
        }

        /// <summary>
        /// The number (not database ID) of the meeting the file was raised against.
        /// </summary>
        public int Meeting
        {
            set { ListItemAllFields["Meeting"] = value; }
        }

        /// <summary>
        /// The number of the revision the file is for.
        /// </summary>
        public int Revision
        {
            set { ListItemAllFields["Revision"] = value; }
        }

        /// <summary>
        /// The abbreviation of the originator of the file.
        /// </summary>
        public string Originator
        {
            set { ListItemAllFields["Originator"] = value; }
        }

        /// <summary>
        /// The abbreviation of the group that the file is raised against.
        /// </summary>
        public string Group
        {
            set { ListItemAllFields["DocumentGroup"] = value; }
        }
    }
}
