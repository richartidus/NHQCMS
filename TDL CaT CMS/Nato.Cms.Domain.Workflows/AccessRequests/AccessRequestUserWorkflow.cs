using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.MembershipService;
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
    /// Work flow for dealing with access requests for standard users.
    /// </summary>
    public class AccessRequestUserWorkflow : IAccessRequestWorkflow
    {
        /// <summary>
        /// The account that belongs to the access request.
        /// </summary>
        private Account m_account;

        /// <summary>
        /// The user that the access request is for.
        /// </summary>
        private User m_user;

        /// <summary>
        /// Repository to access Rank/Title data.
        /// </summary>
        private readonly INatoRankTitleRepository m_rankTitleRepository;

        /// <summary>
        /// Repository to access Participating Entities data.
        /// </summary>
        private readonly IParticipatingEntityRepository m_participatingEntityRepository;

        /// <summary>
        /// Repository to access user data.
        /// </summary>
        private readonly IUserRepository m_userRepository;

        /// <summary>
        /// Repository to access account data.
        /// </summary>
        private readonly IAccountRepository m_accountRepository;

        /// <summary>
        /// Repository to access group data.
        /// </summary>
        private readonly IGroupRepository m_groupRepository;

        /// <summary>
        /// Repository to access notification data.
        /// </summary>
        private readonly INotificationRepository m_notificationRepository;

        /// <summary>
        /// Service for working with Membership providers.
        /// </summary>
        private readonly IMembershipService m_membershipService;

        /// <summary>
        /// Service for working with URLs.
        /// </summary>
        private readonly IUrlService m_urlService;

        /// <summary>
        /// Handler to use to send mail messages.
        /// </summary>
        private readonly IMailHandler m_mailHandler;

        /// <summary>
        /// Creates a new work flow to handle access requests for standard users.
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
        public AccessRequestUserWorkflow(INatoRankTitleRepository rankTitleRepository, IParticipatingEntityRepository participatingEntityRepository,
            IUserRepository userRepository, IAccountRepository accountRepository, INotificationRepository notificationRepository,
            IGroupRepository groupRepository, IMembershipService membershipService, IUrlService urlService, IMailHandler mailHandler,
            Account account = null)
        {
            m_rankTitleRepository = rankTitleRepository;
            m_participatingEntityRepository = participatingEntityRepository;
            m_userRepository = userRepository;
            m_accountRepository = accountRepository;
            m_notificationRepository = notificationRepository;
            m_groupRepository = groupRepository;
            m_membershipService = membershipService;
            m_urlService = urlService;
            m_mailHandler = mailHandler;

            if (account != null)
            {
                m_account = account;
                m_user = m_account.User;
            }
        }

        /// <summary>
        /// Stores an access request in the database ready for approval.
        /// </summary>
        public void CreateRequest(IAccessRequest request)
        {
            m_user = GetUserFromRequest(request);
            m_userRepository.Save(m_user);

            m_account = GetAccountFromRequestAndUser(request);
            m_accountRepository.Save(m_account);
        }

        /// <summary>
        /// Creates a Account object for a standard user using data in the work flows access request.
        /// </summary>
        /// <returns>Account with User role created from access request data.</returns>
        private Account GetAccountFromRequestAndUser(IAccessRequest request)
        {
            if (request.GroupId == null)
            {
                throw new ArgumentException("Missing group ID.");
            }
            var requestedGroup = m_groupRepository.Get((int)request.GroupId);

            var account = new Account
            {
                User = m_user,
                Group = requestedGroup,
                Role = Account.Roles.User,
                Status = GetPendingStatus(requestedGroup, m_user.Nationality)
            };

            return account;
        }

        /// <summary>
        /// Gets the pending status to use for the passed group and nation ID.
        /// </summary>
        /// <param name="group">The group the account is for.</param>
        /// <param name="nationality">The nationality of the user the account is for.</param>
        /// <returns>AwaitingHoDApproval if a HoD can approve the pending account, AwaitingMananger approval otherwise.</returns>
        private Account.AccountStatus GetPendingStatus(Group group, Nation nationality)
        {
            var status = Account.AccountStatus.AwaitingHoDApproval;

            if (!CheckHodAvailability(group, nationality))
            {
                status = Account.AccountStatus.AwaitingManagerActivation;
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
            var containsActiveHod = m_accountRepository
                .Get(account =>
                    account.Group.Id == group.Id
                    && account.Role == Account.Roles.HeadOfDelegation
                    && account.User.Nationality.Id == nationality.Id
                    && account.Status == Account.AccountStatus.Activated)
                .Any();

            return containsActiveHod;
        }

        /// <summary>
        /// Creates a User object using data in the work flows access request.
        /// </summary>
        /// <returns>User created from access request data.</returns>
        private User GetUserFromRequest(IAccessRequest request)
        {
            var rankTitleId = GetRankTitleId(request);
            var rankOrTitle = m_rankTitleRepository.Get(rankTitleId);

            var nationality = m_participatingEntityRepository.Get<Nation>(request.NationId);
            var country = m_participatingEntityRepository.Get<Nation>(request.CountryId);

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
            var supportStaffGroup = m_participatingEntityRepository.Get<TEntityType>(participatingEntityId);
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
                associatedBody = m_participatingEntityRepository.Get<SupportStaff>((int)request.AssociatedBodyId);
            }
            else if (request.OrganisationId != null
                && request.OrganisationId != (int)User.NatoOrganisations.NHQC3S)
            {
                associatedBody = m_participatingEntityRepository.Get<NatoBody>((int)request.OrganisationId);
            }

            return associatedBody;
        }

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        public void NotifySubmission()
        {
            var usersToNotify = default(List<User>);

            switch (m_account.Status)
            {
                case Account.AccountStatus.AwaitingHoDApproval:
                    usersToNotify = GetApprovalAccounts(Account.Roles.HeadOfDelegation, m_account.Group.Id, m_user.Nationality.Id)
                        .Select(account => account.User).ToList();
                    break;
                case Account.AccountStatus.AwaitingManagerActivation:
                    usersToNotify = GetApprovalAccounts(Account.Roles.Manager, m_account.Group.Id)
                        .Select(account => account.User).ToList();
                    break;
                default:
                    throw new InvalidAccountStatusException("Account is not in the required state.");
            }

            if (!usersToNotify.Any())
            {
                throw new NoNotificationUsersException("No users to notify.");
            }

            foreach (var user in usersToNotify)
            {
                NotificationService.CreateNotification(m_notificationRepository, m_mailHandler, m_urlService,
                    user, Notification.Categories.Action,
                    String.Format("A new access request for the group {0} has been submitted by {1} {2}.",
                        m_account.Group.Name, m_user.FirstName, m_user.LastName),
                    "User", "Pending");
            }
        }

        /// <summary>
        /// Gets accounts that can approve/activate a request.
        /// </summary>
        /// <param name="userType">The role the user needs to be able to approve this request.</param>
        /// <param name="groupId">ID of the group the user needs to be in.</param>
        /// <param name="nationId">ID of nation the user needs to be within (if any).</param>
        /// <returns>List of accounts that meet the passed criteria.</returns>
        private IEnumerable<Account> GetApprovalAccounts(Account.Roles userType, int groupId, int? nationId = null)
        {
            var accounts = m_accountRepository.Get(account =>
                account.Group.Id == groupId
                && account.Role == userType
                && account.Status == Account.AccountStatus.Activated);

            if (userType == Account.Roles.HeadOfDelegation)
            {
                accounts = accounts.Where(account => account.User.Nationality.Id == nationId);
            }

            return accounts;
        }

        /// <summary>
        /// Marks an account as approved by heads of delegation, sets status to awaiting manager activation and notifies managers.
        /// </summary>
        public void Approve(User invoker, Account.Roles actualRole)
        {
            CheckInvokerCanPerformAction(invoker, Account.Roles.HeadOfDelegation);
            CheckAccountHasStatus(Account.AccountStatus.AwaitingHoDApproval);

            m_account.Role = actualRole;
            m_account.Approved = true;
            m_account.Status = Account.AccountStatus.AwaitingManagerActivation;
            m_accountRepository.Save(m_account);

            var usersToNotify = GetApprovalAccounts(Account.Roles.Manager, m_account.Group.Id)
                .Select(account => account.User);
            foreach (var userToNotify in usersToNotify)
            {
                NotificationService.CreateNotification(m_notificationRepository, m_mailHandler, m_urlService,
                    userToNotify, Notification.Categories.Action,
                    String.Format(
                        "A Head of Delegation has approved {0} {1}'s access request for the group {2}. " +
                        "A manager must now activate or reject the access request.",
                        m_user.FirstName, m_user.LastName, m_account.Group.Name),
                    "User", "Pending");
            }
        }

        /// <summary>
        /// Checks if the passed user can approve or activate the request.
        /// </summary>
        /// <param name="invoker">The user performing the action.</param>
        /// <param name="requiredRole">The role the invoker needs to have.</param>
        /// <returns>True if user can perform action, false otherwise.</returns>
        private void CheckInvokerCanPerformAction(User invoker, Account.Roles requiredRole)
        {
            var requiredNationalityId = GetInvokerRequiredNationalityId(requiredRole);

            var hasValidRole = GetApprovalAccounts(requiredRole, m_account.Group.Id,
                requiredNationalityId).Select(account => account.User).Contains(invoker);
            if (!hasValidRole)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Gets the nationality an invoker needs to perform an action.
        /// </summary>
        /// <param name="requiredRole">The role that the invoker needs to have.</param>
        /// <returns>ID of the nationality the invoker needs or null if the invoker does not require a nationality.</returns>
        private int? GetInvokerRequiredNationalityId(Account.Roles requiredRole)
        {
            var requiredNationalityId = (int?)m_user.Nationality.Id;
            if (requiredRole == Account.Roles.Manager)
            {
                requiredNationalityId = null;
            }

            return requiredNationalityId;
        }

        /// <summary>
        /// Checks if the request account has the passed status.
        /// </summary>
        /// <param name="requiredStatus">The status the account needs to have.</param>
        /// <returns>True if account has status, false otherwise.</returns>
        private void CheckAccountHasStatus(Account.AccountStatus requiredStatus)
        {
            if (m_account.Status != requiredStatus)
            {
                throw new InvalidAccountStatusException("Account does not have the required status.");
            }
        }

        /// <summary>
        /// Activates a users account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        public void Activate(User invoker, Account.Roles? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker, Account.Roles.Manager);
            CheckAccountHasStatus(Account.AccountStatus.AwaitingManagerActivation);

            ManagerUpdateAccountUserType(actualRole);
            m_account.Activated = true;

            if (!UserHasMembershipAccount())
            {
                CreateCreationToken();
            }
            else
            {
                ActivateAccount();
            }

            m_userRepository.Save(m_user);
            m_accountRepository.Save(m_account);
        }

        /// <summary>
        /// Checks if the user has Membership login credentials or not.
        /// </summary>
        /// <returns>True if user has login credentials or not.</returns>
        private bool UserHasMembershipAccount()
        {
            return (m_user.AspNetMembershipId != null);
        }

        /// <summary>
        /// Sets an accounts status to activated and creates a notification for the user of the account.
        /// </summary>
        private void ActivateAccount()
        {
            NotificationService.CreateNotification(m_notificationRepository, m_mailHandler, m_urlService,
                m_user, Notification.Categories.Information,
                String.Format("Your request for access to the {0} group has been approved and activated. " +
                    "You can now access the group in the CMS.",
                    m_account.Group.Name),
                "Group", "Manage/" + m_account.GroupId);

            m_account.Status = Account.AccountStatus.Activated;
        }

        /// <summary>
        /// Generates a token the user can use to create a Membership account and emails it to them.
        /// Also updates account status to awaiting user creation.
        /// </summary>
        private void CreateCreationToken()
        {
            var creationToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            m_user.CreationToken = creationToken;

            var creationLink = m_urlService.GetAbsoluteUrl("User", "CreateFromEmailVerification", new { token = creationToken });
            var email = m_mailHandler.NewMailMessageFromSystem(m_user.Email, m_user.AdditionalEmail);
            email.Subject = "Activate CMS Account";
            email.Body = String.Format(
                "Your request for access to the {0} group has been activated. " +
                "You can finish creating your account using the following link: {1}",
                m_account.Group.Name, creationLink
            );
            m_mailHandler.SendMessage(email);

            m_account.Status = Account.AccountStatus.AwaitingUserCreation;
        }

        /// <summary>
        /// Checks if a manager needs to set an actual user type and updates it if necessary.
        /// </summary>
        /// <param name="actualUserType">The actual role for the request if the manager needs to define it.</param>
        private void ManagerUpdateAccountUserType(Account.Roles? actualUserType)
        {
            if (ManagerNeedsToSetActualUserType())
            {
                if (actualUserType == null)
                {
                    throw new Exception("Actual role needs to be defined.");
                }

                m_account.Role = (Account.Roles)actualUserType;
            }
        }

        /// <summary>
        /// Checks to see if a HoD approved the request to verify that they were able to set an actual user type.
        /// </summary>
        /// <returns>True if a manager needs to set a user type, false if a HoD set a user type.</returns>
        private bool ManagerNeedsToSetActualUserType()
        {
            return m_account.Approved == false;
        }
    }
}
