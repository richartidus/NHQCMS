using System;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision
{
    /// <summary>
    /// Represents metadata within documents of the Working Paper content type.
    /// </summary>
    internal class WorkingPaperMetadata : DocumentRevisionMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WorkingPaperMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public WorkingPaperMetadata(IMetadataAdapter metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets or sets the TotalPages metadata of a document.
        /// </summary>
        public int TotalPages
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.UpdatePageCount(); }
        }
    }
}
