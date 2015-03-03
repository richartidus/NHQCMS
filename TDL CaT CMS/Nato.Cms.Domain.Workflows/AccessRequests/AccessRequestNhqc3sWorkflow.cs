using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Work flow for dealing with access requests for standard users.
    /// </summary>
    public class AccessRequestNhqc3sWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Creates a new work flow to handle access requests for NHQC3S users.
        /// </summary>
        /// <param name="rankTitleRepository">Repository to access rank/title data.</param>
        /// <param name="participatingEntityRepository">Repository to access participating entity data.</param>
        /// <param name="userRepository">Repository to access user data.</param>
        /// <param name="accountRepository">Repository to access account data.</param>
        /// <param name="notificationRepository">Repository to access notification data.</param>
        /// <param name="groupRepository">Repository to access group data.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestNhqc3sWorkflow(INatoRankTitleRepository rankTitleRepository,
            IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository,
            INotificationRepository notificationRepository,
            IGroupRepository groupRepository, IUrlService urlService, IMailHandler mailHandler,
            Account account = null)
            : base(
                rankTitleRepository, participatingEntityRepository, userRepository, accountRepository,
                notificationRepository, groupRepository, urlService, mailHandler, account) { }

        public override void CreateRequest(IAccessRequest request)
        {
            throw new NotImplementedException();
        }

        public override void NotifySubmission()
        {
            throw new NotImplementedException();
        }

        public override void Approve(User invoker, Account.Roles actualRole)
        {
            throw new NotImplementedException();
        }

        public override void Activate(User invoker, Account.Roles? actualRole = null)
        {
            throw new NotImplementedException();
        }
    }
}
