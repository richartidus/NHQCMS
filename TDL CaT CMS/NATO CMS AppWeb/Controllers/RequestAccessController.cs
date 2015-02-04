using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CmsUser = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling actions relating to access requests.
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
            return View("Index", model);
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

                        var requestAccountViewModel = GetAccountViewModel(model);
                        var pendingAccount = AccountHelper.CreateAndStorePendingAccount(requestAccountViewModel, requestingUser, m_repositoryFacade);
                        AccountHelper.NotifyApprovalUsers(pendingAccount, m_membershipService, m_profileService, m_repositoryFacade);

                        transaction.Commit();
                        view = RedirectToLoginWithPendingSuccessMessage();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            
            return view;
        }

        /// <summary>
        /// Gets an account view model.
        /// </summary>
        /// <param name="accessViewModel">The access view model to convert from.</param>
        /// <returns>Model to use to create an account.</returns>
        private RequestAccountViewModel GetAccountViewModel(RequestAccessViewModel accessViewModel)
        {
            var requestAccountViewModel = new RequestAccountViewModel
            {
                GroupId = (int)accessViewModel.GroupId,
                UserType = (Account.Roles)accessViewModel.UserType
            };

            return requestAccountViewModel;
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

            var modelStateValid = ModelState.IsValid;
            var addressFieldsValid = ValidateAddressLineFields(model);
            var additionalRequiredFieldsValid = ValidateAdditionalFields(model);

            if (modelStateValid
                && addressFieldsValid
                && additionalRequiredFieldsValid)
            {
                isValid = true;
            }

            return isValid;
        }

        /// <summary>
        /// Checks to see if additional required fields are filled in (e.g. fields that appear when Status is changed).
        /// </summary>
        /// <param name="model">The data to check for required fields.</param>
        /// <returns>True if required fields are valid, false otherwise.</returns>
        private bool ValidateAdditionalFields(RequestAccessViewModel model)
        {
            var fieldsValid = false;

            switch (model.Status)
            {
                case CmsUser.Statuses.Military:
                    fieldsValid = ValidateMilitaryFields(model);
                    break;
                case CmsUser.Statuses.Government:
                    fieldsValid = ValidateGovernmentFields(model);
                    break;
                case CmsUser.Statuses.NATO:
                    fieldsValid = ValidateNatoFields(model);
                    break;
                case CmsUser.Statuses.Industry:
                    fieldsValid = ValidateIndustryFields(model);
                    break;
                default:
                    fieldsValid = true;
                    break;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the Military status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        private bool ValidateMilitaryFields(RequestAccessViewModel model)
        {
            var fieldsValid = true;

            if (model.RankId == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.RankId, "Rank is required.");
                fieldsValid = false;
            }
            if (string.IsNullOrWhiteSpace(model.Organisation))
            {
                ModelState.AddModelError<RequestAccessViewModel, string>(fields => fields.Organisation, "Organisation is required.");
                fieldsValid = false;
            }
            if (model.GroupId == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.GroupId, "Group is required.");
                fieldsValid = false;
            }
            if (model.UserType == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, Account.Roles?>(fields => fields.UserType, "User Type is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the Government status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        private bool ValidateGovernmentFields(RequestAccessViewModel model)
        {
            var fieldsValid = true;

            if (model.SubStatus == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, CmsUser.SubStatuses?>(fields => fields.SubStatus, "Sub Status is required.");
                fieldsValid = false;
            }
            if (string.IsNullOrWhiteSpace(model.Organisation))
            {
                ModelState.AddModelError<RequestAccessViewModel, string>(fields => fields.Organisation, "Organisation is required.");
                fieldsValid = false;
            }
            if (model.GroupId == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.GroupId, "Group is required.");
                fieldsValid = false;
            }
            if (model.UserType == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, Account.Roles?>(fields => fields.UserType, "User Type is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the NATO status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        private bool ValidateNatoFields(RequestAccessViewModel model)
        {
            var fieldsValid = true;

            if (model.SubStatus == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, CmsUser.SubStatuses?>(fields => fields.SubStatus, "Sub Status is required.");
                fieldsValid = false;
            }
            if (model.OrganisationId == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.OrganisationId, "NATO Organisation is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the Industry status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        private bool ValidateIndustryFields(RequestAccessViewModel model)
        {
            var fieldsValid = true;

            if (model.TitleId == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.TitleId, "Title is required.");
                fieldsValid = false;
            }
            if (string.IsNullOrWhiteSpace(model.Organisation))
            {
                ModelState.AddModelError<RequestAccessViewModel, string>(fields => fields.Organisation, "Organisation is required.");
                fieldsValid = false;
            }
            if (model.GroupId == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.GroupId, "Group is required.");
                fieldsValid = false;
            }
            if (model.UserType == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, Account.Roles?>(fields => fields.UserType, "User Type is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Checks to see if at least one of address line 1, 2 or 3 is filled in.
        /// </summary>
        /// <param name="model">Model containing data to validate.</param>
        /// <returns>True if required fields are filled, false otherwise.</returns>
        private bool ValidateAddressLineFields(RequestAccessViewModel model)
        {
            var requiredFieldsFilled = true;

            if (string.IsNullOrWhiteSpace(model.AddressLine1)
                && string.IsNullOrWhiteSpace(model.AddressLine2)
                && string.IsNullOrWhiteSpace(model.AddressLine3))
            {
                ModelState.AddModelError(string.Empty, "At least one address line is required.");
                requiredFieldsFilled = false;
            }

            return requiredFieldsFilled;
        }

        /// <summary>
        /// Checks the role the user selected as their User Type to see if it was a valid selection for requesting access.
        /// </summary>
        /// <param name="selectedType">The type the user selected.</param>
        /// <returns>True if the selected type is allowed during registration, false otherwise.</returns>
        private bool ValidateUserType(Account.Roles selectedType)
        {
            var roleIsAllowed = EnumHelper.CheckIfAttributeExistsOnValue<Account.Roles>(selectedType, typeof(ShowOnRequestAccessPageAttribute));

            if (!roleIsAllowed)
            {
                ModelState.AddModelError<RequestAccessViewModel, Account.Roles?>(ex => ex.UserType, "Invalid User Type.");
            }

            return roleIsAllowed;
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
                ModelState.AddModelError<RequestAccessViewModel, CmsUser.SubStatuses?>(ex => ex.SubStatus, "Sub Status is required.");
                return false;
            }

            var rankRequired = IsFieldRequired(model, typeof(RequiresRankAttribute), subStatusRequired);
            var titleRequired = IsFieldRequired(model, typeof(RequiresTitleAttribute), subStatusRequired);

            if (rankRequired && model.RankId == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, int?>(ex => ex.RankId, "Rank is required.");
                return false;
            }
            else if (titleRequired && model.TitleId == null)
            {
                ModelState.AddModelError<RequestAccessViewModel, int?>(ex => ex.TitleId, "Title is required.");
                return false;
            }

            var natoOrganisationRequired = EnumHelper.CheckIfAttributeExistsOnValue<CmsUser.Statuses>(model.Status, typeof(RequiresNatoOrganisationAttribute));
            if (natoOrganisationRequired && model.OrganisationId == null)
            {
                ModelState.AddModelError(string.Empty, "NATO Organisation is required.");
                return false;
            }

            if (model.OrganisationId == (int)CmsUser.NatoOrganisations.NHQC3S && model.AssociatedBodyId == null)
            {
                ModelState.AddModelError(string.Empty, "Support Staff is required.");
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
            return View("Index", model);
        }

        /// <summary>
        /// Gets a new database transaction context.
        /// </summary>
        /// <returns>New DbContextTransaction via the repository facade.</returns>
        private ITransaction NewDbTransaction()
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
            model.Groups = new SelectList(m_repositoryFacade.GroupRepository.Get(group => group.Accounts.Any(account => account.Role == Account.Roles.Manager)).OrderBy(group => group.Name), "Id", "Name");
            model.UserTypes = EnumHelper.GetSelectListWithOnlyAttributes<Account.Roles>(typeof(ShowOnRequestAccessPageAttribute));

            model.Titles = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get()
                .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Title)
                .OrderBy(title => title.Name), "Id", "Name");
            model.Ranks = new SelectList(m_repositoryFacade.NatoRankTitleRepository.Get()
                .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Rank)
                .OrderBy(title => title.Name), "Id", "Name");

            model.Nations = new SelectList(m_repositoryFacade.ParticipatingEntityRepository.Get<Nation>().OrderBy(nation => nation.Name), "Id", "Name");

            model.Organisations = new SelectList(GetOrganisations(), "Id", "Name");
            model.SupportStaffs = new SelectList(m_repositoryFacade.ParticipatingEntityRepository.Get<SupportStaff>()
                .Where(supportStaff => m_repositoryFacade.UserRepository.Get().Any(user => user.AssociatedBody == supportStaff))
                .OrderBy(supportStaff => supportStaff.Name), "Id", "Name");

            return model;
        }

        /// <summary>
        /// Gets a list of NATO organisations from the DB with the NHQC3S organisation added to it.
        /// </summary>
        /// <returns>List of NATO organisations.</returns>
        private List<NatoBody> GetOrganisations()
        {
            var organisations = m_repositoryFacade.ParticipatingEntityRepository.Get<NatoBody>().ToList();
            organisations.Add(new NatoBody("NHQC3S", (int)CmsUser.NatoOrganisations.NHQC3S));
            organisations.OrderBy(natoBody => natoBody.Name);

            return organisations;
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
                AdditionalEmail = model.AdditionalEmail,

                NsnDsn = model.NsnDsn,
                Phone = model.Phone,
                Fax = model.Fax,
                
                AddressLine1 = model.AddressLine1,
                AddressLine2 = model.AddressLine2,
                AddressLine3 = model.AddressLine3,
                City = model.City,
                State = model.State,
                ZipCode = model.ZipCode,
                Country = country
            };

            return userModel;
        }
    }
}