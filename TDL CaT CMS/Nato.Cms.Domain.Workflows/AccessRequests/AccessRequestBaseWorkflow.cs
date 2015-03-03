using System;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services;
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

        /// <summary>
        /// Creates a User object using data in the work flows access request.
        /// </summary>
        /// <returns>User created from access request data.</returns>
        protected User GetUserFromRequest(IAccessRequest request)
        {
            var rankTitleId = GetRankTitleId(request);
            var rankOrTitle = RankTitleRepository.Get(rankTitleId);

            var nationality = ParticipatingEntityRepository.Get<Nation>(request.NationId);
            var country = ParticipatingEntityRepository.Get<Nation>(request.CountryId);

            var userModel = new User
            {
                Status = (User.Statuses)request.Status,
                SubStatus = GetSubStatus(request),

                NatoRankTitle = rankOrTitle,
                LastName = request.LastName,
                FirstName = request.FirstName,
                Nationality = nationality,

                AssociatedBody = GetAssociatedBody(request),
                Organisation = GetOrganisation(request),
                Position = request.Position,

                Email = request.Email,
                AdditionalEmail = request.AdditionalEmail,

                NsnDsn = request.NsnDsn,
                Phone = request.Phone,
                Fax = request.Fax,

                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                AddressLine3 = request.AddressLine3,
                City = request.City,
                State = request.State,
                ZipCode = request.ZipCode,
                Country = country
            };

            return userModel;
        }

        /// <summary>
        /// Gets the RankTitleId from RankId or TitleId, depending on which is not null.
        /// </summary>
        /// <returns>The RankTitleId from the work flows access request.</returns>
        private int GetRankTitleId(IAccessRequest request)
        {
            var rankTitleId = default(int);

            if (request.RankId != null)
            {
                rankTitleId = request.RankId.Value;
            }
            else if (request.TitleId != null)
            {
                rankTitleId = request.TitleId.Value;
            }

            return rankTitleId;
        }

        /// <summary>
        /// Gets the organisation for the access request.
        /// </summary>
        /// <returns>String representation of the organisation in the request.</returns>
        private string GetOrganisation(IAccessRequest request)
        {
            string organisation;

            switch (request.OrganisationId)
            {
                case null: //Not a NATO organisation, use user input.
                    organisation = request.Organisation;
                    break;
                case (int)User.NatoOrganisations.NHQC3S:
                    organisation = GetParticipatingEntityName<SupportStaff>((int)request.AssociatedBodyId);
                    break;
                default: //Non NHQC3S NATO organisation
                    organisation = GetParticipatingEntityName<NatoBody>((int)request.OrganisationId);
                    break;
            }

            return organisation;
        }

        /// <summary>
        /// Gets a support staff name from the database based on the passed ID.
        /// </summary>
        /// <typeparam name="TEntityType">The type of participating entity to get the name of.</typeparam>
        /// <param name="participatingEntityId">Database ID of the support staff group.</param>
        /// <returns>Name of the support staff from the DB.</returns>
        private string GetParticipatingEntityName<TEntityType>(int participatingEntityId) where TEntityType : ParticipatingEntity
        {
            var supportStaffGroup = ParticipatingEntityRepository.Get<TEntityType>(participatingEntityId);
            return supportStaffGroup.Name;
        }

        /// <summary>
        /// Gets the Sub Status value from the work flow request.
        /// </summary>
        /// <returns>Chosen sub status if it is required by status, null otherwise.</returns>
        private User.SubStatuses? GetSubStatus(IAccessRequest request)
        {
            var subStatus = default(User.SubStatuses?);

            if (request.Status == User.Statuses.NATO || request.Status == User.Statuses.Government)
            {
                subStatus = request.SubStatus;
            }

            return subStatus;
        }

        /// <summary>
        /// Gets the associated body from the work flows request.
        /// </summary>
        /// <returns>Associated body if user needed to select one, null otherwise.</returns>
        private ParticipatingEntity GetAssociatedBody(IAccessRequest request)
        {
            var associatedBody = default(ParticipatingEntity);

            if (request.OrganisationId == (int)User.NatoOrganisations.NHQC3S)
            {
                associatedBody = ParticipatingEntityRepository.Get<SupportStaff>((int)request.AssociatedBodyId);
            }
            else if (request.OrganisationId != null
                && request.OrganisationId != (int)User.NatoOrganisations.NHQC3S)
            {
                associatedBody = ParticipatingEntityRepository.Get<NatoBody>((int)request.OrganisationId);
            }

            return associatedBody;
        }

        /// <summary>
        /// Creates a Account object for a standard user using data in the work flows access request.
        /// </summary>
        /// <returns>Account with User role created from access request data.</returns>
        protected Account GetAccountFromRequestAndUser(IAccessRequest request)
        {
            var requestedGroup = default(Group);

            if (RequestIsForSupportStaff(request))
            {
                requestedGroup = GroupRepository.Get(group => group.SupportStaff.Id == request.AssociatedBodyId).First();
            }
            else if (request.GroupId != null)
            {
                requestedGroup = GroupRepository.Get((int) request.GroupId);
            }
            else
            {
                throw new ArgumentException("Could not obtain the requested group.");
            }

            var account = new Account
            {
                User = User,
                Group = requestedGroup,
                Role = GetRole(request),
                Status = GetPendingStatus(request, requestedGroup, User.Nationality)
            };

            return account;
        }

        /// <summary>
        /// Gets the role of the new account from the passed request.
        /// </summary>
        /// <param name="request">The request to determine the role from.</param>
        /// <returns>The role/user type of the access request.</returns>
        private Account.Roles GetRole(IAccessRequest request)
        {
            var role = default(Account.Roles);

            if (RequestIsForSupportStaff(request))
            {
                role = Account.Roles.Manager;
            }
            else
            {
                role = (Account.Roles)request.UserType;
            }

            return role;
        }

        /// <summary>
        /// Checks if a request is to join a support staff group or not.
        /// </summary>
        /// <param name="request">The request to check.</param>
        /// <returns>True if the request is for a support staff group, false otherwise.</returns>
        private bool RequestIsForSupportStaff(IAccessRequest request)
        {
            return request.Status == User.Statuses.NATO && request.OrganisationId == (int) User.NatoOrganisations.NHQC3S;
        }

        /// <summary>
        /// Gets the pending status to use for the passed group and nation ID.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <param name="nationality">The nationality of the user the account is for.</param>
        /// <returns>AwaitingApproval if a HoD can approve the pending account, AwaitingActivation otherwise.</returns>
        private Account.AccountStatus GetPendingStatus(IAccessRequest request, Group group, Nation nationality)
        {
            var status = Account.AccountStatus.AwaitingApproval;

            if (RequestIsForSupportStaff(request) || !CheckHodAvailability(group, nationality))
            {
                status = Account.AccountStatus.AwaitingActivation;
            }

            return status;
        }

        /// <summary>
        /// Checks a group to see if it has any HoDs for the passed nation.
        /// </summary>
        /// <param name="group">The group to check for HoDs.</param>
        /// <param name="nationality">The nationality of HoDs to look for.</param>
        /// <returns>True if a HoD for the group/nationality passed can approve an account, false otherwise.</returns>
        private bool CheckHodAvailability(Group group, Nation nationality)
        {
            var containsActiveHod = AccountRepository
                .Get(account =>
                    account.Group.Id == group.Id
                    && account.Role == Account.Roles.HeadOfDelegation
                    && account.User.Nationality.Id == nationality.Id
                    && account.Status == Account.AccountStatus.Activated)
                .Any();

            return containsActiveHod;
        }

        /// <summary>
        /// Checks if the request account has the passed status.
        /// </summary>
        /// <param name="requiredStatus">The status the account needs to have.</param>
        /// <returns>True if account has status, false otherwise.</returns>
        protected void CheckAccountHasStatus(Account.AccountStatus requiredStatus)
        {
            if (Account.Status != requiredStatus)
            {
                throw new InvalidAccountStatusException("Account does not have the required status.");
            }
        }

        /// <summary>
        /// Checks if the user has Membership login credentials or not.
        /// </summary>
        /// <returns>True if user has login credentials or not.</returns>
        protected bool UserHasMembershipAccount()
        {
            return (User.AspNetMembershipId != null);
        }

        /// <summary>
        /// Sets an accounts status to activated and creates a notification for the user of the account.
        /// </summary>
        protected void ActivateAccount()
        {
            NotificationService.CreateNotification(NotificationRepository, MailHandler, UrlService,
                User, Notification.Categories.Information,
                String.Format("Your request for access to the {0} group has been activated. " +
                    "You can now access the group in the CMS.",
                    Account.Group.Name),
                "Group", "Manage/" + Account.GroupId);

            Account.Status = Account.AccountStatus.Activated;
        }

        /// <summary>
        /// Generates a token the user can use to create a Membership account and emails it to them.
        /// Also updates account status to awaiting user creation.
        /// </summary>
        protected void CreateCreationToken()
        {
            var creationToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            User.CreationToken = creationToken;

            var creationLink = UrlService.GetAbsoluteUrl("User", "CreateFromEmailVerification", new { token = creationToken });
            var email = MailHandler.NewMailMessageFromSystem(User.Email, User.AdditionalEmail);
            email.Subject = "Activate CMS Account";
            email.Body = String.Format(
                "Your request for access to the {0} group has been activated. " +
                "You can finish creating your account using the following link: {1}",
                Account.Group.Name, creationLink
            );
            MailHandler.SendMessage(email);

            Account.Status = Account.AccountStatus.AwaitingUserCreation;
        }
    }
}
