using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    public class InvalidAccountStatusException : Exception
    {
        /// <summary>
        /// Exception thrown when an account is not the correct status for the action being performed.
        /// </summary>
        public InvalidAccountStatusException(string message) : base(message) { }
    }

    public class NoNotificationUsersException : Exception
    {
        /// <summary>
        /// Exception thrown if there are no users to notify.
        /// </summary>
        public NoNotificationUsersException(string message) : base(message) { }
    }

    /// <summary>
    /// Base work flow that contains common logic to all work flows.
    /// </summary>
    public abstract class AccessRequestBaseWorkflow : IAccessRequestWorkflow
    {
        /// <summary>
        /// The account that belongs to the access request.
        /// </summary>
        protected Account Account;

        /// <summary>
        /// The user that the access request is for.
        /// </summary>
        protected User User;

        /// <summary>
        /// Repository to access Rank/Title data.
        /// </summary>
        protected readonly INatoRankTitleRepository RankTitleRepository;

        /// <summary>
        /// Repository to access Participating Entities data.
        /// </summary>
        protected readonly IParticipatingEntityRepository ParticipatingEntityRepository;

        /// <summary>
        /// Repository to access user data.
        /// </summary>
        protected readonly IUserRepository UserRepository;

        /// <summary>
        /// Repository to access account data.
        /// </summary>
        protected readonly IAccountRepository AccountRepository;

        /// <summary>
        /// Repository to access group data.
        /// </summary>
        protected readonly IGroupRepository GroupRepository;

        /// <summary>
        /// Repository to access notification data.
        /// </summary>
        protected readonly INotificationRepository NotificationRepository;

        /// <summary>
        /// Service for working with URLs.
        /// </summary>
        protected readonly IUrlService UrlService;

        /// <summary>
        /// Handler to use to send mail messages.
        /// </summary>
        protected readonly IMailHandler MailHandler;

        /// <summary>
        /// Creates a new work flow to handle access requests.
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
        protected AccessRequestBaseWorkflow(INatoRankTitleRepository rankTitleRepository,
            IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository,
            INotificationRepository notificationRepository,
            IGroupRepository groupRepository, IUrlService urlService, IMailHandler mailHandler,
            Account account = null)
        {
            RankTitleRepository = rankTitleRepository;
            ParticipatingEntityRepository = participatingEntityRepository;
            UserRepository = userRepository;
            AccountRepository = accountRepository;
            NotificationRepository = notificationRepository;
            GroupRepository = groupRepository;
            UrlService = urlService;
            MailHandler = mailHandler;

            if (account != null)
            {
                Account = account;
                User = Account.User;
            }
        }

        /// <summary>
        /// Stores an access request in the database ready for approval.
        /// </summary>
        /// <param name="request">The access request to be stored.</param>
        public abstract void CreateRequest(IAccessRequest request);

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        public abstract void NotifySubmission();

        /// <summary>
        /// Marks an account as approved by heads of delegation, sets status to awaiting manager activation and notifies managers.
        /// </summary>
        /// <param name="invoker">The user performing the approval.</param>
        /// <param name="actualRole">The actual role of the access request.</param>
        public abstract void Approve(User invoker, Account.Roles actualRole);

        /// <summary>
        /// Activates a users account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        public abstract void Activate(User invoker, Account.Roles? actualRole = null);
    }
}
