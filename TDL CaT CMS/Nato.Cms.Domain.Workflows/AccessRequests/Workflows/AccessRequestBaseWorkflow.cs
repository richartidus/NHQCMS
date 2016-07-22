using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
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
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        public void CreateRequest(IAccessRequestViewModel request)
        {
            var user = GetUserFromRequest(request);
            UnitOfWork.GetRepository<User>().Save(user);

            CreateRequestForExistingUser(request, user);
        }

        /// <summary>
        /// Stores a new <see cref="Models.Account"/> for an existing user in the database ready for approval.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <param name="user">The user to create the <see cref="Models.Account"/> for.</param>
        public void CreateRequestForExistingUser(IAccessRequestViewModel request, User user)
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
        public abstract void Approve(User invoker, AccountRole actualRole);

        /// <summary>
        /// Activates a user's account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        public abstract void Activate(User invoker, AccountRole? actualRole = null);

        /// <summary>
        /// Rejects an access request <see cref="Account"/>.
        /// </summary>
        /// <param name="rejector">The <see cref="User"/> performing the rejection.</param>
        /// <param name="reason">Description of why the request is being rejected.</param>
        public void Reject(User rejector, string reason)
        {
            CheckInvokerCanRejectAccount(rejector);

            // Get values needed for notifications here since account can't be queried after the delete.
            var email = GetRejectionEmail(Account, rejector, reason);
            var usersToNotify = GetUsersToNotifyOnRejection(rejector);
            var accountGroup = Account.Group;

            DeletePendingAccount(Account);

            MailHandler.SendMessage(email);
            foreach (var userToNotify in usersToNotify)
            {
                NotificationService.SendNotification(
                    userToNotify,
                    accountGroup,
                    Notification.Categories.Information,
                    $"{rejector.FullName} has rejected {User.FullName}'s access request for the group {accountGroup.Name}. The reason was: \"{reason}\".");
            }
        }

        /// <summary>
        /// Ensures that a <see cref="User"/> can reject the <see cref="Account"/> this workflow is for.
        /// </summary>
        /// <param name="rejector">The <see cref="User"/> performing the rejection.</param>
        public void CheckInvokerCanRejectAccount(User rejector)
        {
            CheckInvokerCanPerformAction(rejector, GetRequiredRoleForRejection());
            CheckAccountIsRejectable();
        }

        /// <summary>
        /// Gets the pending status to use for the passed group and entity ID.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <returns>AwaitingApproval if a HoD can approve the pending account, AwaitingActivation otherwise.</returns>
        protected abstract AccountStatus GetPendingStatus(IAccessRequestViewModel request, Group group);

        /// <summary>
        /// Checks if the passed <see cref="Models.User"/> can perform the action required.
        /// </summary>
        /// <param name="invoker">The <see cref="Models.User"/> performing the action.</param>
        /// <param name="requiredRole">The <see cref="AccountRole"/> the invoker needs to have.</param>
        protected void CheckInvokerCanPerformAction(User invoker, AccountRole requiredRole)
        {
            // If the required role is a Group Manager, the participating entity is null as any Group Manager can approve a user.
            int? participatingEntityId = null;
            if (requiredRole != AccountRole.GroupManager)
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
        protected IEnumerable<Account> GetApprovalAccounts(Group group, AccountRole groupRole, int? participatingEntityId = null)
        {
            // Fetch accounts that have the required role for the group.
            var accounts = UnitOfWork.GetRepository<Account>()
                .Get()
                .Where(account =>
                    account.Group.Id == group.Id
                    && account.Role == groupRole
                    && account.Status == AccountStatus.Activated);

            // If they are HoD, then we need to also filter by the Participating Entity (i.e.: nationality or NATO body).
            if (groupRole.IsHeadOfDelegation())
            {
                accounts = accounts.Where(account => account.User.GetParticipatingEntity().Id == participatingEntityId);
            }

            return accounts;
        }

        /// <summary>
        /// Checks if a group manager needs to set an actual account <see cref="AccountRole"/> and updates it if necessary.
        /// </summary>
        /// <param name="actualRole">The actual <see cref="AccountRole"/> for the request if the group manager needs to define it.</param>
        protected void GroupManagerUpdateAccountRole(AccountRole? actualRole)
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
                Account.Role = actualRole.Value;
            }
        }

        /// <summary>
        /// Gets the HoD role for the requested <see cref="AccountRole"/>.
        /// </summary>
        /// <param name="requestRole">The <see cref="AccountRole"/> the access request is for.</param>
        /// <returns>The HoD role for the requested <see cref="AccountRole"/>.</returns>
        protected AccountRole GetHodForRequestedRole(AccountRole requestRole)
        {
            var associatedHod = default(AccountRole);

            switch (requestRole)
            {
                case AccountRole.HeadOfDelegation:
                case AccountRole.User:
                    associatedHod = AccountRole.HeadOfDelegation;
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
        protected void CheckAccountHasStatus(AccountStatus requiredStatus)
        {
            if (Account.Status != requiredStatus)
            {
                throw new InvalidAccountStatusException("Account does not have the required status.");
            }
        }

        /// <summary>
        /// Approves an account.
        /// </summary>
        /// <param name="actualRole">The actual <see cref="AccountRole"/> required.</param>
        protected void ApproveAccount(AccountRole actualRole)
        {
            Account.Role = actualRole;
            Account.Approved = true;
            Account.Status = AccountStatus.AwaitingActivation;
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
                    "Index/" + Account.Group.Id);
            }

            // Set account to activated.
            Account.Status = AccountStatus.Activated;

            // Save the user and account.
            UnitOfWork.GetRepository<User>().Save(User);
            UnitOfWork.GetRepository<Account>().Save(Account);
        }

        /// <summary>
        /// Gets the <see cref="SubStatuses"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="SubStatuses"/> if one is specified.</returns>
        private SubStatuses? GetSubStatus(IAccessRequestViewModel request)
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
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="NatoRankTitle"/> from the work flows access request.</returns>
        private NatoRankTitle GetNatoRankTitle(IAccessRequestViewModel request)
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
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>NATO grade if one is specified.</returns>
        private NatoRankTitle GetNatoGrade(IAccessRequestViewModel request)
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
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="DocumentOwner"/> from the work flows access request.</returns>
        private DocumentOwner GetAssociatedBody(IAccessRequestViewModel request)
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
                        associatedBody = agency.SeniorNatoBody;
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
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="NatoAgency"/> from the work flows access request.</returns>
        private NatoAgency GetNatoAgency(IAccessRequestViewModel request)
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
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="OfficeSymbol"/> from the work flows access request.</returns>
        private OfficeSymbol GetOfficeSymbol(IAccessRequestViewModel request)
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
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="MilitaryService"/> if one is specified.</returns>
        private MilitaryService GetMilitaryService(IAccessRequestViewModel request)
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
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The organisation name if one is specified.</returns>
        private string GetOrganisationName(IAccessRequestViewModel request)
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
        /// Gets the NATO or Limited <see cref="AccountRole"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The NATO or Limited <see cref="AccountRole"/> if one is specified.</returns>
        private AccountRole GetRole(IAccessRequestViewModel request)
        {
            var role = default(AccountRole);

            if (RequestIsForNHQC3S(request))
            {
                switch (request.UserType)
                {
                    case AccountRole.GroupManager:
                    case AccountRole.User:
                        role = request.UserType.Value;
                        break;
                    default:
                        throw new InvalidRoleException("Invalid user type for a Support Staff request.");
                }
            }
            else
            {
                switch (request.UserType)
                {
                    case AccountRole.HeadOfDelegation:
                    case AccountRole.User:
                        role = request.UserType.Value;
                        break;
                    default:
                        throw new InvalidRoleException("Invalid user type for a request.");
                }
            }

            return role;
        }

        /// <summary>
        /// Checks if a request is to join a NHQC3S group or not.
        /// </summary>
        /// <param name="request">The request to check.</param>
        /// <returns>True if the request is for a NHQC3S group, false otherwise.</returns>
        private bool RequestIsForNHQC3S(IAccessRequestViewModel request)
        {
            return request.Status == Statuses.NATO && request.OrganisationId == (int)NatoOrganisations.NHQC3S;
        }

        /// <summary>
        /// Gets the <see cref="Models.User"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="Models.User"/> from the work flows access request.</returns>
        private User GetUserFromRequest(IAccessRequestViewModel request)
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
        private Account GetAccountFromRequestAndUser(IAccessRequestViewModel request)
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
                Role = GetRole(request),
                Status = GetPendingStatus(request, requestedGroup),
                RequestReason = request.Reason,
                RecieveEmailNotifications = true
            };
        }

        /// <summary>
        /// Gets the <see cref="AccountRole"/> an invoker needs to reject the <see cref="Account"/> the workflow is for.
        /// </summary>
        /// <returns><see cref="AccountRole"/> invoker must have.</returns>
        private AccountRole GetRequiredRoleForRejection()
        {
            var requiredRole = default(AccountRole);

            if (Account.Status == AccountStatus.AwaitingApproval)
            {
                requiredRole = AccountRole.HeadOfDelegation;
            }
            else
            {
                requiredRole = AccountRole.GroupManager;
            }

            return requiredRole;
        }

        /// <summary>
        /// Ensures that the <see cref="Account"/> the workflow is for is in a state that can be rejected.
        /// </summary>
        private void CheckAccountIsRejectable()
        {
            if (Account.Status != AccountStatus.AwaitingApproval
                && Account.Status != AccountStatus.AwaitingActivation)
            {
                throw new InvalidAccountStatusException("Account does not have the correct status to be rejected.");
            }
        }

        /// <summary>
        /// Gets the email message to send to the user who's account has been rejected.
        /// </summary>
        /// <param name="rejectedAccount">The account being rejected.</param>
        /// <param name="userRejecting">The user which is performing the rejection.</param>
        /// <param name="reason">The reason the account has been rejected.</param>
        /// <returns>MailMessage to send to the user which owns the rejected account.</returns>
        private MailMessage GetRejectionEmail(Account rejectedAccount, User userRejecting, string reason)
        {
            var email = MailHandler.NewMailMessageFromSystem(
                rejectedAccount.User.Email,
                rejectedAccount.User.AdditionalEmail);
            email.Subject = "CMS Account Rejected";
            email.Body =
                $"Your request for access to the {rejectedAccount.Group.Name} group has been rejected by a group {userRejecting.GetRoleInGroup(rejectedAccount.Group)}. " +
                $"The reason was:{Environment.NewLine}{reason}";
            return email;
        }

        /// <summary>
        /// Gets a list of <see cref="User"/> that need to be notified that a rejection has occurred.
        /// </summary>
        /// <param name="rejector">The <see cref="User"/> that is performing the rejection.</param>
        /// <returns>List of <see cref="User"/> to notify.</returns>
        /// <remarks>
        /// Only notifies if the <see cref="Account"/> being rejected is approved.
        /// </remarks>
        private IEnumerable<User> GetUsersToNotifyOnRejection(User rejector)
        {
            var usersToNotify = new List<User>();

            // Only notify users if the account has been approved, as per NAT002-73.
            if (Account.Approved)
            {
                // Get all group managers and HoD's for the same participating entity as the account.
                usersToNotify.AddRange(
                    GetApprovalAccounts(Account.Group, AccountRole.GroupManager)
                        .Select(account => account.User)
                        .ToList());
                usersToNotify.AddRange(
                    GetApprovalAccounts(Account.Group, AccountRole.HeadOfDelegation, User.GetParticipatingEntity().Id)
                        .Select(account => account.User)
                        .ToList());

                // Remove the user performing the rejection (they already know the account is being rejected, don't need to notify them).
                usersToNotify.Remove(rejector);
            }

            return usersToNotify;
        }

        /// <summary>
        /// Deletes (rejects) an <see cref="Account"/> for an access request.
        /// </summary>
        /// <param name="account"><see cref="Account"/> to delete (reject).</param>
        private void DeletePendingAccount(Account account)
        {
            // Store user so we still have access after account has been deleted.
            var rejectedUser = account.User;

            // Delete the pending account itself.
            UnitOfWork.GetRepository<Account>().Delete(account.Id);

            // If the user did not have login credentials, delete the user as well.
            if (rejectedUser.AspNetMembershipId == null)
            {
                UnitOfWork.GetRepository<User>().Delete(rejectedUser.Id);
            }
        }
    }
}
