using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using SharePointFile = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Contains common features that all creators use to generate
    /// files from template files stored in SharePoint.
    /// </summary>
    public abstract class TemplateCreatorBase : ITemplateCreator
    {
        /// <summary>
        /// The SharePoint context to use for SharePoint operations.
        /// </summary>
        private readonly ClientContext m_sharePointContext;

        /// <summary>
        /// The content type in SharePoint for the new document.
        /// </summary>
        private readonly string m_sharePointContentTypeId;

        /// <summary>
        /// Model defining the data the document should be created with.
        /// </summary>
        protected readonly Document Document;

        /// <summary>
        /// The file extension to use in file names of generated streams.
        /// </summary>
        protected abstract string FileExtension { get; }

        /// <summary>
        /// Get a new Document factory.
        /// </summary>
        /// <param name="sharePointContext">The SharePoint context to use in SharePoint operations.</param>
        /// <param name="sharePointContentTypeId">The Content Type of the document within SharePoint.</param>
        /// <param name="document">Data to create the document from.</param>
        protected TemplateCreatorBase(ClientContext sharePointContext, string sharePointContentTypeId, Document document)
        {
            m_sharePointContext = sharePointContext;
            m_sharePointContentTypeId = sharePointContentTypeId;
            Document = document;
        }

        /// <summary>
        /// Gets the template file to use from the SharePoint server.
        /// </summary>
        /// <returns>Stream containing template file from SharePoint.</returns>
        protected Stream GetTemplate()
        {
            var localStream = new MemoryStream();

            var sharePointStream = SharePointFile.OpenBinaryDirect(m_sharePointContext, GetTemplateRelativeUrl()).Stream;
            sharePointStream.CopyTo(localStream);

            return localStream;
        }

        /// <summary>
        /// Gets the URL to the document template file on the SharePoint server.
        /// </summary>
        /// <returns>Relative URL to the document template file on the SharePoint server.</returns>
        private string GetTemplateRelativeUrl()
        {
            var documentContentType = m_sharePointContext.Web.AvailableContentTypes.GetById(m_sharePointContentTypeId);
            m_sharePointContext.Load(documentContentType, type => type.DocumentTemplateUrl);
            m_sharePointContext.ExecuteQuery();

            //Substring removes first '/' to create a relative URL.
            return documentContentType.DocumentTemplateUrl.Substring(1);
        }

        /// <summary>
        /// Closes any opened connections.
        /// </summary>
        public void Dispose()
        {
            m_sharePointContext.Dispose();
        }

        /// <summary>
        /// Generates the file name that should be used for this document.
        /// </summary>
        /// <returns>Filename name based on the document number from the model.</returns>
        public string GenerateFileName()
        {
            return string.Format("{0}.{1}", Document.DocumentNumber, FileExtension);
        }

        /// <summary>
        /// Gets a stream containing a generated document from a template.
        /// </summary>
        /// <returns>Stream containing generated template file.</returns>
        public abstract Stream GenerateStream();
    }
}
