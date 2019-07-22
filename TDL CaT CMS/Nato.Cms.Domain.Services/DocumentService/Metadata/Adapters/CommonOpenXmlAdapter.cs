using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml;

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
        /// Gets or sets a value indicating whether the draft is an existing draft.
        /// </summary>
        public bool IsExistingDraft { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommonOpenXmlAdapter{TOpenXmlPackage}"/> class.
        /// </summary>
        /// <param name="package"><see cref="OpenXmlPackage"/> containing metadata to update.</param>
        protected CommonOpenXmlAdapter(TOpenXmlPackage package)
        {
            Package = package;

            // Load server properties from package.
            _serverPropertiesPart = GetServerPropertiesXmlPart();
            _serverProperties = new XDocumentElementDictionary(XDocument.Load(_serverPropertiesPart.GetStream()));
        }

        /// <summary>
        /// Gets the <see cref="OpenXmlPackage"/> being worked on.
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

        /// <summary>
        /// Gets the Title metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        public string GetTitle()
        {
            return Package.PackageProperties.Title.GetWhitespaceAsNull();
        }

        /// <summary>
        /// Sets the Title metadata.
        /// </summary>
        /// <param name="title">New value for the metadata.</param>
        public virtual void SetTitle(string title)
        {
            Package.PackageProperties.Title = title;
        }

        /// <summary>
        /// Sets the DocumentNumber metadata.
        /// </summary>
        /// <param name="documentNumber">New value for the metadata.</param>
        public virtual void SetDocumentNumber(string documentNumber)
        {
            SetServerProperty("DocumentNumber", documentNumber);
        }

        /// <summary>
        /// Gets the Classification metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        public string GetClassification()
        {
            return GetServerProperty("Classification");
        }

        /// <summary>
        /// Sets the Classification metadata.
        /// </summary>
        /// <param name="classification">New value for the metadata.</param>
        public virtual void SetClassification(string classification)
        {
            SetServerProperty("Classification", classification);
        }

        /// <summary>
        /// Gets the Releasability metadata.
        /// </summary>
        /// <returns>Value of the metadata.</returns>
        public string GetReleasability()
        {
            return GetServerProperty("Releasability");
        }

        /// <summary>
        /// Sets the Releasability metadata.
        /// </summary>
        /// <param name="releasability">New value for the metadata.</param>
        public virtual void SetReleasability(string releasability)
        {
            SetServerProperty("Releasability", releasability);
        }

        /// <summary>
        /// Sets the DocumentDate metadata.
        /// </summary>
        /// <param name="date">New value for the metadata.</param>
        public virtual void SetDocumentDate(DateTime date)
        {
            SetServerProperty("DocumentDate", date.ToString("s") + "Z");
        }

        /// <summary>
        /// Sets the Created metadata.
        /// </summary>
        public virtual void SetCreatedDate(DateTime date)
        {
            if (!IsExistingDraft)
            {
                Package.PackageProperties.Created = date;
            }
        }

        /// <summary>
        /// Saves server property changes to the package and then closes the package.
        /// </summary>
        /// <remarks>Must be called after changing all metadata properties.</remarks>
        public void CommitChangesAndClose()
        {
            _serverProperties.Save(_serverPropertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));
            Package.Close();
        }

        /// <summary>
        /// Gets the <see cref="CustomXmlPart"/> containing the SharePoint server properties.
        /// </summary>
        /// <returns>SharePoint server properties part.</returns>
        private CustomXmlPart GetServerPropertiesXmlPart()
        {
            const string officeServerPropertiesXmlNamespace =
                "http://schemas.microsoft.com/office/2006/metadata/properties";

            // Loop through each XML part in the package to find the server properties part.
            foreach (var packagePart in Package.Parts.Select(package => package.OpenXmlPart))
            {
                try
                {
                    // Return when part is found to prevent unnecessary searching.
                    return packagePart
                        .GetPartsOfType<CustomXmlPart>()
                        .GetCustomXmlPartByNamespace(officeServerPropertiesXmlNamespace);
                }
                catch (CustomXmlPartNotFoundException)
                {
                    // Expected, thrown when a package part does not contain the server properties part.
                }
            }

            // If here the server properties part does not exist in any of the package's parts.
            throw new CustomXmlPartNotFoundException("Could not find server properties XML part.");
        }
    }
}
