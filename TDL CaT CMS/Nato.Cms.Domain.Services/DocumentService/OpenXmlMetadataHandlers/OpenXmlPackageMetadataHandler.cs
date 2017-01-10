using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers
{
    /// <summary>
    /// Handler for managing metadata stored within an <see cref="OpenXmlPackage"/>.
    /// </summary>
    internal abstract class OpenXmlPackageMetadataHandler
    {
        /// <summary>
        /// <see cref="Stream"/> containing <see cref="OpenXmlPackage"/>.
        /// </summary>
        private readonly Stream _packageStream;

        /// <summary>
        /// <see cref="File"/> associated with <see cref="OpenXmlPackage"/>.
        /// </summary>
        private readonly File _sharePointFile;

        /// <summary>
        /// <see cref="CustomXmlPart"/> of the package containing the server properties.
        /// </summary>
        private CustomXmlPart _serverPropertiesPart;

        /// <summary>
        /// Member variable for <see cref="ServerProperties"/>.
        /// </summary>
        private XDocumentElementDictionary _serverProperties;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenXmlPackageMetadataHandler"/> class.
        /// </summary>
        /// <param name="stream">Steam containing <see cref="OpenXmlPackage"/>.</param>
        /// <param name="file">SharePoint <see cref="File"/> associated with the package.</param>
        protected OpenXmlPackageMetadataHandler(Stream stream, File file)
        {
            _packageStream = stream;
            _sharePointFile = file;
        }

        /// <summary>
        /// Gets or sets the title of the document.
        /// </summary>
        /// <remarks>
        /// Abstract since Title is stored in OpenXML package properties, and the property is accessed differently
        /// depending on the type of document (Wordprocessing, Presentation etc.)
        /// </remarks>
        public abstract string Title { get; set; }

        /// <summary>
        /// Gets or sets the Classification server property of the document.
        /// </summary>
        public string Classification
        {
            get { return ServerProperties["Classification"]; }
            set { ServerProperties["Classification"] = value; }
        }

        /// <summary>
        /// Gets or sets the Releasability server property of the document.
        /// </summary>
        public string Releasability
        {
            get { return ServerProperties["Releasability"]; }
            set { ServerProperties["Releasability"] = value; }
        }

        /// <summary>
        /// Gets or sets the DocumentDate server property of the document.
        /// </summary>
        public virtual DateTime DocumentDate
        {
            get { return DateTime.Parse(ServerProperties["DocumentDate"]); }
            set { ServerProperties["DocumentDate"] = value.ToString("s") + "Z"; }
        }

        /// <summary>
        /// Gets the server properties of the package.
        /// </summary>
        protected XDocumentElementDictionary ServerProperties
        {
            get
            {
                if (_serverProperties == null)
                {
                    LoadServerProperties();
                }

                return _serverProperties;
            }
        }

        /// <summary>
        /// Gets the OpenXML package containing the metadata to manage.
        /// </summary>
        protected abstract OpenXmlPackage OpenXmlPackage { get; }

        /// <summary>
        /// Gets the <see cref="CustomXmlPart"/> elements in <see cref="OpenXmlPackage"/>.
        /// </summary>
        protected abstract IEnumerable<CustomXmlPart> PackageCustomXmlParts { get; }

        /// <summary>
        /// Saves server property changes to the packages <see cref="PackageCustomXmlParts"/>.
        /// </summary>
        /// <remarks>Must be called after changing any metadata properties.</remarks>
        public void CommitChanges()
        {
            ServerProperties.Save(_serverPropertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));
            OpenXmlPackage.Close();

            if (_sharePointFile != null)
            {
                _packageStream.Position = 0;
                var fileSaveInformation = new FileSaveBinaryInformation { ContentStream = _packageStream };
                _sharePointFile.SaveBinary(fileSaveInformation);
                _sharePointFile.Context.ExecuteQuery();
            }
        }

        /// <summary>
        /// Loads the backing variables used by <see cref="ServerProperties"/>.
        /// </summary>
        private void LoadServerProperties()
        {
            const string officeServerPropertiesXmlNamespace =
                "http://schemas.microsoft.com/office/2006/metadata/properties";

            _serverPropertiesPart = PackageCustomXmlParts.GetCustomXmlPartByNamespace(officeServerPropertiesXmlNamespace);
            _serverProperties = new XDocumentElementDictionary(XDocument.Load(_serverPropertiesPart.GetStream()));
        }
    }
}
