using DocumentFormat.OpenXml.Packaging;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters
{
    /// <summary>
    /// Interface for adapters that work with OpenXML metadata.
    /// </summary>
    internal interface IOpenXmlMetadataAdapter<T>
        where T : OpenXmlPackage
    {
        T UnderlyingPackage { get; }

        /// <summary>
        /// Gets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <returns>Value of requested property.</returns>
        /// <remarks>
        /// Server properties are the metadata values shown in SharePoint libraries and within the File menu of Office
        /// applications.
        /// </remarks>
        string GetServerProperty(string property);

        /// <summary>
        /// Sets the value of a SharePoint server property.
        /// </summary>
        /// <param name="property">Name of the property to get the value of.</param>
        /// <param name="value">New value for the property.</param>
        /// <remarks>
        /// Server properties are the metadata values shown in SharePoint libraries and within the File menu of Office
        /// applications.
        /// </remarks>
        void SetServerProperty(string property, string value);

        /// <summary>
        /// Gets the title of the package.
        /// </summary>
        /// <returns>Title of the package.</returns>
        string GetTitle();

        /// <summary>
        /// Sets the title of the package.
        /// </summary>
        /// <param name="title">New title for the package.</param>
        void SetTitle(string title);

        void CommitChangesAndClose();
    }
}
