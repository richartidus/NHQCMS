using System;
using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Helpers
{
    public class SharePointDocumentHelper
    {
        private Document m_document;

        private ClientContext m_sharePointContext;

        private UnitOfWork m_unitOfWork;

        public SharePointDocumentHelper(Document document, UnitOfWork unitOfWork, ClientContext sharePointContext)
        {
            if (document == null)
            {
                throw new ArgumentNullException("document", "Document cannot be null");
            }

            if (unitOfWork == null)
            {
                throw new ArgumentNullException("unitOfWork", "UnitOfWork");
            }

            if (sharePointContext == null)
            {
                throw new ArgumentNullException("sharePointContext", "SharePointContext Contact");
            }

            m_document = document;
            m_unitOfWork = unitOfWork;
            m_sharePointContext = sharePointContext;
        }

        /// <summary>
        /// Returns a boolean value as to whether the document is checked out to the user
        /// </summary>
        /// <param name="membershipService">Membership service to retieve users for </param>
        /// <param name="profileService">The profile service for a user</param>
        /// <param name="logger">The Logger, used to log messages </param>
        /// <returns></returns>
        public bool DocumentIsCheckedOutToUser(
            IMembershipService membershipService,
            IProfileService profileService,
            ILogger logger,
            User user)
        {
            var returnValue = false;
            var documentLoader = new DocumentLoader(m_sharePointContext, m_unitOfWork, logger);
            var latestRevision = m_document.GetLatestCreatedRevision();
            try
            {
                if (latestRevision != null)
                {
                    var revisionSharePointFile = documentLoader.GetRevisionSharePointFile(latestRevision);
                    var checkedOutSharePointUser = revisionSharePointFile.CheckedOutByUser;
                    m_sharePointContext.Load(checkedOutSharePointUser);
                    m_sharePointContext.ExecuteQuery();
                    var checkedOutCmsUser = m_unitOfWork.GetRepository<User>()
                        .Get(userEntity => string.Equals(userEntity.Email, checkedOutSharePointUser.Email, StringComparison.InvariantCultureIgnoreCase))
                        .Single();

                    returnValue = checkedOutCmsUser != null && checkedOutCmsUser.Id == user.Id;
                }
            }
            catch (ServerException)
            {
            }
            catch (ServerObjectNullReferenceException)
            {
            }

            return returnValue;
        }
    }
}
