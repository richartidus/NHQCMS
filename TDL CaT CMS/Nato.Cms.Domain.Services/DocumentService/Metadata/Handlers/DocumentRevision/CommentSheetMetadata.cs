using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision
{
    /// <summary>
    /// Represents metadata shared among all documents that extend from the Document Revision content type.
    /// </summary>
    internal class CommentSheetMetadata : DocumentRevisionMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommentSheetMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public CommentSheetMetadata(IMetadataAdapter metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ConfigurationItem"/> type metadata of a document.
        /// </summary>
        public ConfigurationItem ConfigurationItemType
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.SetConfigurationItemType(value); }
        }
    }
}
