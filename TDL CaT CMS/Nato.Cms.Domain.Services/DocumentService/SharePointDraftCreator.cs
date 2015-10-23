using System;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using CmsGroup = Nato.Cms.Models.Domain.Group;
using SharePointFile = Microsoft.SharePoint.Client.File;
using CmsUser = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Creates & stores draft documents within SharePoint.
    /// </summary>
    public class SharePointDraftCreator
    {
        /// <summary>
        /// SharePoint context to use for SharePoint communications.
        /// </summary>
        private readonly ClientContext m_context;

        private readonly Revision m_revision;

        /// <summary>
        /// Stream of the draft to store in the SharePoint library.
        /// </summary>
        private readonly Stream m_stream;

        /// <summary>
        /// The owner of the draft document.
        /// </summary>
        private readonly DocumentOwner m_documentOwner;

        /// <summary>
        /// The group the draft document belongs to.
        /// </summary>
        private readonly CmsGroup m_targetGroup;

        /// <summary>
        /// The file name to use when storing the file within SharePoint.
        /// </summary>
        private readonly string m_fileName;

        /// <summary>
        /// Creates a new creator for storing draft documents within SharePoint.
        /// </summary>
        /// <param name="context">SharePoint context to use when working with SharePoint.</param>
        /// <param name="revision">The document revision of the draft to be stored.</param>
        /// <param name="stream">Stream containing the file content of the draft.</param>
        /// <param name="fileType">The file type of the file for the revision.</param>
        public SharePointDraftCreator(ClientContext context, Revision revision, Stream stream, FileType fileType)
        {
            m_context = context;
            m_revision = revision;
            m_stream = stream;

            m_documentOwner = revision.Document.Originator;

            m_targetGroup = revision.Meeting.Group;

            if (revision.File != null)
            {
                m_fileName = revision.File.FullFileName;
            }
            else
            {
                m_fileName = string.Format("{0}.{1}", revision.DocumentNumberForRevision,fileType.Extension);
            }
        }

        /// <summary>
        /// Saves the draft this object represents to the relevant SharePoint list and checks it out to the
        /// context user.
        /// </summary>
        public void SaveDraftAndCheckIn(string message)
        {
            var sharePointFile = SaveDraft();

            sharePointFile.CheckIn(message, CheckinType.MinorCheckIn);
            m_context.ExecuteQuery();
        }

        public SharePointFile SaveDraft()
        {
            var draftsList = GetDraftDocumentRevisionsList();

            var sharePointFileHandler = new SharePointFileHandler(m_context);
            var sharePointFile = sharePointFileHandler.StoreFileInList(draftsList, m_fileName, m_stream);

            var fields = sharePointFile.ListItemAllFields;
            fields["ContentTypeId"] = m_revision.Document.SharePointContentType.GetId();
            fields["Classification"] = m_revision.Classification.Name;
            if (!string.Equals(m_revision.Releasability.DisplayName, Releasability.NONE_RELEASABILITY_NAME, StringComparison.OrdinalIgnoreCase))
            {
                fields["Releasability"] = string.Format("Releasable to {0}", m_revision.Releasability.DisplayName);
            }
            fields["DocumentDate"]   = DateTime.Now.ToString("u");
            fields["DocumentNumber"] = m_revision.DocumentNumberForRevision;
            fields["Meeting"]        = m_revision.Meeting.Number;
            fields["Revision"]       = m_revision.RevisionNumber;
            fields["Originator"]     = m_documentOwner.Abbreviation;
            fields["DocumentGroup"]  = m_revision.Meeting.Group.DocumentPrefix;
            fields["Title"]          = m_revision.Document.Title;

            var changeProposal = m_revision.Document as ChangeProposal;
            if (changeProposal != null)
            {
                fields["ConfigurationItemVersion"] = changeProposal.ConfigurationItem.Name;
                fields["CoordinatedImplementation"] = changeProposal.CoordinatedImplementationRequired.ToString().ToLower();
            }

            fields.Update();
            m_context.ExecuteQuery();

            sharePointFile.CheckOut();
            m_context.ExecuteQuery();

            return sharePointFile;
        }

        /// <summary>
        /// Gets the list that stores draft documents for the document owner and group.
        /// </summary>
        /// <returns>List for draft documents owned by the owner and targets the document group.</returns>
        private List GetDraftDocumentRevisionsList()
        {
            var containerWebs = m_context.Web.Webs;
            m_context.Load(containerWebs);
            m_context.ExecuteQuery();

            var containerWeb = containerWebs.First(web =>
                web.Title == GetOwnerTypeContainerSiteTitle(m_documentOwner.GetType()));

            m_context.Load(containerWeb, web => web.Webs);
            m_context.ExecuteQuery();

            var ownerWeb = containerWeb.Webs.First(web => web.Title == m_documentOwner.Name);
            m_context.Load(ownerWeb, web => web.Lists);
            m_context.ExecuteQuery();

            var draftsList = ownerWeb.Lists.FirstOrDefault(web => web.Title == GetDraftListTitle());
            if (draftsList == null)
            {
                draftsList = CreateDraftDocumentList(ownerWeb);
            }

            return draftsList;
        }

        /// <summary>
        /// Gets the title of the draft revisions list for the group the document belongs to.
        /// </summary>
        /// <returns></returns>
        private string GetDraftListTitle()
        {
            const string DRAFT_LIBRARY_SUFFIX = "Drafts";

            return string.Format("{0} {1}", m_targetGroup.Name, DRAFT_LIBRARY_SUFFIX);
        }

        /// <summary>
        /// Creates a draft document revisions list in SharePoint for the group the document targets.
        /// </summary>
        /// <param name="ownerWeb">The Web to create the draft document list in.</param>
        /// <returns>The created list.</returns>
        private List CreateDraftDocumentList(Web ownerWeb)
        {
            const string DOCUMENT_REVISION_LIST_FEATURE_ID = "851133EC-6716-42B2-98C1-33C4A0A6F7E4";
            const int DOCUMENT_REVISION_LIST_TEMPLATE_TYPE = 15001;

            var draftsListTitle = GetDraftListTitle();
            var listUrl = SharePointHelper.GetUrlOfString(draftsListTitle);

            var listCreationInformation = new ListCreationInformation
            {
                Title = draftsListTitle,
                Description = string.Format("Drafts for {0}.", m_targetGroup.Name),
                Url = listUrl,
                TemplateFeatureId = Guid.Parse(DOCUMENT_REVISION_LIST_FEATURE_ID),
                TemplateType = DOCUMENT_REVISION_LIST_TEMPLATE_TYPE
            };

            var createdList = ownerWeb.Lists.Add(listCreationInformation);
            m_context.ExecuteQuery();

            return createdList;
        }

        /// <summary>
        /// Gets the title of the container site for the passed document owner type.
        /// </summary>
        /// <param name="ownerType">Type of owner to get the SharePoint site title of.</param>
        /// <returns>The title of the container site for the document owner type.</returns>
        public static string GetOwnerTypeContainerSiteTitle(Type ownerType)
        {
            if (ownerType == typeof(Nation) || ownerType.BaseType == typeof(Nation))
            {
                return "Nations";
            }
            if (ownerType == typeof(SupportStaff) || ownerType.BaseType == typeof(SupportStaff))
            {
                return "Support Staffs";
            }
            if (ownerType == typeof(NatoBody) || ownerType.BaseType == typeof(NatoBody))
            {
                return "NATO Bodies";
            }

            throw new NotImplementedException("Passed DocumentOwner type is not implemented.");
        }
    }
}
