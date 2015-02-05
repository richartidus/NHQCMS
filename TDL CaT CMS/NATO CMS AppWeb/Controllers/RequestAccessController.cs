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

                        var isSupportStaffRequest = model.OrganisationId == (int)CmsUser.NatoOrganisations.NHQC3S;
                        var pendingAccount = AccountHelper.CreateAndStorePendingAccount(requestAccountViewModel, requestingUser, m_repositoryFacade, isSupportStaffRequest);
                        AccountHelper.NotifyApprovalUsers(pendingAccount, m_membershipService, m_profileService, m_repositoryFacade, isSupportStaffRequest);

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
            var requestAccountViewModel = new RequestAccountViewModel();

            if (accessViewModel.OrganisationId == (int)CmsUser.NatoOrganisations.NHQC3S)
            {
                requestAccountViewModel.GroupId = m_repositoryFacade.GroupRepository.Get(group => group.SupportStaffId == accessViewModel.AssociatedBodyId).First().Id;
                requestAccountViewModel.UserType = Account.Roles.Manager;
            }
            else
            {
                requestAccountViewModel.GroupId = (int)accessViewModel.GroupId;
                requestAccountViewModel.UserType = (Account.Roles)accessViewModel.UserType;
            }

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
            var addressFieldsValid = RequestAccessValidationHelper.ValidateAddressLineFields(model, ModelState);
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
                    fieldsValid = RequestAccessValidationHelper.ValidateMilitaryFields(model, ModelState);
                    break;
                case CmsUser.Statuses.Government:
                    fieldsValid = RequestAccessValidationHelper.ValidateGovernmentFields(model, ModelState);
                    break;
                case CmsUser.Statuses.NATO:
                    fieldsValid = RequestAccessValidationHelper.ValidateNatoFields(model, ModelState);
                    break;
                case CmsUser.Statuses.Industry:
                    fieldsValid = RequestAccessValidationHelper.ValidateIndustryFields(model, ModelState);
                    break;
                default:
                    fieldsValid = true;
                    break;
            }

            if (model.SubStatus != null)
            {
                fieldsValid = RequestAccessValidationHelper.ValidateSubStatus(model, ModelState);
            }

            if (model.OrganisationId != null)
            {
                fieldsValid = RequestAccessValidationHelper.ValidateNatoOrganisation(model, ModelState);
            }

            return fieldsValid;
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

            var associatedBody = GetAssociatedBody(model);

            var userModel = new CmsUser
            {
                Status = model.Status.Value,
                SubStatus = GetSubStatus(model),

                NatoRankTitle = rankOrTitle,
                LastName = model.LastName,
                FirstName = model.FirstName,
                Nationality = nationality,

                AssociatedBody = GetAssociatedBody(model),
                Organisation = GetOrganisation(model),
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

        /// <summary>
        /// Gets the organisation the user has selected or entered.
        /// </summary>
        /// <param name="model">View model to get the data from.</param>
        /// <returns>String representation of the selected organisation.</returns>
        private string GetOrganisation(RequestAccessViewModel model)
        {
            var organisation = string.Empty;

            if (model.OrganisationId == (int)CmsUser.NatoOrganisations.NHQC3S)
            {
                var supportStaffGroup = m_repositoryFacade.ParticipatingEntityRepository.Get<SupportStaff>((int)model.AssociatedBodyId);
                organisation = supportStaffGroup.Name;
            }
            else if (model.OrganisationId != null)
            {
                var natoBody = m_repositoryFacade.ParticipatingEntityRepository.Get<NatoBody>((int)model.OrganisationId);
                organisation = natoBody.Name;
            }
            else
            {
                organisation = model.Organisation;
            }

            return organisation;
        }

        /// <summary>
        /// Gets the SubStatus value from the passed request.
        /// </summary>
        /// <param name="model">Model to get SubStatus from.</param>
        /// <returns>Chosen sub status if it is required, null otherwise.</returns>
        private User.SubStatuses? GetSubStatus(RequestAccessViewModel model)
        {
            var subStatus = default(User.SubStatuses?);

            if (model.Status == CmsUser.Statuses.Military || model.Status == CmsUser.Statuses.Industry)
            {
                subStatus = null;
            }
            else
            {
                subStatus = model.SubStatus;
            }

            return subStatus;
        }

        /// <summary>
        /// Gets the associated body from the model request.
        /// </summary>
        /// <param name="model">The view model to get the data from.</param>
        /// <returns>Associated body if user selected one, null otherwise.</returns>
        private ParticipatingEntity GetAssociatedBody(RequestAccessViewModel model)
        {
            var associatedBody = default(ParticipatingEntity);

            if (model.OrganisationId == null)
            {
                associatedBody = null;
            }
            else if (model.OrganisationId != (int)CmsUser.NatoOrganisations.NHQC3S)
            {
                associatedBody = m_repositoryFacade.ParticipatingEntityRepository.Get<NatoBody>((int)model.OrganisationId);
            }
            else if(model.OrganisationId == (int)CmsUser.NatoOrganisations.NHQC3S)
            {
                associatedBody = m_repositoryFacade.ParticipatingEntityRepository.Get<SupportStaff>((int)model.AssociatedBodyId);
            }

            return associatedBody;
        }
    }
}