using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    public class NoUserTypeException : Exception
    {
        /// <summary>
        /// Exception thrown when no user type is specified in an access request.
        /// </summary>
        public NoUserTypeException(string message) : base(message) { }
    }

    /// <summary>
    /// Factory for getting the appropriate work flows for passed access requests.
    /// </summary>
    public static class AccessRequestFactory
    {
        /// <summary>
        /// Returns an appropriate work flow for the passed user type.
        /// </summary>
        /// <param name="userType">The type of user request the work flow is for.</param>
        /// <param name="rankTitleRepository">Repository for working with ranks and titles.</param>
        /// <param name="participatingEntityRepository">Repository for working with participating entities.</param>
        /// <param name="userRepository">Repository for working with users.</param>
        /// <param name="accountRepository">Repository for working with accounts.</param>
        /// <param name="notificationRepository">Repository for working with notifications.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <param name="groupRepository">Repository for working with groups.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public static IAccessRequestWorkflow GetWorkflowForUserType(User.Statuses? status, int? organisationId,
            INatoRankTitleRepository rankTitleRepository, IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository,
            INotificationRepository notificationRepository, IGroupRepository groupRepository,
            IUrlService urlService, IMailHandler mailHandler)
        {
            return GetWorkflow(status, organisationId,
                rankTitleRepository, participatingEntityRepository,
                userRepository, accountRepository,
                notificationRepository, groupRepository, urlService,
                mailHandler);
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed account.
        /// </summary>
        /// <param name="account">The account to get the work flow for.</param>
        /// <param name="rankTitleRepository">Repository for working with ranks and titles.</param>
        /// <param name="participatingEntityRepository">Repository for working with participating entities.</param>
        /// <param name="userRepository">Repository for working with users.</param>
        /// <param name="accountRepository">Repository for working with accounts.</param>
        /// <param name="notificationRepository">Repository for working with notifications.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <param name="groupRepository">Repository for working with groups.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public static IAccessRequestWorkflow GetWorkflowForAccount(Account account,
            INatoRankTitleRepository rankTitleRepository, IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository,
            INotificationRepository notificationRepository, IGroupRepository groupRepository,
            IUrlService urlService, IMailHandler mailHandler)
        {
            var organisationId = default(int);

            if (account.Role == Account.Roles.Manager
                && account.Group.SupportStaff != null)
            {
                organisationId = (int) User.NatoOrganisations.NHQC3S;
            }

            return GetWorkflow(account.User.Status, organisationId,
                rankTitleRepository, participatingEntityRepository,
                userRepository, accountRepository,
                notificationRepository, groupRepository, urlService,
                mailHandler, account);
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed user type. Optionally gets a work flow for an account.
        /// </summary>
        /// <param name="status">The type of user request the work flow is for.</param>
        /// <param name="rankTitleRepository">Repository for working with ranks and titles.</param>
        /// <param name="participatingEntityRepository">Repository for working with participating entities.</param>
        /// <param name="userRepository">Repository for working with users.</param>
        /// <param name="accountRepository">Repository for working with accounts.</param>
        /// <param name="notificationRepository">Repository for working with notifications.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <param name="groupRepository">Repository for working with groups.</param>
        /// <param name="account">The account to get the work flow for. Null for a new access request work flow.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        private static IAccessRequestWorkflow GetWorkflow(User.Statuses? status, int? organisationId,
            INatoRankTitleRepository rankTitleRepository, IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository,
            INotificationRepository notificationRepository, IGroupRepository groupRepository,
            IUrlService urlService, IMailHandler mailHandler, Account account = null)
        {
            var workflow = default(IAccessRequestWorkflow);

            switch (status)
            {
                case User.Statuses.NATO:
                    if (organisationId == (int) User.NatoOrganisations.NHQC3S)
                    {
                        workflow = new AccessRequestNhqc3sWorkflow(rankTitleRepository, participatingEntityRepository,
                            userRepository, accountRepository, notificationRepository, groupRepository, urlService,
                            mailHandler, account);
                    }
                    else
                    {
                        throw new NotImplementedException();
                    }
                    break;
                default:
                    workflow = new AccessRequestUserHodWorkflow(rankTitleRepository, participatingEntityRepository, userRepository, accountRepository, notificationRepository, groupRepository, urlService, mailHandler, account);
                    break;
            }

            return workflow;
        }
    }
}
