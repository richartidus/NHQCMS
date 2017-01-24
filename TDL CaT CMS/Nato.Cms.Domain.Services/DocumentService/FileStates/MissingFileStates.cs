using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.FileStates
{
    /// <summary>
    /// Model for details on missing <see cref="SharePointFile"/>s for a <see cref="Group"/>.
    /// </summary>
    public class MissingFileStates
    {
        /// <summary>
        /// Gets or sets the states of <see cref="Revision"/>s that are missing at least one
        /// <see cref="SharePointFile"/>.
        /// </summary>
        public IEnumerable<RevisionFileState> RevisionsMissingFiles { get; set; }

        /// <summary>
        /// Gets or sets a list of file names that are in SharePoint Published Revisions lists but do not match any
        /// <see cref="SharePointFile"/>.
        /// </summary>
        public IEnumerable<string> RemainingPublishedFileNames { get; set; }

        /// <summary>
        /// Gets or sets a list of file names that are in SharePoint Draft Revisions lists but do not match any
        /// <see cref="SharePointFile"/>.
        /// </summary>
        public IEnumerable<string> RemainingDraftFileNames { get; set; }
    }
}