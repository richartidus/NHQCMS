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
    }
}