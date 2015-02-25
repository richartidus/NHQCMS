using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Exception thrown when no user type is specified in an access request.
    /// </summary>
    public class NoUserTypeException : Exception
    {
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
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public static IAccessRequestWorkflow GetWorkflowFromUserType(Account.Roles? userType,
            INatoRankTitleRepository rankTitleRepository, IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository, INotificationRepository notificationRepository, IGroupRepository groupRepository, IUrlService urlService, IMailHandler mailHandler)
        {
            var workflow = default(IAccessRequestWorkflow);

            switch (userType)
            {
                case Account.Roles.User:
                    workflow = new AccessRequestUserWorkflow(rankTitleRepository, participatingEntityRepository, userRepository, accountRepository, notificationRepository, groupRepository, urlService, mailHandler);
                    break;
                default:
                    throw new NoUserTypeException("User type is invalid.");
            }

            return workflow;
        }
    }
}
