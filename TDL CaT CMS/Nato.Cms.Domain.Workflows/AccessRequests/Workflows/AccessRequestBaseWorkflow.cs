using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Base work flow that contains common logic to all work flows.
    /// </summary>
    public abstract class AccessRequestBaseWorkflow : IAccessRequestWorkflow
    {
        /// <summary>
        /// Handler to use to send mail messages.
        /// </summary>
        protected readonly IMailHandler MailHandler;

        /// <summary>
        /// Repository to access Rank/Title data.
        /// </summary>
        protected readonly UnitOfWork UnitOfWork;

        /// <summary>
        /// Service for working with URLs.
        /// </summary>
        protected readonly IUrlService UrlService;

        /// <summary>
        /// Notification service for sending mail and sending notifications.
        /// </summary>
        protected readonly INotificationService _notificationService;

        /// <summary>
        /// The account that belongs to the access request.
        /// </summary>
        protected Account Account;

        /// <summary>
        /// The user that the access request is for.
        /// </summary>
        protected User User;

        /// <summary>
        /// Creates a new work flow to handle access requests.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        protected AccessRequestBaseWorkflow(
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler,
            Account account = null)
        {
            UnitOfWork = unitOfWork;
            UrlService = urlService;
            MailHandler = mailHandler;
            _notificationService = new NotificationService(unitOfWork, mailHandler, urlService);

            if (account != null)
            {
                Account = account;
                User = Account.User;
            }
        }

        /// <summary>
        /// Stores an <see cref="IAccessRequest"/> in the database ready for approval.
        /// </summary>
        /// <param name="request">The access request to be stored.</param>
        public abstract void CreateRequest(IAccessRequest request);

        /// <summary>
        /// Stores an access request for an existing user, ready for approval.
        /// </summary>
        /// <param name="request">The access request to be stored.</param>
        public abstract void CreateRequestForExistingUser(IAccessRequest request, User user);

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        public abstract void NotifySubmission();

        /// <summary>
        /// Marks an account as approved by heads of delegation, sets status to awaiting manager activation and notifies managers.
        /// </summary>
        /// <param name="invoker">The user performing the approval.</param>
        /// <param name="actualRole">The actual role of the access request.</param>
        public abstract void Approve(User invoker, Role actualRole);

        /// <summary>
        /// Activates a user's account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        public abstract void Activate(User invoker, Role? actualRole = null);

        /// <summary>
        /// Creates a User object using data in the work flows access request.
        /// </summary>
        /// <returns>User created from access request data.</returns>
        protected User GetUserFromRequest(IAccessRequest request)
        {
            var rankTitleId = GetRankTitleId(request);
            var rankOrTitle = UnitOfWork.GetRepository<NatoRankTitle>().Get(rankTitleId);

            var nationality = UnitOfWork.GetRepository<Nation>().Get(request.NationId);
            var country = UnitOfWork.GetRepository<Nation>().Get(request.CountryId);

            var natoAgency = GetNatoAgency(request.OrganisationId);

            var militaryService =
                (request.SubStatus == SubStatuses.Military)
                ? UnitOfWork.GetRepository<MilitaryService>().Get(request.MilitaryServiceId.Value)
                : null;

            var userModel = new User
            {
                Status = (Statuses)request.Status,
                SubStatus = GetSubStatus(request),
                NatoRankTitle = rankOrTitle,
                NatoGrade = GetNatoGrade(request),
                LastName = request.LastName,
                FirstName = request.FirstName,
                Nationality = nationality,
                AssociatedBody = GetAssociatedBodyFromRequest(request),
                NatoAgency = natoAgency,
                OfficeSymbol = GetOfficeSymbol(natoAgency, request.OfficeSymbolId),
                MilitaryService = militaryService,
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
        /// Checks if the passed user can approve or activate the request.
        /// </summary>
        /// <param name="invoker">
        /// The user performing the action.
        /// </param>
        /// <param name="requiredRole">
        /// The role the invoker needs to have.
        /// </param>
        protected void CheckInvokerCanPerformAction(User invoker, Role requiredRole)
        {
            var participatingEntityId = GetInvokerRequiredEntityId(requiredRole);

            var hasValidRole = GetApprovalAccounts(
                requiredRole,
                Account.Group,
                participatingEntityId).Select(account => account.User).Contains(invoker);
            if (!hasValidRole)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Gets accounts that can approve/activate a request.
        /// </summary>
        /// <param name="userType">The role the user needs to be able to approve this request.</param>
        /// <param name="group">The group the user needs to be in.</param>
        /// <param name="participatingEntityId">ID of participating entity the user needs to be within (if any).</param>
        /// <returns>List of accounts that meet the passed criteria.</returns>
        protected IEnumerable<Account> GetApprovalAccounts(Role userType, Group group, int? participatingEntityId = null)
        {
            var accounts = UnitOfWork.GetRepository<Account>().Get(
                account =>
                    account.Group.Id == group.Id
                    && account.Role == userType
                    && account.Status == Account.AccountStatus.Activated);

            if (userType.IsHeadOfDelegation())
            {
                accounts = accounts.Where(account => account.User.GetParticipatingEntity().Id == participatingEntityId);
            }

            return accounts;
        }

        /// <summary>
        /// Checks if a manager needs to set an actual user type and updates it if necessary.
        /// </summary>
        /// <param name="actualUserType">The actual role for the request if the manager needs to define it.</param>
        protected void ManagerUpdateAccountUserType(Role? actualUserType)
        {
            if (Account.Approved == false)
            {
                if (actualUserType == null)
                {
                    throw new ArgumentException("Actual role needs to be defined.");
                }

                Account.Role = GetNatoOrLimitedRole(User.Nationality, actualUserType.Value);
            }
        }

        /// <summary>
        /// Gets the participating entity an invoker needs to perform an action.
        /// </summary>
        /// <param name="requiredRole">The role that the invoker needs to have.</param>
        /// <returns>ID of the participating entity the invoker needs or null if the invoker does not require a participating entity.</returns>
        private int? GetInvokerRequiredEntityId(Role requiredRole)
        {
            int? requiredParticipatingEntityId = null;

            // If the required role is a Group Manager, the participating entity is null as any Group Manager can approve a user.
            if (requiredRole != Role.GroupManager)
            {
                requiredParticipatingEntityId = User.GetParticipatingEntity().Id;
            }

            return requiredParticipatingEntityId;
        }

        /// <summary>
        /// Gets the office symbol for the passed ID.
        /// </summary>
        /// <param name="natoAgency">The NATO agency the user selected (if any).</param>
        /// <param name="officeSymbolId">Database ID of the office symbol to retrieve.</param>
        /// <returns>Associated office symbol or null if ID is null.</returns>
        private OfficeSymbol GetOfficeSymbol(NatoAgency natoAgency, int? officeSymbolId)
        {
            var officeSymbol = default(OfficeSymbol);

            if (natoAgency != null && officeSymbolId.HasValue)
            {
                officeSymbol = UnitOfWork.GetRepository<OfficeSymbol>().Get(officeSymbolId.Value);
                if (officeSymbol.NatoAgencies.Contains(natoAgency) == false)
                {
                    throw new ArgumentException(
                        $"The {nameof(OfficeSymbol)} {officeSymbol.Name} ({officeSymbol.Id}) is not assigned to the {nameof(NatoAgency)} {natoAgency.Name} ({natoAgency.Id}).",
                        nameof(officeSymbolId));
                }
            }

            return officeSymbol;
        }

        /// <summary>
        /// Gets the associated body the request is for (if any).
        /// </summary>
        /// <param name="request">The access request.</param>
        /// <returns>Associated body if one was selected, otherwise null.</returns>
        private DocumentOwner GetAssociatedBodyFromRequest(IAccessRequest request)
        {
            var associatedBody = default(DocumentOwner);

            if (request.OrganisationId != null && request.OrganisationId != (int)NatoOrganisations.NHQC3S)
            {
                // Attempt to retrieve an Agency
                var agency = GetNatoAgency(request.OrganisationId);
                if (agency != null)
                {
                    // If an Agency is found, use the Body for that Agency.
                    associatedBody = UnitOfWork.GetRepository<NatoBody>().Get(agency.SeniorNatoBodyId);
                }
                else
                {
                    // If no Agency is found, attempt to retrieve the Body.
                    associatedBody = UnitOfWork.GetRepository<NatoBody>().Get(request.OrganisationId.Value);
                }
            }
            else if (request.AssociatedBodyId != null && request.OrganisationId == (int)NatoOrganisations.NHQC3S)
            {
                associatedBody = UnitOfWork.GetRepository<DocumentOwner>().Get((int)request.AssociatedBodyId);
            }

            return associatedBody;
        }

        /// <summary>
        /// Gets the NATO agency the request is for (if any).
        /// </summary>
        /// <param name="natoAgencyId">The NATO agency ID if a NATO agency was selected.</param>
        /// <returns>NATO agency if one was selected, otherwise null.</returns>
        private NatoAgency GetNatoAgency(int? natoAgencyId)
        {
            var natoAgency = default(NatoAgency);

            if (natoAgencyId != null && natoAgencyId != (int)NatoOrganisations.NHQC3S)
            {
                natoAgency = UnitOfWork.GetRepository<NatoAgency>()
                .Get()
                .SingleOrDefault(agency => agency.Id == natoAgencyId);
            }

            return natoAgency;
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
        /// Gets the NATO Grade for the access request.
        /// </summary>
        /// <param name="request">Request to get the value from.</param>
        /// <returns>NATO grade if one is specified.</returns>
        private NatoRankTitle GetNatoGrade(IAccessRequest request)
        {
            var natoGrade = default(NatoRankTitle);

            if (request.NatoGradeId.HasValue)
            {
                natoGrade = UnitOfWork.GetRepository<NatoRankTitle>().Get(request.NatoGradeId.Value);
            }

            return natoGrade;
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
                case null: // Not a NATO organisation, use user input.
                    organisation = request.Organisation;
                    break;
                case (int)NatoOrganisations.NHQC3S:
                    organisation = GetParticipatingEntityName<SupportStaff>((int)request.AssociatedBodyId);
                    break;
                default: // Non NHQC3S NATO organisation
                    organisation = GetOrganisationNameForAgency(request.OrganisationId);
                    break;
            }

            return organisation;
        }

        /// <summary>
        /// Retrieve the organisation name for an agency.
        /// </summary>
        /// <param name="organisationId">Id of the organisation to retrieve a name for.</param>
        /// <returns>Organisation name for an agency.</returns>
        private string GetOrganisationNameForAgency(int? organisationId)
        {
            var organisationName = string.Empty;
            if (organisationId.HasValue)
            {
                var agency = GetNatoAgency(organisationId);
                if (agency != null)
                {
                    organisationName = agency.Name;
                }
                else
                {
                    organisationName = UnitOfWork.GetRepository<NatoBody>()
                        .Get(organisationId.Value)
                        .Name;
                }
            }

            return organisationName;
        }

        /// <summary>
        /// Gets a support staff name from the database based on the passed ID.
        /// </summary>
        /// <typeparam name="TEntityType">The type of participating entity to get the name of.</typeparam>
        /// <param name="participatingEntityId">Database ID of the support staff group.</param>
        /// <returns>Name of the support staff from the DB.</returns>
        private string GetParticipatingEntityName<TEntityType>(int participatingEntityId)
            where TEntityType : DocumentOwner
        {
            var supportStaffGroup = UnitOfWork.GetRepository<TEntityType>().Get(participatingEntityId);
            return supportStaffGroup.Name;
        }

        /// <summary>
        /// Gets the Sub Status value from the work flow request.
        /// </summary>
        /// <returns>Chosen sub status if it is required by status, null otherwise.</returns>
        private SubStatuses? GetSubStatus(IAccessRequest request)
        {
            var subStatus = default(SubStatuses?);

            if (request.Status == Statuses.NATO || request.Status == Statuses.National)
            {
                subStatus = request.SubStatus;
            }

            return subStatus;
        }

        /// <summary>
        /// Creates a Account object for a standard user using data in the work flows access request.
        /// </summary>
        /// <param name="request">Request to create <see cref="Account"/> object for.</param>
        /// <returns>Account with User role created from access request data.</returns>
        protected abstract Account GetAccountFromRequestAndUser(IAccessRequest request);

        /// <summary>
        /// Gets the pending status to use for the passed group and entity ID.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <returns>AwaitingApproval if a HoD can approve the pending account, AwaitingActivation otherwise.</returns>
        protected abstract Account.AccountStatus GetPendingStatus(IAccessRequest request, Group group);

        /// <summary>
        /// Gets the role of the new account from the passed request.
        /// </summary>
        /// <param name="request">The request to determine the role from.</param>
        /// <returns>The role/user type of the access request.</returns>
        protected Role GetRole(IAccessRequest request)
        {
            var role = default(Role);

            if (RequestIsForSupportStaff(request))
            {
                role = GetSupportStaffRole(request);
            }
            else
            {
                role = GetNatoOrLimitedRole(request);
            }

            return role;
        }

        /// <summary>
        /// Gets the role for a support staff request.
        /// </summary>
        /// <param name="request">Request to get the role from.</param>
        /// <returns>Role for support staff.</returns>
        private Role GetSupportStaffRole(IAccessRequest request)
        {
            switch (request.UserType)
            {
                case Role.GroupManager:
                case Role.NatoUser:
                    return request.UserType.Value;
                default:
                    throw new InvalidRoleException("Invalid user type for a Support Staff request.");
            }
        }

        /// <summary>
        /// Gets the correct NATO or Limited role for an access request.
        /// </summary>
        /// <param name="request">The access request to get the role of.</param>
        /// <returns>The correct limited or NATO role for the request.</returns>
        protected Role GetNatoOrLimitedRole(IAccessRequest request)
        {
            var requestedRole = (Role)request.UserType;
            var nationality = UnitOfWork.GetRepository<Nation>().Get(request.NationId);

            return GetNatoOrLimitedRole(nationality, requestedRole);
        }

        /// <summary>
        /// Gets the correct NATO or Limited role for a nationality and target role.
        /// </summary>
        /// <param name="nationality">The nationality of the user the request is for.</param>
        /// <param name="targetRole">The role that has been requested/selected for the users account.</param>
        /// <returns>The correct role for the request.</returns>
        protected Role GetNatoOrLimitedRole(Nation nationality, Role targetRole)
        {
            if (!nationality.Communities.Any(community => community.IsNatoCommunity))
            {
                targetRole = GetLimitedRole(targetRole);
            }

            return targetRole;
        }

        /// <summary>
        /// Gets the limited equivalent of the passed role.
        /// </summary>
        /// <param name="natoRole">The NATO role.</param>
        /// <returns>Limited version of the passed NATO role.</returns>
        private static Role GetLimitedRole(Role natoRole)
        {
            var limitedRole = default(Role);

            switch (natoRole)
            {
                case Role.NatoHeadOfDelegation:
                    limitedRole = Role.LimitedHeadOfDelegation;
                    break;
                case Role.NatoUser:
                    limitedRole = Role.LimitedUser;
                    break;
                default:
                    throw new ArgumentException("The passed role does not have a limited equivalent.");
            }

            return limitedRole;
        }

        /// <summary>
        /// Checks if a request is to join a support staff group or not.
        /// </summary>
        /// <param name="request">The request to check.</param>
        /// <returns>True if the request is for a support staff group, false otherwise.</returns>
        protected bool RequestIsForSupportStaff(IAccessRequest request)
        {
            return request.Status == Statuses.NATO && request.OrganisationId == (int)NatoOrganisations.NHQC3S;
        }

        /// <summary>
        /// Checks if the request account has the passed status.
        /// </summary>
        /// <param name="requiredStatus">
        /// The status the account needs to have.
        /// </param>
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
            return User.AspNetMembershipId != null;
        }

        /// <summary>
        /// Sets an accounts status to activated and creates a notification for the user of the account.
        /// </summary>
        protected void ActivateAccount()
        {
            var notificationService = new NotificationService(UnitOfWork, MailHandler, UrlService);
            notificationService.SendNotification(
                User,
                Account.Group,
                Notification.Categories.Information,
                string.Format(
                    "Your request for access to the {0} group has been activated. " +
                    "You can now access the group in the CMS.",
                    Account.Group.Name),
                "Group",
                "Index/" + Account.GroupId);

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

            var creationLink = UrlService.GetAbsoluteUrl(
                "User",
                "CreateFromEmailVerification",
                new { token = creationToken });
            var email = MailHandler.NewMailMessageFromSystem(User.Email, User.AdditionalEmail);
            email.Subject = "Activate CMS Account";
            email.Body = string.Format(
                "Your request for access to the {0} group has been activated. " +
                "You can finish creating your account using the following link: {1}",
                Account.Group.Name,
                creationLink);
            MailHandler.SendMessage(email);

            Account.Status = Account.AccountStatus.AwaitingUserCreation;
        }

        /// <summary>
        /// Gets the correct HoD role for the passed access request role.
        /// </summary>
        /// <param name="requestRole">The role the access request is for.</param>
        /// <returns>NATO or Limited HoD, depending on passed request.</returns>
        protected static Role GetNatoOrLimitedHod(Role? requestRole)
        {
            var associatedHod = default(Role);

            switch (requestRole)
            {
                case Role.NatoHeadOfDelegation:
                case Role.NatoUser:
                    associatedHod = Role.NatoHeadOfDelegation;
                    break;
                case Role.LimitedHeadOfDelegation:
                case Role.LimitedUser:
                    associatedHod = Role.LimitedHeadOfDelegation;
                    break;
                default:
                    throw new ArgumentException("The role in the request is not a NATO or Limited role.");
            }

            return associatedHod;
        }
    }
}
