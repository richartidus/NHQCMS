using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers.DgwmRevision
{
    /// <summary>
    /// Represents metadata within documents of the AC322 Document content type.
    /// </summary>
    internal class Ac322DocumentMetadata : BaseMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentMetadata"/> class.
        /// </summary>
        /// <param name="metadataAdapter">Adapter to access / update metadata with.</param>
        public Ac322DocumentMetadata(IMetadataAdapter metadataAdapter)
            : base(metadataAdapter)
        {
        }

        /// <summary>
        /// Gets or sets the Ac322DocumentType metadata of a document.
        /// </summary>
        public string Ac322DocumentType
        {
            get { return MetadataAdapter.GetServerProperty("Ac322DocumentType"); }
            set { MetadataAdapter.SetServerProperty("Ac322DocumentType", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentNumbers metadata of a document.
        /// </summary>
        public string DocumentNumbers
        {
            get { return MetadataAdapter.GetServerProperty("DocumentNumbers"); }
            set { MetadataAdapter.SetServerProperty("DocumentNumbers", value); }
        }

        /// <summary>
        /// Gets or sets the GroupIdentification metadata of a document.
        /// </summary>
        public string GroupIdentification
        {
            get { return MetadataAdapter.GetServerProperty("GroupIdentification"); }
            set { MetadataAdapter.SetServerProperty("GroupIdentification", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentSubject metadata of a document.
        /// </summary>
        public string DocumentSubject
        {
            get { return MetadataAdapter.GetServerProperty("DocumentSubject"); }
            set { MetadataAdapter.SetServerProperty("DocumentSubject", value); }
        }

        /// <summary>
        /// Gets or sets the SignatureHeader metadata of a document.
        /// </summary>
        public string SignatureHeader
        {
            get { return MetadataAdapter.GetServerProperty("SignatureHeader"); }
            set { MetadataAdapter.SetServerProperty("SignatureHeader", value); }
        }

        /// <summary>
        /// Gets or sets the SignatureBlock metadata of a document.
        /// </summary>
        public string SignatureBlock
        {
            get { return MetadataAdapter.GetServerProperty("SignatureBlock"); }
            set { MetadataAdapter.SetServerProperty("SignatureBlock", value); }
        }

        /// <summary>
        /// Gets or sets the SignatureBlock1 metadata of a document.
        /// </summary>
        public string SignatureBlock1
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.SetSignatureBlock1(value); }
        }

        /// <summary>
        /// Gets or sets the SignatureBlock2 metadata of a document.
        /// </summary>
        public string SignatureBlock2
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.SetSignatureBlock2(value); }
        }

        /// <summary>
        /// Gets or sets the ActionOfficerName metadata of a document.
        /// </summary>
        public string ActionOfficerName
        {
            get { return MetadataAdapter.GetServerProperty("ActionOfficerName"); }
            set { MetadataAdapter.SetServerProperty("ActionOfficerName", value); }
        }

        /// <summary>
        /// Gets or sets the OriginalLanguage metadata of a document.
        /// </summary>
        public string OriginalLanguage
        {
            get { return MetadataAdapter.GetServerProperty("OriginalLanguage"); }
            set { MetadataAdapter.SetServerProperty("OriginalLanguage", value); }
        }

        /// <summary>
        /// Gets or sets the SilenceProcedure metadata of a document.
        /// </summary>
        public string SilenceProcedure
        {
            get { return MetadataAdapter.GetServerProperty("SilenceProcedure"); }
            set { MetadataAdapter.SetServerProperty("SilenceProcedure", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentNumberSuffix metadata of a document.
        /// </summary>
        public string DocumentNumberSuffix
        {
            get { return MetadataAdapter.GetServerProperty("DocumentNumberSuffix"); }
            set { MetadataAdapter.SetServerProperty("DocumentNumberSuffix", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentReferences metadata of a document.
        /// </summary>
        public Ac322Document DocumentReferences
        {
            get { /*return MetadataAdapter.GetServerProperty("DocumentReferences");*/ throw new NotImplementedException(); }
            set { MetadataAdapter.SetDocumentReferences(value); }
        }

        /// <summary>
        /// Gets or sets the DocumentEnclosures metadata of a document.
        /// </summary>
        public string DocumentEnclosures
        {
            get { return MetadataAdapter.GetServerProperty("DocumentEnclosures"); }
            set { MetadataAdapter.SetServerProperty("DocumentEnclosures", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentAnnexes metadata of a document.
        /// </summary>
        public string DocumentAnnexes
        {
            get { return MetadataAdapter.GetServerProperty("DocumentAnnexes"); }
            set { MetadataAdapter.SetServerProperty("DocumentAnnexes", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentEnclosureAnnex metadata of a document.
        /// </summary>
        public Ac322Document DocumentEnclosureAnnex
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.SetDocumentAnnexesEnclosures(value); }
        }

        /// <summary>
        /// Gets or sets the ImsHeaderLogo metadata of a document.
        /// </summary>
        public ImsHeaderLogo ImsHeaderLogo
        {
            get { throw new NotImplementedException(); }
            set { MetadataAdapter.SetHeaderLogo(value); }
        }
    }
}
