using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Loads files from SharePoint.
    /// </summary>
    public class DocumentLoader
    {
        /// <summary>
        /// The SharePoint context to use for SP operations.
        /// </summary>
        private readonly ClientContext m_context;

        /// <summary>
        /// Creates a new instance of DocumentLoader.
        /// </summary>
        /// <param name="context">The SharePoint context to use for SP operations.</param>
        public DocumentLoader(ClientContext context)
        {
            m_context = context;
        }

        public File GetRevisionSharePointFile(Revision revision)
        {
            if (revision.File == null)
            {
                throw new RevisionFileNotFoundException("Revision does not contain a File.");
            }

            m_context.Load(m_context.Web);
            m_context.ExecuteQuery();

            var documentOwner = revision.Document.Originator;

            var fileUrl = string.Format("{0}/{1}/{2}/{3}/{4}",
                m_context.Web.ServerRelativeUrl,
                SharePointDraftCreator.GetOwnerTypeContainerSiteTitle(documentOwner.GetType().BaseType),
                SharePointHelper.GetUrlOfString(documentOwner.Name),
                SharePointHelper.GetUrlOfString(revision.Meeting.Group.Name + " Drafts"),
                SharePointHelper.GetUrlOfString(revision.File.FullFileName));
            var file = m_context.Web.GetFileByServerRelativeUrl(fileUrl);
            m_context.Load(file);
            m_context.ExecuteQuery();

            return file;
        }
    }
}
