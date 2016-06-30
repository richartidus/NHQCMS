using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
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
        /// Initializes a new instance of the <see cref="AccessRequestBaseWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        protected AccessRequestBaseWorkflow(UnitOfWork unitOfWork, IUrlService urlService, IMailHandler mailHandler, Account account)
        {
            UnitOfWork = unitOfWork;
            UrlService = urlService;
            MailHandler = mailHandler;
            NotificationService = new NotificationService(unitOfWork, mailHandler, urlService);

            // Set the account if provided.
            if (account != null)
            {
                Account = account;
                User = Account.User;
            }
        }

        /// <summary>
        /// Gets repository to access data stores.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Gets service for working with URLs.
        /// </summary>
        protected IUrlService UrlService { get; private set; }

        /// <summary>
        /// Gets handler to use to send mail messages.
        /// </summary>
        protected IMailHandler MailHandler { get; private set; }

        /// <summary>
        /// Gets notification service for sending mail and sending notifications.
        /// </summary>
        protected INotificationService NotificationService { get; private set; }

        /// <summary>
        /// Gets the <see cref="Models.Account"/> that belongs to the access request.
        /// </summary>
        protected Account Account { get; private set; }

        /// <summary>
        /// Gets the <see cref="Models.User"/> that the access request is for.
        /// </summary>
        protected User User { get; private set; }

        /// <summary>
        /// Stores a new <see cref="Models.Account"/> for a new user in the database ready for approval.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        public void CreateRequest(IAccessRequest request)
        {
            var user = GetUserFromRequest(request);
            UnitOfWork.GetRepository<User>().Save(user);

            CreateRequestForExistingUser(request, user);
        }

        /// <summary>
        /// Stores a new <see cref="Models.Account"/> for an existing user in the database ready for approval.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <param name="user">The user to create the <see cref="Models.Account"/> for.</param>
        public void CreateRequestForExistingUser(IAccessRequest request, User user)
        {
            User = user;

            Account = GetAccountFromRequestAndUser(request);
            UnitOfWork.GetRepository<Account>().Save(Account);
        }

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
        /// Gets the pending status to use for the passed group and entity ID.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <returns>AwaitingApproval if a HoD can approve the pending account, AwaitingActivation otherwise.</returns>
        protected abstract Account.AccountStatus GetPendingStatus(IAccessRequest request, Group group);

        /// <summary>
        /// Checks if the passed <see cref="Models.User"/> can perform the action required.
        /// </summary>
        /// <param name="invoker">The <see cref="Models.User"/> performing the action.</param>
        /// <param name="requiredRole">The <see cref="Role"/> the invoker needs to have.</param>
        protected void CheckInvokerCanPerformAction(User invoker, Role requiredRole)
        {
            // If the required role is a Group Manager, the participating entity is null as any Group Manager can approve a user.
            int? participatingEntityId = null;
            if (requiredRole != Role.GroupManager)
            {
                participatingEntityId = User.GetParticipatingEntity().Id;
            }

            // Fetch the accounts the can perform the action and check the invoker is in the list.
            var canPerformAction = GetApprovalAccounts(Account.Group, requiredRole, participatingEntityId)
                .Select(account => account.User)
                .Contains(invoker);

            // Throw if the invoker cannot perform the action.
            if (canPerformAction == false)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Gets accounts that can approve/activate a request.
        /// </summary>
        /// <param name="group">The group the user needs to be in.</param>
        /// <param name="groupRole">The role the user needs to be able to approve this request.</param>
        /// <param name="participatingEntityId">ID of participating entity the user needs to be within (if any).</param>
        /// <returns>List of accounts that meet the passed criteria.</returns>
        protected IEnumerable<Account> GetApprovalAccounts(Group group, Role groupRole, int? participatingEntityId = null)
        {
            // Fetch accounts that have the required role for the group.
            var accounts = UnitOfWork.GetRepository<Account>()
                .Get()
                .Where(account =>
                    account.Group.Id == group.Id
                    && account.Role == groupRole
                    && account.Activated);

            // If they are HoD, then we need to also filter by the Participating Entity (i.e.: nationality or NATO body).
            if (groupRole.IsHeadOfDelegation())
            {
                accounts = accounts.Where(account => account.User.GetParticipatingEntity().Id == participatingEntityId);
            }

            return accounts;
        }

        /// <summary>
        /// Checks if a group manager needs to set an actual account <see cref="Role"/> and updates it if necessary.
        /// </summary>
        /// <param name="actualRole">The actual <see cref="Role"/> for the request if the group manager needs to define it.</param>
        protected void GroupManagerUpdateAccountRole(Role? actualRole)
        {
            // Has the account not been approved by a HoD?
            if (Account.Approved == false)
            {
                // GM must specify the actual role.
                if (actualRole == null)
                {
                    throw new ArgumentException("Actual role needs to be defined.");
                }

                // Set the account role.
                Account.Role = GetNatoOrLimitedRole(User.Nationality, actualRole.Value);
            }
        }

        /// <summary>
        /// Gets the HoD role for the requested <see cref="Role"/>.
        /// </summary>
        /// <param name="requestRole">The <see cref="Role"/> the access request is for.</param>
        /// <returns>The HoD role for the requested <see cref="Role"/>.</returns>
        protected Role GetHodForRequestedRole(Role requestRole)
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
        /// Approves an account.
        /// </summary>
        /// <param name="actualRole">The actual <see cref="Role"/> required.</param>
        protected void ApproveAccount(Role actualRole)
        {
            Account.Role = GetNatoOrLimitedRole(User.Nationality, actualRole);
            Account.Approved = true;
            Account.Status = Account.AccountStatus.AwaitingActivation;
            UnitOfWork.GetRepository<Account>().Save(Account);
        }

        /// <summary>
        /// Activates an account (sends user creation email if Membership login does not exist).
        /// </summary>
        protected void ActivateAccount()
        {
            // Does the user have a Membership login?
            if (User.AspNetMembershipId == null)
            {
                // Create user creation token.
                var creationToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                User.CreationToken = creationToken;

                // Send user creation email.
                var creationLink = UrlService.GetAbsoluteUrl("User", "CreateFromEmailVerification", new { token = creationToken });
                var email = MailHandler.NewMailMessageFromSystem(User.Email, User.AdditionalEmail);
                email.Subject = "Activate CMS Account";
                email.Body = string.Format(
                    "Your request for access to the {0} group has been activated. " +
                    "You can finish creating your account using the following link: {1}",
                    Account.Group.Name,
                    creationLink);
                MailHandler.SendMessage(email);

                // Set account to awaiting user creation.
                Account.Status = Account.AccountStatus.AwaitingUserCreation;
            }
            else
            {
                // Send notification of account activation.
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

                // Set account to active.
                Account.Status = Account.AccountStatus.Activated;
            }

            // Save the user and account.
            UnitOfWork.GetRepository<User>().Save(User);
            UnitOfWork.GetRepository<Account>().Save(Account);
        }

        /// <summary>
        /// Gets the <see cref="SubStatuses"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The <see cref="SubStatuses"/> if one is specified.</returns>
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
        /// Gets the <see cref="NatoRankTitle"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The <see cref="NatoRankTitle"/> from the work flows access request.</returns>
        private NatoRankTitle GetNatoRankTitle(IAccessRequest request)
        {
            var natoRankTite = default(NatoRankTitle);

            if (request.RankId != null)
            {
                natoRankTite = UnitOfWork.GetRepository<NatoRankTitle>().Get(request.RankId.Value);
            }
            else if (request.TitleId != null)
            {
                natoRankTite = UnitOfWork.GetRepository<NatoRankTitle>().Get(request.TitleId.Value);
            }

            return natoRankTite;
        }

        /// <summary>
        /// Gets the NATO Grade for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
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
        /// Gets the <see cref="DocumentOwner"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The <see cref="DocumentOwner"/> from the work flows access request.</returns>
        private DocumentOwner GetAssociatedBody(IAccessRequest request)
        {
            var associatedBody = default(DocumentOwner);

            // Do we have an organisation assigned?
            if (request.OrganisationId.HasValue)
            {
                // Is the organisation NHQC3S?
                if (request.OrganisationId.Value == (int)NatoOrganisations.NHQC3S)
                {
                    // Return the associated body for NHQC3S.
                    associatedBody = UnitOfWork.GetRepository<DocumentOwner>().Get(request.AssociatedBodyId.Value);
                }
                else
                {
                    // Attempt to retrieve the NATO agency.
                    var agency = GetNatoAgency(request);
                    if (agency != null)
                    {
                        // Return the NATO agency's body.
                        associatedBody = UnitOfWork.GetRepository<NatoBody>().Get(agency.SeniorNatoBodyId);
                    }
                    else
                    {
                        // Return the NATO body.
                        associatedBody = UnitOfWork.GetRepository<NatoBody>().Get(request.OrganisationId.Value);
                    }
                }
            }

            return associatedBody;
        }

        /// <summary>
        /// Gets the <see cref="NatoAgency"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The <see cref="NatoAgency"/> from the work flows access request.</returns>
        private NatoAgency GetNatoAgency(IAccessRequest request)
        {
            var natoAgency = default(NatoAgency);

            if (request.OrganisationId.HasValue && request.OrganisationId.Value != (int)NatoOrganisations.NHQC3S)
            {
                natoAgency = UnitOfWork.GetRepository<NatoAgency>()
                    .Get()
                    .SingleOrDefault(agency => agency.Id == request.OrganisationId.Value);
            }

            return natoAgency;
        }

        /// <summary>
        /// Gets the <see cref="OfficeSymbol"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The <see cref="OfficeSymbol"/> from the work flows access request.</returns>
        private OfficeSymbol GetOfficeSymbol(IAccessRequest request)
        {
            var officeSymbol = default(OfficeSymbol);

            // Do we have a NATO agency?
            var natoAgency = GetNatoAgency(request);
            if (natoAgency != null && request.OfficeSymbolId.HasValue)
            {
                // Fetch the Office Symbol and check that it is assigned to the NATO agency.
                officeSymbol = UnitOfWork.GetRepository<OfficeSymbol>().Get(request.OfficeSymbolId.Value);
                if (officeSymbol.NatoAgencies.Contains(natoAgency) == false)
                {
                    throw new ArgumentException(
                        $"The {nameof(OfficeSymbol)} {officeSymbol.Name} ({officeSymbol.Id}) is not assigned to the {nameof(NatoAgency)} {natoAgency.Name} ({natoAgency.Id}).",
                        nameof(request.OfficeSymbolId));
                }
            }

            return officeSymbol;
        }

        /// <summary>
        /// Gets the <see cref="MilitaryService"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The <see cref="MilitaryService"/> if one is specified.</returns>
        private MilitaryService GetMilitaryService(IAccessRequest request)
        {
            var militaryService = default(MilitaryService);

            if (request.SubStatus == SubStatuses.Military)
            {
                militaryService = UnitOfWork.GetRepository<MilitaryService>().Get(request.MilitaryServiceId.Value);
            }

            return militaryService;
        }

        /// <summary>
        /// Gets the organisation name for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The organisation name if one is specified.</returns>
        private string GetOrganisationName(IAccessRequest request)
        {
            string organisationName;

            switch (request.OrganisationId)
            {
                case null:
                    // Not a NATO organisation, use user input.
                    organisationName = request.Organisation;
                    break;
                case (int)NatoOrganisations.NHQC3S:
                    // NHQC3S NATO organisation.
                    organisationName = UnitOfWork.GetRepository<SupportStaff>().Get(request.AssociatedBodyId.Value).Name;
                    break;
                default:
                    // Non NHQC3S NATO organisation.
                    var agency = GetNatoAgency(request);
                    if (agency != null)
                    {
                        organisationName = agency.Name;
                    }
                    else
                    {
                        organisationName = UnitOfWork.GetRepository<NatoBody>().Get(request.OrganisationId.Value).Name;
                    }

                    break;
            }

            return organisationName;
        }

        /// <summary>
        /// Gets the NATO or Limited <see cref="Role"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The NATO or Limited <see cref="Role"/> if one is specified.</returns>
        private Role GetNatoOrLimitedRole(IAccessRequest request)
        {
            var role = default(Role);

            if (RequestIsForNHQC3S(request))
            {
                switch (request.UserType)
                {
                    case Role.GroupManager:
                    case Role.NatoUser:
                        role = request.UserType.Value;
                        break;
                    default:
                        throw new InvalidRoleException("Invalid user type for a Support Staff request.");
                }
            }
            else
            {
                var nationality = UnitOfWork.GetRepository<Nation>().Get(request.NationId);
                role = GetNatoOrLimitedRole(nationality, request.UserType.Value);
            }

            return role;
        }

        /// <summary>
        /// Gets the correct NATO or Limited role for a nationality and target role.
        /// </summary>
        /// <param name="nationality">The nationality of the user the request is for.</param>
        /// <param name="targetRole">The role that has been requested/selected for the users account.</param>
        /// <returns>The correct role for the request.</returns>
        private Role GetNatoOrLimitedRole(Nation nationality, Role targetRole)
        {
            var returnRole = targetRole;

            if (nationality.Communities.Any(community => community.IsNatoCommunity) == false)
            {
                switch (targetRole)
                {
                    case Role.NatoHeadOfDelegation:
                        returnRole = Role.LimitedHeadOfDelegation;
                        break;
                    case Role.NatoUser:
                        returnRole = Role.LimitedUser;
                        break;
                    default:
                        throw new ArgumentException("The passed role does not have a limited equivalent.");
                }
            }

            return returnRole;
        }

        /// <summary>
        /// Checks if a request is to join a NHQC3S group or not.
        /// </summary>
        /// <param name="request">The request to check.</param>
        /// <returns>True if the request is for a NHQC3S group, false otherwise.</returns>
        private bool RequestIsForNHQC3S(IAccessRequest request)
        {
            return request.Status == Statuses.NATO && request.OrganisationId == (int)NatoOrganisations.NHQC3S;
        }

        /// <summary>
        /// Gets the <see cref="Models.User"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequest"/> to use.</param>
        /// <returns>The <see cref="Models.User"/> from the work flows access request.</returns>
        private User GetUserFromRequest(IAccessRequest request)
        {
            return new User
            {
                Status = request.Status.Value,
                SubStatus = GetSubStatus(request),
                NatoRankTitle = GetNatoRankTitle(request),
                NatoGrade = GetNatoGrade(request),
                LastName = request.LastName,
                FirstName = request.FirstName,
                Nationality = UnitOfWork.GetRepository<Nation>().Get(request.NationId),
                AssociatedBody = GetAssociatedBody(request),
                NatoAgency = GetNatoAgency(request),
                OfficeSymbol = GetOfficeSymbol(request),
                MilitaryService = GetMilitaryService(request),
                Organisation = GetOrganisationName(request),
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
                Country = UnitOfWork.GetRepository<Nation>().Get(request.CountryId)
            };
        }

        /// <summary>
        /// Creates a Account object for a standard user using data in the work flows access request.
        /// </summary>
        /// <param name="request">Request to create <see cref="Account"/> object for.</param>
        /// <returns>Account with User role created from access request data.</returns>
        private Account GetAccountFromRequestAndUser(IAccessRequest request)
        {
            var requestedGroup = default(Group);

            // Is this a request for a group?
            if (request.GroupId.HasValue)
            {
                // Fetch the group details.
                requestedGroup = UnitOfWork.GetRepository<Group>().Get(request.GroupId.Value);
            }
            else if (RequestIsForNHQC3S(request))
            {
                // Request for NHQC3S, fetch the related group instead.
                requestedGroup = UnitOfWork.GetRepository<Group>().Get()
                    .First(group => group.SupportStaff.Id == request.AssociatedBodyId);
            }
            else
            {
                throw new ArgumentException("Could not obtain the requested group.");
            }

            // Return the populated account.
            return new Account
            {
                User = User,
                Group = requestedGroup,
                Role = GetNatoOrLimitedRole(request),
                Status = GetPendingStatus(request, requestedGroup),
                RequestReason = request.Reason,
                RecieveEmailNotifications = true
            };
        }
    }
}
