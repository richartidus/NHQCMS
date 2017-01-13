using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;
using Nato.Cms.Domain.Services.DocumentService.Metadata.Handlers;

namespace Nato.Cms.Domain.Services.DocumentService.Metadata.Adapters
{
    /// <summary>
    /// Common logic shared between OpenXML metadata adapters.
    /// </summary>
    /// <typeparam name="TOpenXmlPackage">Type of <see cref="OpenXmlPackage"/> being worked on.</typeparam>
    internal abstract class CommonOpenXmlAdapter<TOpenXmlPackage>
        where TOpenXmlPackage : OpenXmlPackage
    {
        /// <summary>
        /// <see cref="CustomXmlPart"/> of the package containing SharePoint server properties.
        /// </summary>
        private readonly CustomXmlPart _serverPropertiesPart;

        /// <summary>
        /// SharePoint server properties of the package.
        /// </summary>
        private readonly XDocumentElementDictionary _serverProperties;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonOpenXmlAdapter{TOpenXmlPackage}"/> class.
        /// </summary>
        /// <param name="package"><see cref="OpenXmlPackage"/> containing metadata to update.</param>
        protected CommonOpenXmlAdapter(TOpenXmlPackage package)
        {
            Package = package;

            const string officeServerPropertiesXmlNamespace =
                "http://schemas.microsoft.com/office/2006/metadata/properties";

            _serverPropertiesPart = GetServerPropertiesXmlPart();
            _serverProperties = new XDocumentElementDictionary(XDocument.Load(_serverPropertiesPart.GetStream()));
        }

        /// <summary>
        /// Gets the <see cref="OpenXmlPackage"/> being worked with.
        /// </summary>
        protected TOpenXmlPackage Package { get; }

        /// <summary>
        /// Gets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <returns>Value of requested property.</returns>
        /// <remarks>
        /// Server properties are the metadata values shown in SharePoint libraries and within the File menu of Office
        /// applications.
        /// </remarks>
        public string GetServerProperty(string property)
        {
            return _serverProperties[property];
        }

        /// <summary>
        /// Sets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <param name="value">New value for the property.</param>
        /// <remarks>
        /// Server properties are the metadata values shown in SharePoint libraries and within the File menu of Office
        /// applications.
        /// </remarks>
        public void SetServerProperty(string property, string value)
        {
            _serverProperties[property] = value;
        }

        public string GetTitle()
        {
            return Package.PackageProperties.Title.GetWhitespaceAsNull();
        }

        public virtual void SetTitle(string title)
        {
            Package.PackageProperties.Title = title;
        }

        public virtual void SetDocumentNumber(string documentNumber)
        {
            SetServerProperty("DocumentNumber", documentNumber);
        }

        public string GetClassificiation()
        {
            return GetServerProperty("Classification");
        }

        public virtual void SetClassification(string classification)
        {
            SetServerProperty("Classification", classification);
        }

        public string GetReleasability()
        {
            return GetServerProperty("Releasability");
        }

        public virtual void SetReleasability(string releasability)
        {
            SetServerProperty("Releasability", releasability);
        }

        public virtual void SetDocumentDate(DateTime dateTime)
        {
            SetServerProperty("DocumentDate", dateTime.ToString("s") + "Z");
        }

        /// <summary>
        /// Saves server property changes to the packages <see cref="PackageCustomXmlParts"/>.
        /// </summary>
        /// <remarks>Must be called after changing any metadata properties.</remarks>
        public void CommitChangesAndClose()
        {
            _serverProperties.Save(_serverPropertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));
            Package.Close();
        }

        private CustomXmlPart GetServerPropertiesXmlPart()
        {
            foreach (var packagePart in Package.Parts.Select(package => package.OpenXmlPart))
            {
                try
                {
                    return packagePart.GetPartsOfType<CustomXmlPart>().GetCustomXmlPartByNamespace(
                        "http://schemas.microsoft.com/office/2006/metadata/properties");
                }
                catch (CustomXmlPartNotFoundException)
                {
                }
            }

            throw new Exception();
        }
    }
}
