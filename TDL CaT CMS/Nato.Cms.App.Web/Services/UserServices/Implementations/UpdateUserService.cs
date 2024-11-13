using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Accounts;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Services.ListBuilderService;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.BackgroundTasks;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Logging;
using Group = Nato.Cms.Domain.Models.Group;
using User = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.App.Web.Services.UserServices.Implementations
{
    /// <summary>
    /// Service to handle user updates.
    /// </summary>
    internal class UpdateUserService : IUpdateUserService
    {
        /// <summary>
        /// Service for the interaction with <see cref="Group"/> entities.
        /// </summary>
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Service for working with <see cref="Group"/> entities.
        /// </summary>
        private readonly IGroupService _groupService;

        /// <summary>
        /// Service for working with <see cref="Account"/> entities.
        /// </summary>
        private readonly IAccountService _accountService;

        /// <summary>
        /// Service for building select lists.
        /// </summary>
        private readonly IListBuilderService _listBulderService;

        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Writes messages to the log.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// Factory for generating work flows for an <see cref="IAccessRequestViewModel"/>.
        /// </summary>
        private readonly AccessRequestWorkflowFactory _accessRequestWorkflowFactory;

        /// <summary>
        /// Service for running background tasks.
        /// </summary>
        private readonly IUserBackgroundTaskService _userBackgroundTasksService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUserService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="notificationService">Service for interaction with <see cref="Notification"/> entities.</param>
        /// <param name="groupService">Service for interaction with <see cref="Group"/> entities.</param>
        /// <param name="accountService">Service for interaction with <see cref="Account"/> entities.</param>
        /// <param name="listBuilderService">Service for building select lists.</param>
        /// <param name="urlService">Service to create system specific URLs.</param>
        /// <param name="mailHandler">Service for sending messages to users.</param>
        /// <param name="logger">Service for writing log messages.</param>
        /// <param name="userBackgroundTasksService">Service for running background tasks.</param>
        public UpdateUserService(
            UnitOfWork unitOfWork,
            INotificationService notificationService,
            IGroupService groupService,
            IAccountService accountService,
            IListBuilderService listBuilderService,
            IUrlService urlService,
            IMailHandler mailHandler,
            ILogger logger,
            IUserBackgroundTaskService userBackgroundTasksService)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
            _notificationService = notificationService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null");
            _groupService = groupService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null");
            _accountService = accountService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null");
            _listBulderService = listBuilderService
                ?? throw new ArgumentNullException(nameof(notificationService), "Cannot be null");
            _accessRequestWorkflowFactory = new AccessRequestWorkflowFactory(unitOfWork, urlService, mailHandler);
            _logger = logger
                ?? throw new ArgumentNullException(nameof(logger), "Cannot be null");
            _userBackgroundTasksService = userBackgroundTasksService
                ?? throw new ArgumentNullException(nameof(userBackgroundTasksService), "Cannot be null");
        }

        /// <inheritdoc/>
        public User UpdateUser(User currentUser, UserDetailsViewModel viewModel)
        {
            var userToUpdate = _unitOfWork.GetRepository<User>().Get(viewModel.Id);

            if ((viewModel.Status == Statuses.National || viewModel.Status == Statuses.Industry)
                && ((userToUpdate.Delegation != null && viewModel.DelegationId != userToUpdate.Delegation.Id)
                || (userToUpdate.Delegation == null && viewModel.DelegationId != userToUpdate.Nationality.Id)))
            {
                // Start background task
                if (_userBackgroundTasksService.HasActiveBackgroundTask(userToUpdate) != true)
                {
                    var jobId = BackgroundJob.Enqueue(() => _userBackgroundTasksService.TryStartDocumentsCheckedOutTask(currentUser.Id, userToUpdate.Id, true));
                }

                var groupAccounts = GetGroupAccounts(viewModel.Id);

                foreach (Account account in groupAccounts)
                {
                    if (_accountService.IsLastHodOfParticipatingEntity(account))
                    {
                        throw new ModelInvalidException("Account", "Cannot delete account. A replacement Head of Delegation is required.");
                    }
                    else
                    {
                        using (var transaction = GetDbTransaction())
                        {
                            try
                            {
                                var accountGroup = account.Group;
                                var accountRole = account.Role;
                                _unitOfWork.GetRepository<Account>().Delete(account.Id);
                                var accessRequest = AccessRequest.CreateAccessRequestForExistingUser(userToUpdate, accountGroup);
                                var defaultDelegation = userToUpdate.Delegation != null ? userToUpdate.Delegation.Abbreviation : userToUpdate.Nationality.Abbreviation;
                                accessRequest.Reason = $"The user is moving from the {defaultDelegation} delegation";
                                accessRequest.UserType = accountRole;
                                var workflow = _accessRequestWorkflowFactory.GetWorkflowFromAccessRequest(accessRequest);
                                workflow.CreateRequestForExistingUser(accessRequest, userToUpdate);
                                transaction.Commit();
                            }
                            catch (Exception e)
                            {
                                var test = e;
                                transaction.Rollback();
                                throw;
                            }
                        }
                    }
                }
            }

            userToUpdate = UpdateUserRecord(currentUser, userToUpdate, viewModel);

            return userToUpdate;
        }

        /// <inheritdoc/>
        public UpdateUserConfirmationViewModel GetUpdatedUserDetails(User currentUser, UserDetailsViewModel userDetailsViewModel)
        {
            var user = _unitOfWork.GetRepository<User>().Get(userDetailsViewModel.Id);
            var groupAccounts = GetGroupAccounts(userDetailsViewModel.Id);
            var existingDelegationName = user.TryGetDefaultDelegation() != null ? user.TryGetDefaultDelegation().Name : string.Empty;
            var showDelegationChangeWarning = false;
            var candidateHods = new List<NominateHodViewModel>();

            if (
                (userDetailsViewModel.Status == Statuses.National || userDetailsViewModel.Status == Statuses.Industry)
                && ((user.Delegation != null && userDetailsViewModel.DelegationId != user.Delegation.Id)
                || (user.Delegation == null && userDetailsViewModel.DelegationId != user.Nationality.Id)))
            {
                showDelegationChangeWarning = true;

                foreach (Account account in groupAccounts)
                {
                    if (_accountService.IsLastHodOfParticipatingEntity(account))
                    {
                        var candidateHod = new NominateHodViewModel
                        {
                            AccountId = account.Id,
                            DelegationName = existingDelegationName,
                            GroupName = account.Group.Name,
                            Nominees = _listBulderService.GetCandidateHods(account)
                        };

                        candidateHods.Add(candidateHod);
                    }
                    // delete
                    // request
                }
            }

            var nationRepository = _unitOfWork.GetRepository<Nation>();
            var rankTitleRepository = _unitOfWork.GetRepository<NatoRankTitle>();

            var updateUserConfirmationViewModel = new UpdateUserConfirmationViewModel
            {
                Nationality = userDetailsViewModel.NationId != 0 ? nationRepository.Get(userDetailsViewModel.NationId).Name : string.Empty,
                Delegation = userDetailsViewModel.DelegationId != null ? nationRepository.Get(userDetailsViewModel.DelegationId.Value).Name : string.Empty,
                WorkingEntity = userDetailsViewModel.Status?.GetDisplayName(),
                NatoOrganisation = userDetailsViewModel.NatoOrganisationName != null ? userDetailsViewModel.NatoOrganisationName : string.Empty,
                SupportStaff = userDetailsViewModel.SupportStaffName != null ? userDetailsViewModel.SupportStaffName : string.Empty,
                SubStatus = userDetailsViewModel.SubStatus?.GetDisplayName(),
                MilitaryService = userDetailsViewModel.MilitaryServiceId != null ? _unitOfWork.GetRepository<MilitaryService>().Get(userDetailsViewModel.MilitaryServiceId.Value).Name : string.Empty,
                Rank = userDetailsViewModel.RankId != null ? rankTitleRepository.Get(userDetailsViewModel.RankId.Value).Name : string.Empty,
                Title = userDetailsViewModel.TitleId != null ? rankTitleRepository.Get(userDetailsViewModel.TitleId.Value).Name : string.Empty,
                FirstName = userDetailsViewModel.FirstName,
                LastName = userDetailsViewModel.LastName,
                Organisation = userDetailsViewModel.Organisation,
                Position = userDetailsViewModel.Position,
                EmailAddress = user.Email, // fix for the incoming email address not binding
                AdditionalEmailAddress = userDetailsViewModel.AdditionalEmail,
                NsnDsn = userDetailsViewModel.NsnDsn,
                Phone = userDetailsViewModel.Phone,
                Fax = userDetailsViewModel.Fax,
                AddressLine1 = userDetailsViewModel.AddressLine1,
                AddressLine2 = userDetailsViewModel.AddressLine2,
                AddressLine3 = userDetailsViewModel.AddressLine3,
                City = userDetailsViewModel.City,
                State = userDetailsViewModel.State,
                ZipCode = userDetailsViewModel.ZipCode,
                Country = nationRepository.Get(userDetailsViewModel.CountryId).Name,
                ShowDelegationChangeWarning = showDelegationChangeWarning,
                GroupAccounts = groupAccounts.Count,
                ExistingDelegation = existingDelegationName,
                CandidateHods = candidateHods
            };

            return updateUserConfirmationViewModel;
        }

        /// <summary>
        /// Updates the variables in the passed User using data within the passed User view model.
        /// </summary>
        /// <param name="currentUser">The logged in <see cref="User"/></param>
        /// <param name="userToUpdate">The <see cref="User"/> record being updated</param>
        /// <param name="viewModel">The view model containing the new data for the user</param>
        /// <returns>An updated <see cref="User"/> model</returns>
        private User UpdateUserRecord(User currentUser, User userToUpdate, UserDetailsViewModel viewModel)
        {
            var nationality = _unitOfWork.GetRepository<Nation>().Get(viewModel.NationId);
            userToUpdate.Nationality = nationality;

            if (viewModel.Status == Statuses.National)
            {
                var delegation = _unitOfWork.GetRepository<Nation>().Get(viewModel.DelegationId.Value);
                userToUpdate.Delegation = delegation;
            }


            if (viewModel.SuperUser &&
                userToUpdate.IsNatoSupportStaff() == false)
            {
                throw new InvalidSuperUserException("Only NHQC3S Support Staff can be super users.");
            }

            var rankOrTitle = _unitOfWork.GetRepository<NatoRankTitle>().Get(GetRankTitleId(viewModel));

            var natoGrade = default(NatoRankTitle);
            if (viewModel.NatoGradeId.HasValue)
            {
                natoGrade = _unitOfWork.GetRepository<NatoRankTitle>().Get(viewModel.NatoGradeId.Value);
            }

            if (viewModel.SubStatus == SubStatuses.Military)
            {
                var militaryService = viewModel.MilitaryServiceId != null
                    ? _unitOfWork.GetRepository<MilitaryService>().Get(viewModel.MilitaryServiceId.Value)
                    : null;
                userToUpdate.MilitaryService = militaryService;
            }
            else
            {
                userToUpdate.MilitaryService = null;
            }

            var country = _unitOfWork.GetRepository<Nation>().Get(viewModel.CountryId);

            userToUpdate.Status = viewModel.Status.Value;
            userToUpdate.SubStatus = viewModel.SubStatus;

            userToUpdate.NatoRankTitle = rankOrTitle;
            userToUpdate.NatoGrade = natoGrade;
            userToUpdate.LastName = viewModel.LastName;
            userToUpdate.FirstName = viewModel.FirstName;

            if (userToUpdate.OrganisationId != null)
            {
                userToUpdate.Organisation = userToUpdate.AssociatedBody.Name;

                // Assign current office symbol to a variable to force EF to lazy load the object.
                // If this is not done the navigation property doesn't actually update when saved.
                var currentOfficeSymbol = userToUpdate.OfficeSymbol;
                userToUpdate.OfficeSymbol = (viewModel.OfficeSymbolId.HasValue)
                    ? _unitOfWork.GetRepository<OfficeSymbol>().Get(viewModel.OfficeSymbolId.Value)
                    : null;
            }
            else
            {
                userToUpdate.Organisation = viewModel.Organisation;
            }

            userToUpdate.Position = viewModel.Position;

            userToUpdate.AdditionalEmail = viewModel.AdditionalEmail;
            userToUpdate.NsnDsn = viewModel.NsnDsn;
            userToUpdate.Phone = viewModel.Phone;
            userToUpdate.Fax = viewModel.Fax;

            userToUpdate.AddressLine1 = viewModel.AddressLine1;
            userToUpdate.AddressLine2 = viewModel.AddressLine2;
            userToUpdate.AddressLine3 = viewModel.AddressLine3;
            userToUpdate.City = viewModel.City;
            userToUpdate.State = viewModel.State;
            userToUpdate.ZipCode = viewModel.ZipCode;
            userToUpdate.Country = country;

            // Only super users can update the status of another super user.
            // var currentUser = GetCurrentUser();
            if (currentUser.SuperUser && currentUser.Id != userToUpdate.Id)
            {
                userToUpdate.SuperUser = viewModel.SuperUser;
            }

            return userToUpdate;
        }

        /// <summary>
        /// Gets the RankTitleId from RankId or TitleId, depending on which was selected.
        /// </summary>
        /// <param name="model">Request Access data to get the ID from.</param>
        /// <returns>The RankTitleId from the passed view model.</returns>
        private int GetRankTitleId(UserDetailsViewModel model)
        {
            var rankTitleId = default(int);

            if (model.RankId != null)
            {
                rankTitleId = model.RankId.Value;
            }
            else
            {
                rankTitleId = model.TitleId.Value;
            }

            return rankTitleId;
        }

        /// <summary>
        /// Updates the <see cref="Group"/> <see cref="Account"/>s of the user being updated.
        /// </summary>
        /// <param name="userId">The identifier of the <see cref="User"/> being updated</param>
        private List<Account> GetGroupAccounts(int userId)
        {
            var groupAccounts = _unitOfWork.GetRepository<Account>().Get()
                .Where(account => account.UserId == userId && account.Archived == false);
            return groupAccounts.ToList();
        }

        /// <summary>
        /// Processes a request to join a group.
        /// </summary>
        /// <param name="model">View model containing information regarding the access request.</param>
        private void RequestAccess(RequestAccountViewModel model)
        {
            /*
                try
                {
                    var group = _groupService.GetActiveGroup(model.GroupId);

                    var currentUser = GetCurrentUser();
                    ValidateUserType(GetCurrentUser(), group, model.UserType);

                    using (var transaction = UnitOfWork.GetRepository<User>().BeginTransaction())
                    {
                        try
                        {
                            var accessRequest = AccessRequest.CreateAccessRequestForExistingUser(currentUser, group);
                            accessRequest.Reason = model.Reason;
                            accessRequest.UserType = model.UserType;

                            var workflow = _accessRequestWorkflowFactory.GetWorkflowFromAccessRequest(accessRequest);

                            workflow.CreateRequestForExistingUser(accessRequest, GetCurrentUser());

                            transaction.Commit();
                        }
                        catch (SmtpException exception)
                        {
                            transaction.Rollback();

                            Logger.Fatal(exception.Message);

                            result = GetErrorAlertView(
                                "Unable To Send Email",
                                "Unable to send email. If problems persist contact system support.",
                                string.Empty);
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
                catch (EntityNotFoundException)
                {
                    result = GetErrorAlertView(
                        "Group Not Found",
                        "The requested group could not be found.",
                        string.Empty);
                }
                catch (InvalidGroupJoinRequestException ex)
                {
                    result = GetErrorAlertView(
                        "Cannot join group",
                        ex.Message,
                        string.Empty);
                }
                catch (GroupAccountExistsException)
                {
                    result = GetErrorAlertView(
                        "Group Account Exists",
                        "You already have an account for this group.",
                        string.Empty);
                }

            return result;
            */
        }

        /// <summary>
        /// Delete the account, validating that a new <see cref="AccountRole.HeadOfDelegation"/> has been selected if necessary.
        /// </summary>
        /// <param name="viewModel">View model containing details of the delete operation.</param>
        /// <param name="accountBeingDeleted">The account that is being deleted.</param>
        /// <exception cref="ModelInvalidException">
        /// Thrown if a <see cref="DeleteAccountViewModel.SelectedHod"/> has not been selected when required.
        /// </exception>
        private void DeleteAccount(DeleteAccountViewModel viewModel, Account accountBeingDeleted)
        {
            if (_accountService.IsLastHodOfParticipatingEntity(accountBeingDeleted))
            {
                    throw new ModelInvalidException(nameof(viewModel.SelectedHod), "A new Head of Delegation is required.");
            }
            else
            {
                _accountService.Delete(accountBeingDeleted);
            }
        }

        /// <summary>
        /// Gets a new database transaction context.
        /// </summary>
        /// <returns>New DbContextTransaction via the repository facade.</returns>
        private ITransaction GetDbTransaction()
        {
            return _unitOfWork.GetRepository<User>().BeginTransaction();
        }
    }
}