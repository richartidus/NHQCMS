using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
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
        /// Gets service for working with URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Gets handler to use to send mail messages.
        /// </summary>
        private readonly IMailHandler _mailHandler;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestBaseWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        protected AccessRequestBaseWorkflow(UnitOfWork unitOfWork, IUrlService urlService, IMailHandler mailHandler, Account account)
        {
            _urlService = urlService;
            _mailHandler = mailHandler;
            UnitOfWork = unitOfWork;
            NotificationService = new NotificationService(unitOfWork, mailHandler, urlService);

            // Set the account if provided.
            if (account != null)
            {
                RequestAccount = account;
                RequestUser = RequestAccount.User;
            }
        }

        /// <summary>
        /// Gets repository to access data stores.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; private set; }

        /// <summary>
        /// Gets notification service for sending mail and sending notifications.
        /// </summary>
        protected INotificationService NotificationService { get; private set; }

        /// <summary>
        /// Gets the <see cref="Account"/> that belongs to the access request.
        /// </summary>
        protected Account RequestAccount { get; private set; }

        /// <summary>
        /// Gets the <see cref="User"/> that the access request is for.
        /// </summary>
        protected User RequestUser { get; private set; }

        /// <summary>
        /// Returns the <see cref="AccountRole"/>s available for requesting for the work flow.
        /// </summary>
        /// <param name="account">The current access request account.</param>
        /// <returns>The roles<see cref="AccountRole"/>s that a user can request access for.</returns>
        public abstract IEnumerable<AccountRole> GetAvailableRoles(Account account);

        /// <summary>
        /// Stores a new <see cref="Account"/> for a new user in the database.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        public void CreateRequest(IAccessRequestViewModel request)
        {
            // Create the user from the request.
            var user = GetUserFromRequest(request);
            UnitOfWork.GetRepository<User>().Save(user);

            // Create the account from the request.
            CreateRequestForExistingUser(request, user);
        }

        /// <summary>
        /// Stores a new <see cref="Account"/> for an existing user in the database.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <param name="user">The <see cref="User"/> to create the <see cref="Account"/> for.</param>
        public void CreateRequestForExistingUser(IAccessRequestViewModel request, User user)
        {
            // Store the user from the request.
            RequestUser = user;

            // Create the account from the request.
            RequestAccount = GetAccountFromRequestAndUser(request);
            UnitOfWork.GetRepository<Account>().Save(RequestAccount);

            // Notify relevant users of a new access request submission.
            NotifySubmission(RequestAccount);
        }

        /// <summary>
        /// Marks an <see cref="Account"/> as approved by a <see cref="AccountRole.HeadOfDelegation"/> and sets the <see cref="AccountStatus"/> to <see cref="AccountStatus.AwaitingActivation"/>.
        /// Also notifies the <see cref="AccountRole.GroupManager"/>s of the <see cref="Group"/>.
        /// </summary>
        /// <param name="invoker">The <see cref="User"/> performing the approval.</param>
        /// <param name="actualRole">The actual <see cref="AccountRole"/> of the access request to use.</param>
        public virtual void Approve(User invoker, AccountRole actualRole)
        {
            CheckInvokerCanPerformAction(invoker, AccountRole.HeadOfDelegation);
            CheckAccountStatus(AccountStatus.AwaitingApproval);

            // Validate the account role provided by the Head of Delegation.
            CheckAccountRole(actualRole);

            // Update the account with the actual role to use.
            RequestAccount.Role = actualRole;

            // Mark the account as approved and awaiting activation.
            RequestAccount.Approved = true;
            RequestAccount.Status = AccountStatus.AwaitingActivation;
            RequestAccount.ApprovingUser = invoker;
            RequestAccount.ApprovedDate = DateTimeOffset.UtcNow;
            UnitOfWork.GetRepository<Account>().Save(RequestAccount);

            // Notify the Group Managers of the account's approval.
            var usersToNotify = RequestAccount.Group.GetActiveGroupManagers();
            foreach (var userToNotify in usersToNotify)
            {
                NotificationService.SendNotification(
                    userToNotify.User,
                    RequestAccount.Group,
                    Notification.Categories.Action,
                    $"A Head of Delegation has approved {RequestUser.FullName}'s access request for the group {RequestAccount.Group.Name}. A Group Manager must now activate or reject the access request.",
                    "User",
                    "Pending");
            }
        }

        /// <summary>
        /// Marks an <see cref="Account"/> as activated by a <see cref="AccountRole.GroupManager"/> and sets the <see cref="AccountStatus"/> to <see cref="AccountStatus.Activated"/>.
        /// Also notifies the <see cref="AccountRole.GroupManager"/>s of the <see cref="Group"/>.
        /// </summary>
        /// <param name="invoker">The <see cref="User"/> performing the approval.</param>
        /// <param name="actualRole">The actual <see cref="AccountRole"/> of the access request to use (Only required if the <see cref="Account"/> has skipped <see cref="AccountRole.HeadOfDelegation"/> approval).</param>
        public virtual void Activate(User invoker, AccountRole? actualRole = null)
        {
            CheckInvokerCanPerformAction(invoker, AccountRole.GroupManager);
            CheckAccountStatus(AccountStatus.AwaitingActivation);

            // Has the account not been approved by a Head of Delegation?
            if (RequestAccount.Approved == false)
            {
                // Validate the account role provided by the Group Manager.
                CheckAccountRole(actualRole);

                // Set the account role.
                RequestAccount.Role = actualRole.Value;
            }

            // Activate the account.
            ActivateAccount(invoker);

            // If this is a Head of Delegation account...
            if (RequestAccount.Role == AccountRole.HeadOfDelegation)
            {
                // Which is the first for this group....
                var hods = RequestAccount.Group.GetActiveHeadOfDelegations(RequestAccount.User.GetUserOwner());
                if (hods.Count() == 1 && hods.Single().Id == RequestAccount.Id)
                {
                    // Fetch the User accounts that are awaiting approval, as this account can now approve them.
                    var accountsToUpdate = RequestAccount.Group.Accounts
                        .Where(account =>
                            account.Status == AccountStatus.AwaitingApproval
                            && account.Role == AccountRole.User
                            && account.User.GetUserOwner().Id == RequestAccount.User.GetUserOwner().Id)
                        .ToList();

                    // Also fetch the Head of Delegation accounts that are awaiting activation, as this account can now approve them instead first.
                    accountsToUpdate.AddRange(RequestAccount.Group.Accounts
                        .Where(account =>
                            account.Status == AccountStatus.AwaitingActivation
                            && account.Role == AccountRole.HeadOfDelegation
                            && account.User.GetUserOwner().Id == RequestAccount.User.GetUserOwner().Id));

                    // Mark these accounts as awaiting approval, and notify their approvers that they are awaiting approval.
                    foreach (var account in accountsToUpdate)
                    {
                        account.Status = AccountStatus.AwaitingApproval;
                        UnitOfWork.GetRepository<Account>().Save(account);

                        NotifySubmission(account);
                    }
                }
            }
        }

        /// <summary>
        /// Ensures that the <see cref="Account"/> the workflow is for is in a state that can be rejected.
        /// </summary>
        public void CheckIsRejectable()
        {
            if (RequestAccount.Status != AccountStatus.AwaitingApproval
                && RequestAccount.Status != AccountStatus.AwaitingActivation)
            {
                throw new InvalidAccountStatusException("Account does not have the correct status to be rejected.");
            }
        }

        /// <summary>
        /// Rejects an access request <see cref="Account"/>.
        /// </summary>
        /// <param name="rejector">The <see cref="User"/> performing the rejection.</param>
        /// <param name="reason">Description of why the request is being rejected.</param>
        public void Reject(User rejector, string reason)
        {
            CheckInvokerCanPerformAction(rejector, GetRequiredRoleForRejection());
            CheckIsRejectable();

            // Get values needed for notifications here since account can't be queried after the delete.
            var email = GetRejectionEmail(RequestAccount, rejector, reason);
            var usersToNotify = GetUsersToNotifyOnRejection(rejector);
            var accountGroup = RequestAccount.Group;

            // Delete the account.
            DeletePendingAccount(RequestAccount);

            // Notify the requester of the rejection.
            _mailHandler.SendMessage(email);

            // Notify the other users of the rejection, if the account was already approved.
            foreach (var userToNotify in usersToNotify)
            {
                NotificationService.SendNotification(
                    userToNotify,
                    accountGroup,
                    Notification.Categories.Information,
                    $"{rejector.FullName} has rejected {RequestUser.FullName}'s access request for the group {accountGroup.Name}. The reason was: \"{reason}\".");
            }
        }

        /// <summary>
        /// Gets the default <see cref="AccountStatus"/> for the access request.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> the <see cref="Account"/> is for.</param>
        /// <returns>The default <see cref="AccountStatus"/> for the access request.</returns>
        protected abstract AccountStatus GetDefaultAccountStatus(Group group);

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> requesting access.</param>
        protected virtual void NotifySubmission(Account account)
        {
            // Determine the users to notify based on the account status.
            var usersToNotify = default(IEnumerable<Account>);
            switch (account.Status)
            {
                case AccountStatus.AwaitingApproval:
                    usersToNotify = account.Group.GetActiveHeadOfDelegations(account.User.GetUserOwner());
                    break;
                case AccountStatus.AwaitingActivation:
                    usersToNotify = account.Group.GetActiveGroupManagers();
                    break;
                default:
                    throw new InvalidAccountStatusException("Account is not in the required state.");
            }

            if (usersToNotify.Any())
            {
                // Send notification to selected users.
                foreach (var user in usersToNotify)
                {
                    NotificationService.SendNotification(
                        user.User,
                        account.Group,
                        Notification.Categories.Action,
                        $"A new access request for the group {account.Group.Name} has been submitted by {account.User.FullName}.",
                        "User",
                        "Pending");
                }
            }
            else if (account.Status == AccountStatus.AwaitingApproval)
            {
                // As the account needs a Head of Delegation to approve it, we instead need to inform the Group Managers that they need to add a suitable Head of Delegation!
                var groupManagers = account.Group.GetActiveGroupManagers();
                foreach (var groupManager in groupManagers)
                {
                    NotificationService.SendNotification(
                        groupManager.User,
                        account.Group,
                        Notification.Categories.Action,
                        $"{account.User.FullName} has requested access for the group '{account.Group.Name}'. " +
                        $"No Head of Delegation account exists for '{account.User.GetUserOwner()}' to approve the account. " +
                        "To approve the account, please add a suitable Head of Delegation.");
                }
            }
            else
            {
                throw new NoNotificationUsersException("No users to notify.");
            }
        }

        /// <summary>
        /// Ensures that the request <see cref="Account"/> has the required <see cref="AccountStatus"/>.
        /// </summary>
        /// <param name="requiredStatus">The required <see cref="AccountStatus"/>.</param>
        protected void CheckAccountStatus(AccountStatus requiredStatus)
        {
            if (RequestAccount.Status != requiredStatus)
            {
                throw new InvalidAccountStatusException("Account does not have the required status.");
            }
        }

        /// <summary>
        /// Ensures that the <see cref="AccountRole"/> is valid.
        /// </summary>
        /// <param name="accountRole">The <see cref="AccountRole"/> to check.</param>
        /// <exception cref="ArgumentException">Thrown if <see cref="AccountRole"/> is invalid.</exception>
        protected void CheckAccountRole(AccountRole? accountRole)
        {
            if (accountRole.HasValue == false)
            {
                throw new ArgumentException($"{nameof(accountRole)} must be provided.", nameof(accountRole));
            }

            var allowedRoles = GetAvailableRoles(RequestAccount);
            if (allowedRoles.Contains(accountRole.Value) == false)
            {
                throw new ArgumentException($"{nameof(accountRole)} is invalid.", nameof(accountRole));
            }
        }

        /// <summary>
        /// Activates an <see cref="Account"/> (and sends the user creation email if membership login does not exist).
        /// </summary>
        protected void ActivateAccount(User invoker)
        {
            // Does the user have a Membership login?
            if (RequestUser.AspNetMembershipId == null)
            {
                // Create user creation token.
                var creationToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
                RequestUser.CreationToken = creationToken;

                // Send user creation email.
                var creationLink = _urlService.GetAbsoluteUrl("User", "CreateFromEmailVerification", new { token = creationToken });
                var email = _mailHandler.NewMailMessageFromSystem(RequestUser.Email, RequestUser.AdditionalEmail);
                email.Subject = "Activate CMS Account";
                email.Body = string.Format(
                    "Your request for access to the {0} group has been activated. " +
                    "You can finish creating your account using the following link: {1}",
                    RequestAccount.Group.Name,
                    creationLink);
                _mailHandler.SendMessage(email);
            }
            else
            {
                // Send notification of account activation.
                NotificationService.SendNotification(
                    RequestUser,
                    RequestAccount.Group,
                    Notification.Categories.Information,
                    string.Format(
                        "Your request for access to the {0} group has been activated. " +
                        "You can now access the group in the CMS.",
                        RequestAccount.Group.Name),
                    "Group",
                    "Index/" + RequestAccount.Group.Id);
            }

            // Set account to activated.
            RequestAccount.Status = AccountStatus.Activated;
            RequestAccount.ActivatingUser = invoker;
            RequestAccount.ActivatedDate = DateTimeOffset.UtcNow;

            // Save the user and account.
            UnitOfWork.GetRepository<User>().Save(RequestUser);
            UnitOfWork.GetRepository<Account>().Save(RequestAccount);
        }

        /// <summary>
        /// Gets the <see cref="SubStatuses"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="SubStatuses"/> if one is specified.</returns>
        private SubStatuses? GetSubStatus(IAccessRequestViewModel request)
        {
            var subStatus = default(SubStatuses?);

            if (request.Status == Statuses.NATO || request.Status == Statuses.National || request.Status == Statuses.MultinationalOrganisation)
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

            if (request.RankId.HasValue)
            {
                natoRankTite = UnitOfWork.GetRepository<NatoRankTitle>().Get(request.RankId.Value);
            }
            else if (request.TitleId.HasValue)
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
                    associatedBody = UnitOfWork.GetRepository<SupportStaff>().Get(request.AssociatedBodyId.Value);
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

            if (request.OrganisationId.HasValue && request.OfficeSymbolId.HasValue)
            {
                // Fetch the Office Symbol and check that it is assigned to the NATO organisation.
                officeSymbol = UnitOfWork.GetRepository<OfficeSymbol>().Get(request.OfficeSymbolId.Value);
                var associatedOrganisationIds = new List<int>();
                associatedOrganisationIds.AddRange(officeSymbol.NatoAgencies.Select(natoAgency => natoAgency.Id));
                associatedOrganisationIds.AddRange(officeSymbol.NatoBodies.Select(natoBody => natoBody.Id));
                if (officeSymbol.IncludesNhqc3s)
                {
                    associatedOrganisationIds.Add((int)NatoOrganisations.NHQC3S);
                }

                if (associatedOrganisationIds.Contains(request.OrganisationId.Value) == false)
                {
                    throw new ArgumentException(
                        $"The {nameof(OfficeSymbol)} {officeSymbol.Name} ({officeSymbol.Id}) is not assigned to organisation ID ({request.OrganisationId}).",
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
        /// Gets the <see cref="MultinationalOrganisation"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="MultinationalOrganisation"/> if one is specified.</returns>
        private MultinationalOrganisation GetMultinationalOrganisation(IAccessRequestViewModel request)
        {
            var multinationalOrganisation = default(MultinationalOrganisation);

            if (request.Status == Statuses.MultinationalOrganisation)
            {
                multinationalOrganisation = UnitOfWork.GetRepository<MultinationalOrganisation>().Get(request.MultinationalOrganisationId.Value);
            }

            return multinationalOrganisation;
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
                    if (request.Status == Statuses.MultinationalOrganisation)
                    {
                        // Use Multinational name.
                        organisationName = UnitOfWork.GetRepository<MultinationalOrganisation>().Get(request.MultinationalOrganisationId.Value).Name;
                    }
                    else
                    {
                        // Not a NATO organisation, use user input.
                        organisationName = request.Organisation;
                    }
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
        /// Gets the <see cref="AccountRole"/> for the access request.
        /// </summary>
        /// <param name="request"><see cref="IAccessRequestViewModel"/> to use.</param>
        /// <returns>The <see cref="AccountRole"/> if one is specified.</returns>
        private AccountRole GetAccountRole(IAccessRequestViewModel request)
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
        /// Checks if the passed <see cref="Models.User"/> can perform the action required.
        /// </summary>
        /// <param name="invoker">The <see cref="Models.User"/> performing the action.</param>
        /// <param name="requiredRole">The <see cref="AccountRole"/> the invoker needs to have.</param>
        private void CheckInvokerCanPerformAction(User invoker, AccountRole requiredRole)
        {
            var canPerformAction = false;

            if (requiredRole == AccountRole.GroupManager)
            {
                canPerformAction = RequestAccount.Group.GetActiveGroupManagers()
                    .Select(account => account.User)
                    .Contains(invoker);
            }
            else if (requiredRole == AccountRole.HeadOfDelegation)
            {
                canPerformAction = RequestAccount.Group.GetActiveHeadOfDelegations(RequestUser.GetUserOwner())
                    .Select(account => account.User)
                    .Contains(invoker);
            }

            // Throw if the invoker cannot perform the action.
            if (canPerformAction == false)
            {
                throw new UnauthorizedAccessException("Invoker does not have the required role.");
            }
        }

        /// <summary>
        /// Checks if a request is to join nhqc3s group or not.
        /// </summary>
        /// <param name="request">The request to check.</param>
        /// <returns>True if the request is for nhqc3s group, false otherwise.</returns>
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
                Delegation = UnitOfWork.GetRepository<Nation>().Get(request.DelegationId.Value),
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
                Country = UnitOfWork.GetRepository<Nation>().Get(request.CountryId),
                MultinationalOrganisation = GetMultinationalOrganisation(request)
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
                User = RequestUser,
                Group = requestedGroup,
                Role = GetAccountRole(request),
                Status = GetDefaultAccountStatus(requestedGroup),
                RequestReason = request.Reason,
                ReceiveEmailActionNotifications = true,
                ReceiveEmailInformationNotifications = true
            };
        }

        /// <summary>
        /// Gets the <see cref="AccountRole"/> an invoker needs to reject the <see cref="Account"/> the workflow is for.
        /// </summary>
        /// <returns><see cref="AccountRole"/> invoker must have.</returns>
        private AccountRole GetRequiredRoleForRejection()
        {
            var requiredRole = default(AccountRole);

            if (RequestAccount.Status == AccountStatus.AwaitingApproval)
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
        /// Gets the email message to send to the user who's account has been rejected.
        /// </summary>
        /// <param name="rejectedAccount">The account being rejected.</param>
        /// <param name="userRejecting">The user which is performing the rejection.</param>
        /// <param name="reason">The reason the account has been rejected.</param>
        /// <returns>MailMessage to send to the user which owns the rejected account.</returns>
        private MailMessage GetRejectionEmail(Account rejectedAccount, User userRejecting, string reason)
        {
            var email = _mailHandler.NewMailMessageFromSystem(
                rejectedAccount.User.Email,
                rejectedAccount.User.AdditionalEmail);
            email.Subject = "CMS Account Rejected";
            email.Body =
                $"Your request for access to the {rejectedAccount.Group.Name} group has been rejected by a group {EnumHelper.GetValueDisplayName<AccountRole>(userRejecting.GetRoleInGroup(rejectedAccount.Group))}. " +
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
            if (RequestAccount.Approved)
            {
                // Get all group managers and HoD's for the same participating entity as the account.
                usersToNotify.AddRange(
                    RequestAccount.Group.GetActiveGroupManagers()
                        .Select(account => account.User));
                usersToNotify.AddRange(
                    RequestAccount.Group.GetActiveHeadOfDelegations(RequestUser.GetUserOwner())
                        .Select(account => account.User));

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
