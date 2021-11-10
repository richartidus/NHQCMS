using System;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision
{
    /// <summary>
    /// Represents metadata within documents of the Information Paper content type.
    /// </summary>
    internal class InformationPaperMetadata : DocumentRevisionMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InformationPaperMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public InformationPaperMetadata(IMetadataAdapter metadataAdapter)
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
