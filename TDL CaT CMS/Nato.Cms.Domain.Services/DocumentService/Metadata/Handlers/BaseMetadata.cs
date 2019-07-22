using System;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers
{
    /// <summary>
    /// Handler containing common metadata.
    /// </summary>
    internal abstract class BaseMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        protected BaseMetadata(IMetadataAdapter metadataAdapter)
        {
            MetadataAdapter = metadataAdapter;
        }

        /// <summary>
        /// Gets or sets the Title metadata.
        /// </summary>
        public string Title
        {
            get { return MetadataAdapter.GetTitle(); }
            set { MetadataAdapter.SetTitle(value); }
        }

        /// <summary>
        /// Gets or sets the Classification metadata.
        /// </summary>
        public string Classification
        {
            get { return MetadataAdapter.GetClassification(); }
            set { MetadataAdapter.SetClassification(value); }
        }

        /// <summary>
        /// Gets or sets the Releasability metadata.
        /// </summary>
        public string Releasability
        {
            get { return MetadataAdapter.GetReleasability(); }
            set { MetadataAdapter.SetReleasability(value); }
        }

        /// <summary>
        /// Gets or sets the DocumentDate metadata.
        /// </summary>
        public virtual DateTime DocumentDate
        {
            get { return DateTime.Parse(MetadataAdapter.GetServerProperty("DocumentDate")); }
            set { MetadataAdapter.SetDocumentDate(value); }
        }

        /// <summary>
        /// Gets or sets the Created metadata.
        /// </summary>
        private DateTime _createdDate;

        /// <summary>
        /// Gets or sets the Created metadata.
        /// </summary>
        public virtual DateTime CreatedDate
        {
            get
            {
                return _createdDate;
            }

            set
            {
                _createdDate = value;
                MetadataAdapter.SetCreatedDate(value);
            }
        }

        /// <summary>
        /// Gets the adapter to use when reading / writing metadata.
        /// </summary>
        protected IMetadataAdapter MetadataAdapter { get; }

        /// <summary>
        /// Commits any changes made to metadata.
        /// </summary>
        public void CommitChanges()
        {
            MetadataAdapter.CommitChangesAndClose();
        }
    }
}
