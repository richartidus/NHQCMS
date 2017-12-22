using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DocumentRevision
{
    /// <summary>
    /// Represents metadata within documents of the Change Proposal content type.
    /// </summary>
    internal class ChangeProposalMetadata : DocumentRevisionMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public ChangeProposalMetadata(IMetadataAdapter metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets or sets the ConfigurationItemVersion metadata of a document.
        /// </summary>
        public string ConfigurationItemVersion
        {
            get { return MetadataAdapter.GetServerProperty("ConfigurationItemVersion"); }
            set { MetadataAdapter.SetServerProperty("ConfigurationItemVersion", value); }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the CoordinatedImplementation metadata of a document has been set.
        /// </summary>
        public bool CoordinatedImplementation
        {
            get { return MetadataAdapter.GetServerProperty("CoordinatedImplementation") == "true"; }
            set { MetadataAdapter.SetCoordinatedImplementation(value); }
        }

        /// <summary>
        /// Gets or sets the NatoEffectiveDate metadata of a document.
        /// </summary>
        public DateTime? NatoEffectiveDate
        {
            get
            {
                return string.IsNullOrWhiteSpace(MetadataAdapter.GetServerProperty("NatoEffectiveDate"))
                    ? (DateTime?)null
                    : DateTime.Parse(MetadataAdapter.GetServerProperty("NatoEffectiveDate"));
            }

            set
            {
                var dateTimeString = value != null
                    ? ((DateTime)value).ToString("s") + "Z"
                    : null;

                MetadataAdapter.SetServerProperty("NatoEffectiveDate", dateTimeString);
            }
        }

        /// <summary>
        /// Gets or sets the NationalCode metadata of a document.
        /// </summary>
        public string NationalCode
        {
            get { return MetadataAdapter.GetServerProperty("NationalCode"); }
            set { MetadataAdapter.SetServerProperty("NationalCode", value); }
        }

        /// <summary>
        /// Gets or sets the AssociatedChangeProposals metadata of a document.
        /// </summary>
        public ChangeProposal AssociatedChangeProposals
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.SetAssociatedChangeProposals(value); }
        }

        /// <summary>
        /// Gets or sets the Movements metadata of a document.
        /// </summary>
        public ChangeProposal Movements
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.SetMovements(value); }
        }

        /// <summary>
        /// Gets or sets the TotalPages metadata of a document.
        /// </summary>
        public int TotalPages
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.UpdatePageCount(); }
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
