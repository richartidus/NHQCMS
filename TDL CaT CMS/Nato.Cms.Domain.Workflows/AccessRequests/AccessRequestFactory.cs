using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Factory for getting the appropriate work flows for passed access requests.
    /// </summary>
    public static class AccessRequestFactory
    {
        /// <summary>
        /// Returns an appropriate work flow for the passed user type.
        /// </summary>
        /// <param name="request">The access request to use to determine the required work flow.</param>
        /// <param name="rankTitleRepository">Repository for working with ranks and titles.</param>
        /// <param name="documentOwnerRepository">Repository for working with participating entities.</param>
        /// <param name="userRepository">Repository for working with users.</param>
        /// <param name="accountRepository">Repository for working with accounts.</param>
        /// <param name="notificationRepository">Repository for working with notifications.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <param name="groupRepository">Repository for working with groups.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public static IAccessRequestWorkflow GetWorkflowFromAccessRequest(IAccessRequest request,
             GenericRepository<NatoRankTitle>  rankTitleRepository, GenericRepository<DocumentOwner>documentOwnerRepository,
            GenericRepository<User> userRepository, GenericRepository<Account> accountRepository,
            GenericRepository<Notification> notificationRepository, GenericRepository<Group> groupRepository,
            IUrlService urlService, IMailHandler mailHandler)
        {
            return GetWorkflow(request.Status, request.OrganisationId,
                rankTitleRepository, documentOwnerRepository,
                userRepository, accountRepository,
                notificationRepository, groupRepository, urlService,
                mailHandler);
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed account.
        /// </summary>
        /// <param name="account">The account to get the work flow for.</param>
        /// <param name="rankTitleRepository">Repository for working with ranks and titles.</param>
        /// <param name="documentOwnerRepository">Repository for working with participating entities.</param>
        /// <param name="userRepository">Repository for working with users.</param>
        /// <param name="accountRepository">Repository for working with accounts.</param>
        /// <param name="notificationRepository">Repository for working with notifications.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <param name="groupRepository">Repository for working with groups.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public static IAccessRequestWorkflow GetWorkflowForAccount(Account account,
            GenericRepository<NatoRankTitle> rankTitleRepository, GenericRepository<DocumentOwner> documentOwnerRepository,
            GenericRepository<User> userRepository, GenericRepository<Account>  accountRepository,
            GenericRepository<Notification> notificationRepository, GenericRepository<Group> groupRepository,
            IUrlService urlService, IMailHandler mailHandler)
        {
            var organisationId = default(int);

            if (account.Role == Account.Roles.Manager
                && account.Group.SupportStaff != null)
            {
                organisationId = (int) User.NatoOrganisations.NHQC3S;
            }

            return GetWorkflow(account.User.Status, organisationId,
                rankTitleRepository, documentOwnerRepository,
                userRepository, accountRepository,
                notificationRepository, groupRepository, urlService,
                mailHandler, account);
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed user type. Optionally gets a work flow for an account.
        /// </summary>
        /// <param name="status">The status the user belongs to (e.g. NATO, Industry, Government etc.).</param>
        /// <param name="organisationId">The ID of the NATO organisation the request is for (or null for a non-NATO status).</param>
        /// <param name="rankTitleRepository">Repository for working with ranks and titles.</param>
        /// <param name="documentOwnerRepository">Repository for working with participating entities.</param>
        /// <param name="userRepository">Repository for working with users.</param>
        /// <param name="accountRepository">Repository for working with accounts.</param>
        /// <param name="notificationRepository">Repository for working with notifications.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <param name="groupRepository">Repository for working with groups.</param>
        /// <param name="account">The account to get the work flow for. Null for a new access request work flow.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        private static IAccessRequestWorkflow GetWorkflow(User.Statuses? status, int? organisationId,
            GenericRepository<NatoRankTitle> rankTitleRepository, GenericRepository<DocumentOwner> documentOwnerRepository,
            GenericRepository<User> userRepository, GenericRepository<Account> accountRepository,
            GenericRepository<Notification> notificationRepository, GenericRepository<Group> groupRepository,
            IUrlService urlService, IMailHandler mailHandler, Account account = null)
        {
            var workflow = default(IAccessRequestWorkflow);

            if (status == User.Statuses.NATO && organisationId == (int)User.NatoOrganisations.NHQC3S)
            {
                workflow = new AccessRequestNhqc3sWorkflow(rankTitleRepository, documentOwnerRepository,
                    userRepository, accountRepository, notificationRepository, groupRepository, urlService,
                    mailHandler, account);
            }
            else if (status == User.Statuses.NATO)
            {
                throw new NotImplementedException("Non NHQC3S agencies are not yet implemented.");
            }
            else
            {
                workflow = new AccessRequestUserHodWorkflow(rankTitleRepository, documentOwnerRepository,
                    userRepository, accountRepository, notificationRepository, groupRepository, urlService,
                    mailHandler, account);
            }

            return workflow;
        }
    }
}
