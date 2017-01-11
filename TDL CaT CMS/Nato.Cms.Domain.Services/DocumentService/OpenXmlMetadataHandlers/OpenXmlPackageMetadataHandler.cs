using System;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Handler for managing metadata stored within an <see cref="OpenXmlPackage"/>.
    /// </summary>
    internal abstract class OpenXmlPackageMetadataHandler<T> where T : OpenXmlPackage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OpenXmlPackageMetadataHandler"/> class.
        /// </summary>
        protected OpenXmlPackageMetadataHandler(IOpenXmlMetadataAdapter<T> metadataAdapter)
        {
            MetadataAdapter = metadataAdapter;
        }

        protected IOpenXmlMetadataAdapter<T> MetadataAdapter { get; }

        public T UnderylingPackage
        {
            get { return MetadataAdapter.UnderlyingPackage; }
        }

        /// <summary>
        /// Gets or sets the title of the document.
        /// </summary>
        /// <remarks>
        /// Abstract since Title is stored in OpenXML package properties, and the property is accessed differently
        /// depending on the type of document (Wordprocessing, Presentation etc.)
        /// </remarks>
        public string Title
        {
            get { return MetadataAdapter.GetTitle(); }
            set { MetadataAdapter.SetTitle(value); }
        }

        /// <summary>
        /// Gets or sets the Classification server property of the document.
        /// </summary>
        public string Classification
        {
            get { return MetadataAdapter.GetServerProperty("Classification"); }
            set { MetadataAdapter.SetServerProperty("Classification", value); }
        }

        /// <summary>
        /// Gets or sets the Releasability server property of the document.
        /// </summary>
        public string Releasability
        {
            get { return MetadataAdapter.GetServerProperty("Releasability"); }
            set { MetadataAdapter.SetServerProperty("Releasability", value); }
        }

        /// <summary>
        /// Gets or sets the DocumentDate server property of the document.
        /// </summary>
        public virtual DateTime DocumentDate
        {
            get { return DateTime.Parse(MetadataAdapter.GetServerProperty("DocumentDate")); }
            set { MetadataAdapter.SetServerProperty("DocumentDate", value.ToString("s") + "Z"); }
        }

        public void CommitChanges()
        {
            MetadataAdapter.CommitChangesAndClose();
        }
    }
}
