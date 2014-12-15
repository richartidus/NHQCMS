using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Users;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CmsUser = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling actions releating to access requests.
    /// </summary>
    [AllowAnonymous]
    [RequireAnonymous]
    public class RequestAccessController : Controller
    {
        /// <summary>
        /// Repositories to use for DB access.
        /// </summary>
        private readonly RepositoryFacade m_repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// MembershipService to use for working with ASP.NET memberships.
        /// </summary>
        private readonly IMembershipService m_membershipService = default(IMembershipService);

        /// <summary>
        /// ProfileService to use for working with ASP.NET profiles.
        /// </summary>
        private readonly IProfileService m_profileService = default(IProfileService);

        /// <summary>
        /// Create a new RequestAccessController and set repository members.
        /// </summary>
        /// <param name="repositoryFacade">Repositories to use for data access.</param>
        /// <param name="membershipService">Service to access ASP.NET membership data.</param>
        /// <param name="profileService">Service to access ASP.NET profile data.</param>
        public RequestAccessController(RepositoryFacade repositoryFacade, IMembershipService membershipService, IProfileService profileService)
        {
            m_repositoryFacade = repositoryFacade;
            m_membershipService = membershipService;
            m_profileService = profileService;
        }

        /// <summary>
        /// Gets the form for a new user to request access to the system.
        /// </summary>
        /// <returns>View containing the request access form.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var model = GetModelWithPopulatedSelectLists(new RequestAccessViewModel());
            return View(model);
        }

        /// <summary>
        /// Processes a request for access to the CMS.
        /// </summary>
        /// <param name="model">The form data submitted by the user.</param>
        /// <returns>Redirect to login on success or same form on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(RequestAccessViewModel model)
        {
            var view = default(ActionResult);

            if (!ValidateRequestAccessModel(model))
            {
                ModelState.AddModelError(string.Empty, "One or more fields have errors. Correct them and send the request again.");
                view = GetRequestAccessViewWithPopulatedModel(model);
            }
            else
            {
                using (var transaction = NewDbTransaction())
                {
                    try
                    {
                        var requestingUser = CreateAndStoreUser(model);
                        var pendingAccount = CreateAndStorePendingAccount(model, requestingUser);

                        NotifyApprovalUsers(pendingAccount);
                        transaction.Commit();

                        view = RedirectToLoginWithPendingSuccessMessage();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        ModelState.AddModelError(string.Empty, ex.Message);
                        view = GetRequestAccessViewWithPopulatedModel(model);
                    }
                }
            }
            
            return view;
        }

        /// <summary>
        /// Gets an ActionResult which sets a TempData value and redirect
        /// </summary>
        /// <returns></returns>
        private ActionResult RedirectToLoginWithPendingSuccessMessage()
        {
            TempData["requestAccessSuccess"] = true;
            return RedirectToAction("Login", "User");
        }

        /// <summary>
        /// Sends notifications to users who can approve the passed pending account.
        /// </summary>
        /// <param name="pendingAccount">The pending account that needs to be approved.</param>
        private void NotifyApprovalUsers(Account pendingAccount)
        {
            var usersToNotify = new List<SystemUser>();

            if (pendingAccount.Status == Account.AccountStatus.AwaitingHoDApproval)
            {
                usersToNotify = GetGroupNationHoDs(pendingAccount.Group, pendingAccount.User.Nationality);
            }
            else
            {
                usersToNotify = GetGroupManagers(pendingAccount.Group);
            }

            foreach (var userToNotify in usersToNotify)
            {
                NotificationHelper.CreateNotification(m_repositoryFacade.NotificationRepository,
                    userToNotify.CmsUser,Notification.Categories.Action,
                    String.Format("A new access request for the group {0} has been submitted by {1} {2}.",
                        pendingAccount.Group.Name, pendingAccount.User.FirstName, pendingAccount.User.LastName),
                    "User", "Pending");
            }
        }

        /// <summary>
        /// Gets the managers for the passed group.
        /// </summary>
        /// <param name="group">The group to get managers for.</param>
        /// <returns>List of SystemUsers for group managers.</returns>
        private List<SystemUser> GetGroupManagers(Group group)
        {
            var groupManagerAccounts = m_repositoryFacade.AccountRepository.Get().Where(account =>
                account.Role == Account.Roles.Manager
                && Equals(account.Group, group)
                && account.Status == Account.AccountStatus.Activated);

            var managerList = ConvertAccountEnumToSystemUserList(groupManagerAccounts);
            return managerList;
        }

        /// <summary>
        /// Gets the Heads of Delegations for the passed nation within the passed group.
        /// </summary>
        /// <param name="group">The group the nation belongs to.</param>
        /// <param name="nation">The nation the HoDs belong to.</param>
        /// <returns>SystemUser containing the HoD accounts or null if HoD is not found.</returns>
        private List<SystemUser> GetGroupNationHoDs(Group group, Nation nation)
        {
            var accountsOfHoD = m_repositoryFacade.AccountRepository.Get().Where(account =>
                account.Role == Account.Roles.HeadOfDelegation
                && Equals(account.Group, group)
                && Equals(account.User.Nationality, nation)
                && account.Status == Account.AccountStatus.Activated);

            var listOfHoDs = ConvertAccountEnumToSystemUserList(accountsOfHoD);
            return listOfHoDs;
        }

        /// <summary>
        /// Converts an IEnumerable of Account to a List of SystemUser.
        /// </summary>
        /// <param name="accounts">The accounts to convert.</param>
        /// <returns>List of SystemUser accounts.</returns>
        private List<SystemUser> ConvertAccountEnumToSystemUserList(IEnumerable<Account> accounts)
        {
            var userList = new List<SystemUser>();

            foreach (var account in accounts)
            {
                var systemUser = SystemUser.GetByUser(account.User, m_membershipService, m_profileService, m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository);
                userList.Add(systemUser);
            }

            return userList;
        }

        /// <summary>
        /// Creates a new pending account for the passed user and stores it in the database.
        /// </summary>
        /// <param name="model">The model containing the Request Access form data.</param>
        /// <param name="requestingUser">The User requesting an account.</param>
        /// <returns>The pending account that is created for the user.</returns>
        private Account CreateAndStorePendingAccount(RequestAccessViewModel model, CmsUser requestingUser)
        {
            var requestedGroup = m_repositoryFacade.GroupRepository.Get(model.GroupId);
            var usersNationality = requestingUser.Nationality;

            var pendingStatus = GetPendingStatus(requestedGroup, usersNationality);

            var pendingAccount = new Account
            {
                User = requestingUser,
                Group = requestedGroup,
                Status = pendingStatus,
                Role = model.UserType
            };

            m_repositoryFacade.AccountRepository.Save(pendingAccount);

            return pendingAccount;
        }

        /// <summary>
        /// Gets the initial status for the requesting users new account.
        /// </summary>
        /// <param name="group">The group the user is requesting access to.</param>
        /// <param name="nation">The users nationality.</param>
        /// <returns>The users initial account status.</returns>
        private Account.AccountStatus GetPendingStatus(Group group, Nation nation)
        {
            var pendingStatus = default(Account.AccountStatus);

            if (CheckGroupForNationHoD(group, nation))
            {
                pendingStatus = Account.AccountStatus.AwaitingHoDApproval;
            }
            else
            {
                pendingStatus = Account.AccountStatus.AwaitingManagerApproval;
            }

            return pendingStatus;
        }

        /// <summary>
        /// Checks to see if the passed nation has a HoD in the passed group.
        /// </summary>
        /// <param name="group">The group to look for a HoD in.</param>
        /// <param name="nation">The nation to look for a HoD in.</param>
        /// <returns>True if there is a HoD for the nation in the group, false otherwise.</returns>
        private bool CheckGroupForNationHoD(Group group, Nation nation)
        {
            var nationHasHodInGroup = m_repositoryFacade.AccountRepository.Get().Where(account =>
                account.Role == Account.Roles.HeadOfDelegation
                && Equals(account.Group, group)
                && Equals(account.User.Nationality, nation)
                && account.Status == Account.AccountStatus.Activated).Any();

            return nationHasHodInGroup;
        }

        /// <summary>
        /// Creates a new user from the request access form and stores them in the user repository.
        /// </summary>
        /// <param name="model">The Request Access view model to create the user from.</param>
        /// <returns>The created user model.</returns>
        private CmsUser CreateAndStoreUser(RequestAccessViewModel model)
        {
            var requestingUser = GetUserModel(model);
            m_repositoryFacade.UserRepository.Save(requestingUser);

            return requestingUser;
        }

        /// <summary>
        /// Performs validation on the Request Access view model.
        /// </summary>
        /// <param name="model">The Request Access view model to validate.</param>
        /// <returns>True if the model passes validation, false otherwise.</returns>
        private bool ValidateRequestAccessModel(RequestAccessViewModel model)
        {
            var isValid = false;

            if (ModelState.IsValid
                && CheckUserType(model.UserType)
                && ValidateStatusFields(model)
                && CheckAddressFields(model))
            {
                isValid = true;
            }

            return isValid;
        }

        /// <summary>
        /// Checks to see if at least one of house number or additional address info is filled in.
        /// </summary>
        /// <param name="model">Model containing data to validate.</param>
        /// <returns>True if required fields are filled, false otherwise.</returns>
        private bool CheckAddressFields(RequestAccessViewModel model)
        {
            var requiredFieldsFilled = true;

            if (string.IsNullOrWhiteSpace(model.AdditionalAddressInfo) && string.IsNullOrWhiteSpace(model.HouseNo))
            {
                ModelState.AddModelError(string.Empty, "Additional Address Information or House Number is required.");
                requiredFieldsFilled = false;
            }

            return requiredFieldsFilled;
        }

        /// <summary>
        /// Checks the role the user selected as their User Type to see if it was a valid selection for requesting access.
        /// </summary>
        /// <param name="selectedType">The type the user selected.</param>
        /// <returns>True if the selected type is allowed during registration, false otherwise.</returns>
        private bool CheckUserType(Account.Roles selectedType)
        {
            return EnumHelper.CheckIfAttributeExistsOnValue<Account.Roles>(selectedType, typeof(ShowOnRequestAccessPageAttribute));
        }

        /// <summary>
        /// Checks the Status, SubStatus, Title, Rank and NSN/DSN fields for correct values.
        /// </summary>
        /// <param name="model">The Request Access view model to check.</param>
        /// <returns>True if the fields are valid, false otherwise.</returns>
        private bool ValidateStatusFields(RequestAccessViewModel model)
        {
            var subStatusRequired = EnumHelper.CheckIfAttributeExistsOnValue<CmsUser.Statuses>(model.Status, typeof(RequiresSubStatusAttribute));
            if (subStatusRequired && model.SubStatus == null)
            {
                ModelState.AddModelError(string.Empty, "Sub Status is required.");
                return false;
            }

            var nsnRequired = EnumHelper.CheckIfAttributeExistsOnValue<CmsUser.Statuses>(model.Status, typeof(RequiresNsnAttribute));
            if (nsnRequired && model.NsnDsn == null)
            {
                ModelState.AddModelError(string.Empty, "NATO / National Communications Network is required.");
                return false;
            }

            var rankRequired = IsFieldRequired(model, typeof(RequiresRankAttribute), subStatusRequired);
            var titleRequired = IsFieldRequired(model, typeof(RequiresTitleAttribute), subStatusRequired);

            if (rankRequired && model.RankId == null)
            {
                ModelState.AddModelError(string.Empty, "Rank is required.");
                return false;
            }
            else if (titleRequired && model.TitleId == null)
            {
                ModelState.AddModelError(string.Empty, "Title is required.");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks to see if a field has the passed attribute.
        /// </summary>
        /// <param name="model">The model containing the value to check.</param>
        /// <param name="attributeType">The type of attribute to look for on the enum.</param>
        /// <param name="hasSubStatus">Whether to check the status or substatus enum.</param>
        /// <returns>True if the field is required, false otherwise.</returns>
        private bool IsFieldRequired(RequestAccessViewModel model, Type attributeType, bool hasSubStatus)
        {
            var required = false;

            if (hasSubStatus)
            {
                required = EnumHelper.CheckIfAttributeExistsOnValue<CmsUser.SubStatuses>(model.SubStatus, attributeType);
            }
            else
            {
                required = EnumHelper.CheckIfAttributeExistsOnValue<CmsUser.Statuses>(model.Status, attributeType);
            }

            return required;
        }

        /// <summary>
        /// Populates the passed models SelectLists and returns the Request Access form view using the model.
        /// </summary>
        /// <param name="model">The model to populate.</param>
        /// <returns>View of the Request Access form using the passed model.</returns>
        private ActionResult GetRequestAccessViewWithPopulatedModel(RequestAccessViewModel model)
        {
            model = GetModelWithPopulatedSelectLists(model);
            return View(model);
        }

        /// <summary>
        /// Gets a new database transaction context.
        /// </summary>
        /// <returns>New DbContextTransaction via the repository facade.</returns>
        private DbContextTransaction NewDbTransaction()
        {
            return m_repositoryFacade.UserRepository.BeginTransaction();
        }

        /// <summary>
        /// Gets the RequestAccess view model with the SelectLists filled with database data.
        /// </summary>
        /// <param name="model">The view model containing SelectLists to populate.</param>
        /// <returns>RequestAccessViewModel with populated SelectLists.</returns>
        private RequestAccessViewModel GetModelWithPopulatedSelectLists(RequestAccessViewModel model)
        {
            model.Groups = new SelectList(m_repositoryFacade.GroupRepository.Get().OrderBy(group => group.Name), "Id", "Name");
            model.UserTypes = EnumHelper.GetSelectListWithOnlyAttributes<Account.Roles>(typeof(ShowOnRequestAccessPageAttribute));

            model.Titles = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get()
                .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Title)
                .OrderBy(title => title.Name), "Id", "Name");
            model.Ranks = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get()
                .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Rank)
                .OrderBy(title => title.Name), "Id", "Name");

            model.Nations = new SelectList(m_repositoryFacade.ParticipatingEntityRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");

            return model;
        }

        /// <summary>
        /// Gets the RankTitleId from RankId or TitleId, depending on which was selected.
        /// </summary>
        /// <param name="model">Request Access data to get the ID from.</param>
        /// <returns>The RankTitleId from the passed view model.</returns>
        private int GetRankTitleId(RequestAccessViewModel model)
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
        /// Creates a User model using data from a Request Access view model.
        /// </summary>
        /// <param name="model">The model to get the user data from.</param>
        /// <returns>User model from the passed data.</returns>
        private CmsUser GetUserModel(RequestAccessViewModel model)
        {
            var rankTitleId = GetRankTitleId(model);
            var rankOrTitle = m_repositoryFacade.NatoRankTitleRepository.Get(rankTitleId);

            var nationality = m_repositoryFacade.ParticipatingEntityRepository.Get<Nation>(model.NationId);
            var country = m_repositoryFacade.ParticipatingEntityRepository.Get<Nation>(model.CountryId);

            var userModel = new CmsUser
            {
                Status = model.Status.Value,
                SubStatus = model.SubStatus,

                NatoRankTitle = rankOrTitle,
                LastName = model.LastName,
                FirstName = model.FirstName,
                Nationality = nationality,

                Organisation = model.Organisation,
                Position = model.Position,

                Email = model.Email,
                AdditionalEmail = model.Email,

                NsnDsn = model.NsnDsn,
                Phone = model.Phone,
                Fax = model.Fax,
                
                AdditionalAddressInfo = model.AdditionalAddressInfo,
                HouseNo = model.HouseNo,
                Street = model.Street,
                City = model.City,
                State = model.State,
                ZipCode = model.ZipCode,
                Country = country
            };

            return userModel;
        }
    }
}