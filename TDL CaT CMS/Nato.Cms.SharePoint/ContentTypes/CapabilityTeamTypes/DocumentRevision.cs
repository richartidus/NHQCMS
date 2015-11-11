using System;

namespace Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes
{
    /// <summary>
    /// Base content type for the file of a Capability Team document revision.
    /// </summary>
    public abstract class DocumentRevision : Document
    {
        /// <summary>
        /// The classification of the file.
        /// </summary>
        public string Classification { get; set; }

        /// <summary>
        /// The releasability of the file.
        /// </summary>
        public string Releasability { get; set; }

        /// <summary>
        /// The date on the document of the file.
        /// </summary>
        public DateTime DocumentDate { get; set; }

        /// <summary>
        /// The document number of the file.
        /// </summary>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// The number (not database ID) of the meeting the file was raised against.
        /// </summary>
        public int Meeting { get; set; }

        /// <summary>
        /// The number of the revision the file is for.
        /// </summary>
        public int Revision { get; set; }

        /// <summary>
        /// The abbreviation of the originator of the file.
        /// </summary>
        public string Originator { get; set; }

        /// <summary>
        /// The abbreviation of the group that the file is raised against.
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        /// Represents a file of a capability team document revision within SharePoint.
        /// </summary>
        /// <param name="contentTypeId">The ID of the content type that inherits this content type.</param>
        protected DocumentRevision(string contentTypeId)
            : base(contentTypeId) { }
    }
}
