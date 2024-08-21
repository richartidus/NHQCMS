using System;
using System.Linq;
using System.Net.Mail;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.RequestAccess;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Services.ListBuilderService;
using Nato.Cms.App.Web.Services.ListBuilderService.Implementations;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.RequestAccessService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling actions relating to access requests.
    /// </summary>
    [AllowAnonymous]
    [RequireNotAuthenticated]
    public class RequestAccessController : CmsController
    {
        /// <summary>
        /// Handler to use for sending emails.
        /// </summary>
        private readonly IMailHandler _mailHandler;

        /// <summary>
        /// Service for working with URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Service for working with access requests.
        /// </summary>
        private readonly RequestAccessService _requestAccessService;

        /// <summary>
        /// Access request factory for generating access requests workflows.
        /// </summary>
        private readonly AccessRequestWorkflowFactory _accessRequestFactory;

        /// <summary>
        /// Service to use when working with SharePoint <see cref="Web"/>s.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Service for interaction with <see cref="NatoRankTitle"/> entities.
        /// </summary>
        private readonly INatoRankTitleService _natoRankTitleService;

        /// <summary>
        /// Service for interaction with <see cref="Nation"/> entities.
        /// </summary>
        private readonly INationService _nationService;

        /// <summary>
        /// Service for interaction with <see cref="NatoAgency"/> entities.
        /// </summary>
        private readonly INatoAgencyService _natoAgencyService;

        /// <summary>
        /// Service for interaction with <see cref="SupportStaff"/> entities.
        /// </summary>
        private readonly ISupportStaffService _supportStaffService;

        /// <summary>
        /// Service for interaction with <see cref="MultinationalOrganisation"/> entities.
        /// </summary>
        private readonly IMultinationalOrganisationService _multinationalOrganisationService;

        /// <summary>
        /// Service for interaction with <see cref="NatoBody"/> entities.
        /// </summary>
        private readonly INatoBodyService _natoBodyService;

        /// <summary>
        /// Permission Checker.
        /// </summary>
        private readonly PermissionChecker _permissionChecker;

        /// <summary>
        /// Service for building select lists.
        /// </summary>
        private readonly IListBuilderService _listBuilderService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestAccessController"/> class.
        /// </summary>
        /// <param name="logger">Service for adding log entries.</param>
        /// <param name="unitOfWork">Repositories to use for data access.</param>
        /// <param name="urlService">Service to create system specific URLs.</param>
        /// <param name="mailHandler">Service for sending messages to users.</param>
        /// <param name="sharePointWebService">Service for working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        /// <param name="natoRankTitleService">Service for interaction with <see cref="NatoRankTitle"/> entities.</param>
        /// <param name="nationService">Service for interaction with <see cref="Nation"/> entities.</param>
        /// <param name="natoAgencyService">Service for interaction with <see cref="NatoAgency"/> entities.</param>
        /// <param name="supportStaffService">Service for interaction with <see cref="SupportStaff"/> entities.</param>
        /// <param name="multinationalOrganisationService">Service for interaction with <see cref="MultinationalOrganisation"/> entities.</param>
        /// <param name="natoBodyService">Service for interaction with <see cref="NatoBody"/> entities.</param>
        /// <param name="listBuilderService">Service for building select lists.</param>
        public RequestAccessController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler,
            ISharePointWebService sharePointWebService,
            INatoRankTitleService natoRankTitleService,
            INationService nationService,
            INatoAgencyService natoAgencyService,
            ISupportStaffService supportStaffService,
            IMultinationalOrganisationService multinationalOrganisationService,
            INatoBodyService natoBodyService,
            PermissionChecker permissionChecker,
            IListBuilderService listBuilderService)
            : base(logger, unitOfWork)
        {
            _accessRequestFactory = new AccessRequestWorkflowFactory(unitOfWork, urlService, mailHandler);
            _requestAccessService = new RequestAccessService(unitOfWork);
            _urlService = urlService
                ?? throw new ArgumentNullException(nameof(urlService), "Cannot be null.");
            _mailHandler = mailHandler
                ?? throw new ArgumentNullException(nameof(mailHandler), "Cannot be null.");
            _sharePointWebService = sharePointWebService
                ?? throw new ArgumentNullException(nameof(sharePointWebService), "Cannot be null.");
            _natoRankTitleService = natoRankTitleService
                ?? throw new ArgumentNullException(nameof(natoRankTitleService), "Cannot be null.");
            _nationService = nationService
                ?? throw new ArgumentNullException(nameof(nationService), "Cannot be null.");
            _natoAgencyService = natoAgencyService
                ?? throw new ArgumentNullException(nameof(natoAgencyService), "Cannot be null.");
            _supportStaffService = supportStaffService
                ?? throw new ArgumentNullException(nameof(supportStaffService), "Cannot be null.");
            _multinationalOrganisationService = multinationalOrganisationService
                ?? throw new ArgumentNullException(nameof(multinationalOrganisationService), "Cannot be null.");
            _natoBodyService = natoBodyService
                ?? throw new ArgumentNullException(nameof(natoBodyService), "Cannot be null.");
            _urlService = urlService
                ?? throw new ArgumentNullException(nameof(urlService), "Cannot be null.");
            _mailHandler = mailHandler
                ?? throw new ArgumentNullException(nameof(mailHandler), "Cannot be null.");
            _sharePointWebService = sharePointWebService
                ?? throw new ArgumentNullException(nameof(sharePointWebService), "Cannot be null.");
            _permissionChecker = permissionChecker
                ?? throw new ArgumentNullException(nameof(permissionChecker), "Cannot be null.");
            _listBuilderService = listBuilderService
                ?? throw new ArgumentNullException(nameof(listBuilderService), "Cannot be null.");
        }

        /// <summary>
        /// Gets the form for a new user to request access to the system.
        /// </summary>
        /// <returns>View containing the request access form.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var model = GetModelWithPopulatedSelectLists(new AccessRequestViewModel());
            return View("Index", model);
        }

        /// <summary>
        /// Processes a request for access to the CMS.
        /// </summary>
        /// <param name="model">The form data submitted by the user.</param>
        /// <returns>Redirect to login on success or same form on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(AccessRequestViewModel model)
        {
            var view = default(ActionResult);
            var validationResult = new AccessRequestValidator(model, UnitOfWork, _sharePointWebService, _permissionChecker).Validate();

            if (!ModelState.IsValid || !validationResult.IsValid)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "One or more fields have errors. Correct them and send the request again.");
                AddValidationResultErrorsToModelState(validationResult);
                view = GetRequestAccessViewWithPopulatedModel(model);
            }
            else
            {
                using (var transaction = NewDbTransaction())
                {
                    try
                    {
                        var workflow = _accessRequestFactory.GetWorkflowFromAccessRequest(model);

                        workflow.CreateRequest(model);

                        transaction.Commit();
                        view = RedirectToLoginWithPendingSuccessMessage();
                    }
                    catch (SmtpException exception)
                    {
                        transaction.Rollback();

                        Logger.Fatal(exception.Message);

                        ModelState.AddModelError(
                            string.Empty,
                            "Unable to send email. If problems persist contact system support.");
                        AddValidationResultErrorsToModelState(validationResult);

                        view = GetRequestAccessViewWithPopulatedModel(model);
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
        /// Method for getting the confirm user details modal for those requesting access to the system.
        /// </summary>
        /// <param name="model">The model to build the return model with.</param>
        /// <returns>The confirm user details modal.</returns>
        [HttpGet]
        public ActionResult ConfirmUserDetailsModal(AccessRequestViewModel model)
        {
            var returnResult = default(ActionResult);

            var builder = new ConfirmUserDetailsViewModelBuilder(
                _nationService,
                _natoRankTitleService,
                _natoAgencyService,
                _supportStaffService,
                _multinationalOrganisationService,
                _natoBodyService);
            var viewModel = builder
                .WithViewModel(model)
                .Build();
            returnResult = PartialView("~/Views/RequestAccess/_ConfirmUserDetailsModal.cshtml", viewModel);

            return returnResult;
        }

        /// <summary>
        /// Provide the valid user types available to a user, from their access request.
        /// </summary>
        /// <param name="accessRequest">Access request to derive user types from.</param>
        /// <returns>User types available to a user, from their access request.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult ValidUserTypes(AccessRequestViewModel accessRequest)
        {
            var result = default(JsonContainer);
            try
            {
                var allowedRolesBuilder = new AllowedRolesBuilder(UnitOfWork);

                var allowedRoles = allowedRolesBuilder
                    .SetAccessRequest(accessRequest)
                    .Build();

                result = new JsonContainer
                {
                    Success = true,
                    Values = allowedRoles.Select(role => new
                    {
                        Value = (int)role,
                        Text = EnumHelper.GetValueDisplayName<AccountRole>(role)
                    })
                };
            }
            catch (Exception exception)
            {
                result = new JsonContainer
                {
                    Success = false,
                    ErrorMessage = exception.Message
                };
            }

            return Json(result);
        }

        /// <summary>
        /// Return a JSON result as to whether a specified group contains activated users of a specific nation.
        /// </summary>
        /// <param name="groupId">Id of the group to check if activated users exist for.</param>
        /// <param name="nationId">Id of the nation to check if activated users exist for within a group.</param>
        /// <returns>Boolean value indicating whether the specified group contains activated users of a specific nation.</returns>
        [HttpPost]
        public JsonResult GroupContainsUsersOfNation(int groupId, int nationId)
        {
            var group = GetRepository<Group>().Get(groupId);
            var nation = GetRepository<Nation>().Get(nationId);
            var hasUsers = _requestAccessService.GroupHasUsersExcludingGroupManagers(group, nation);
            var json = new
            {
                HasUsers = hasUsers
            };

            return Json(json);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="MultinationalOrganisation"/>.
        /// </summary>
        /// <returns>Modal contents with form to create new <see cref="MultinationalOrganisation"/>.</returns>
        [HttpGet]
        public PartialViewResult RequestMultinationalOrganisation()
        {
            return PartialView("_RequestMultinationalOrganisation");
        }

        /// <summary>
        /// Processes a request to create a new <see cref="MultinationalOrganisation"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult RequestMultinationalOrganisation(RequestMultinationalOrganisationViewModel viewModel)
        {
            var result = PartialView("_RequestMultinationalOrganisation", viewModel);

            if (ModelState.IsValid)
            {
                // Notify all super user's of the request.
                var superUsers = UnitOfWork.GetRepository<User>().UnderlyingDbSet().Where(user => user.SuperUser);
                foreach (var superUser in superUsers)
                {
                    var email = _mailHandler.NewMailMessageFromSystem(superUser.Email, superUser.AdditionalEmail);
                    email.Subject = "Request New Other NATO / Non-NATO Organisation";
                    email.Body = $@"A new user has requested the following Other NATO / Non-NATO Organisation to be added to the system: '{viewModel.Name}' 
                        {Environment.NewLine}
                        {Environment.NewLine}
                        Once you have added the Other NATO / Non-NATO Organisation, please email {viewModel.Email} to inform them that they can request access.";
                    _mailHandler.SendMessage(email);
                }

                result = PartialView("_RequestMultinationalOrganisationConfirm");
            }

            return result;
        }

        /// <summary>
        /// Adds errors within a AccessRequestValidationResult to the controllers ModelState.
        /// </summary>
        /// <param name="result">The validation result containing errors to add to the ModelState.</param>
        private void AddValidationResultErrorsToModelState(AccessRequestValidationResult result)
        {
            foreach (var error in result.GlobalErrors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            foreach (var error in result.InvalidFields)
            {
                ModelState.AddModelError(error.Key, error.Value);
            }
        }

        /// <summary>
        /// Gets an ActionResult which sets a TempData value and redirect
        /// </summary>
        /// <returns>Redirection to login page with success message.</returns>
        private ActionResult RedirectToLoginWithPendingSuccessMessage()
        {
            TempData["requestAccessSuccess"] = true;
            return RedirectToAction("Login", "User");
        }

        /// <summary>
        /// Populates the passed models SelectLists and returns the Request Access form view using the model.
        /// </summary>
        /// <param name="model">The model to populate.</param>
        /// <returns>View of the Request Access form using the passed model.</returns>
        private ActionResult GetRequestAccessViewWithPopulatedModel(AccessRequestViewModel model)
        {
            var viewModel = GetModelWithPopulatedSelectLists(model);
            return View("Index", viewModel);
        }

        /// <summary>
        /// Gets a new database transaction context.
        /// </summary>
        /// <returns>New DbContextTransaction via the repository facade.</returns>
        private ITransaction NewDbTransaction()
        {
            return GetRepository<User>().BeginTransaction();
        }

        /// <summary>
        /// Gets the RequestAccess view model with the SelectLists filled with database data.
        /// </summary>
        /// <param name="model">The view model containing SelectLists to populate.</param>
        /// <returns>AccessRequestViewModel with populated SelectLists.</returns>
        private AccessRequestViewModel GetModelWithPopulatedSelectLists(AccessRequestViewModel model)
        {
            var viewModelBuilder = new AccessRequestViewModelBuilder(UnitOfWork, _sharePointWebService, _permissionChecker, _listBuilderService);
            viewModelBuilder.SetViewModel(model);

            return viewModelBuilder.Build();
        }
    }
}
