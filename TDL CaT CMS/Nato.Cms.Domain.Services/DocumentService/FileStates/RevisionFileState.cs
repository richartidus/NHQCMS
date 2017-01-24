using Nato.Cms.Domain.Models;
using CmsFile = Nato.Cms.Domain.Models.File;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.FileStates
{
    /// <summary>
    /// Model representing the state of relationships between <see cref="Revision"/>, a <see cref="CmsFile"/> and a
    /// <see cref="SharePointFile"/>.
    /// </summary>
    public class RevisionFileState
    {
        /// <summary>
        /// Gets or sets the <see cref="Revision"/> this model represents.
        /// </summary>
        public Revision Revision { get; set; }

        /// <summary>
        /// Gets a value indicating whether <see cref="Revision"/> has a draft <see cref="CmsFile"/>.
        /// </summary>
        public bool HasDraftDatabase => Revision.DraftFile != null;

        /// <summary>
        /// Gets or sets a value indicating whether the draft <see cref="CmsFile"/> has a matching
        /// <see cref="SharePointFile"/>.
        /// </summary>
        public bool HasDraftFile { get; set; }

        /// <summary>
        /// Gets a value indicating whether <see cref="Revision"/> has a published <see cref="CmsFile"/>.
        /// </summary>
        public bool HasPublishedDatabase => Revision.PublishedFile != null;

        /// <summary>
        /// Gets or sets a value indicating whether the published <see cref="CmsFile"/> has a matching
        /// <see cref="SharePointFile"/>.
        /// </summary>
        public bool HasPublishedFile { get; set; }

        /// <summary>
        /// Gets a value indicating whether <see cref="Revision"/> has a published original <see cref="CmsFile"/>.
        /// </summary>
        public bool HasPublishedOriginalDatabase => Revision.PublishedOriginalFile != null;

        /// <summary>
        /// Gets or sets a value indicating whether the published original <see cref="CmsFile"/> has a matching
        /// <see cref="SharePointFile"/>.
        /// </summary>
        public bool HasPublishedOriginalFile { get; set; }

        /// <summary>
        /// Checks if any <see cref="CmsFile"/> entities for the <see cref="Revision"/> have a missing
        /// <see cref="SharePointFile"/>.
        /// </summary>
        /// <returns>True if one or more files are missing from SharePoint.</returns>
        public bool IsMissingFiles()
        {
            return (HasDraftDatabase && HasDraftFile == false)
                || (HasPublishedDatabase && HasPublishedFile == false)
                || (HasPublishedOriginalDatabase && HasPublishedOriginalFile == false);
        }
    }
}
