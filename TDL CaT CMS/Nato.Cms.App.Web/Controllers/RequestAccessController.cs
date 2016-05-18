using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using CmsUser = Nato.Cms.Models.Domain.User;
using Nato.Cms.Domain.Services.RequestAccessService;
using Nato.Cms.Domain.Services.SupportStaffServices;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for handling actions relating to access requests.
    /// </summary>
    [AllowAnonymous]
    [RequireAnonymous]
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
        /// Initializes a new instance of the <see cref="RequestAccessController"/> class.
        /// </summary>
        /// <param name="logger">Service for adding log entries.</param>
        /// <param name="unitOfWork">Repositories to use for data access.</param>
        /// <param name="urlService">Service to create system specific URLs.</param>
        /// <param name="mailHandler">Service for sending messages to users.</param>
        public RequestAccessController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler)
            : base(logger, unitOfWork)
        {
            _requestAccessService = new RequestAccessService(unitOfWork);
            _urlService = urlService;
            _mailHandler = mailHandler;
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
            var validationResult = new AccessRequestValidator(model, UnitOfWork).Validate();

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
                        var workflow = AccessRequestFactory.GetWorkflowFromAccessRequest(
                            model,
                            UnitOfWork,
                            _urlService,
                            _mailHandler);

                        workflow.CreateRequest(model);
                        workflow.NotifySubmission();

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
                var allowedRolesBuilder = new AllowedRolesBuilder(
                    GetRepository<Group>(),
                    GetRepository<Nation>(),
                    GetRepository<SupportStaff>());

                var allowedRoles = allowedRolesBuilder
                    .SetAccessRequest(accessRequest)
                    .Build();

                result = new JsonContainer
                {
                    Success = true,
                    Values = allowedRoles.Select(role => new
                    {
                        Value = (int)role,
                        Text = EnumHelper.GetValueDisplayName<Role>(role)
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
        /// <returns></returns>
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
            model = GetModelWithPopulatedSelectLists(model);
            return View("Index", model);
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
            model.Groups =
                new SelectList(
                    GetRepository<Group>()
                        .Get(
                            group =>
                                group.Accounts.Any(
                                    account =>
                                        account.Role == Role.GroupManager &&
                                        account.Status == Account.AccountStatus.Activated))
                        .OrderBy(group => group.Name),
                    "Id",
                    "Name");
            model.UserTypes = GetInitialUserTypes(model);

            model.Titles = new SelectList(
                GetRepository<NatoRankTitle>().Get()
                    .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Title)
                    .OrderBy(title => title.Name),
                "Id",
                "Name");
            model.Ranks = new SelectList(
                GetRepository<NatoRankTitle>().Get()
                    .Where(titleRank => titleRank.RankOrTitle == NatoRankTitle.RankTitle.Rank)
                    .OrderBy(title => title.Name),
                "Id",
                "Name");

            model.Countries = new SelectList(GetRepository<Nation>().Get().OrderBy(nation => nation.Name), "Id", "Name");

            model.OfficeSymbols = GetOfficeSymbolSelectList();
            model.Organisations = new SelectList(GetOrganisations(), "Id", "Name");
            model.SupportStaffs = GetSupportStaffSelectList();

            model.MilitaryServices = new SelectList(
                GetRepository<MilitaryService>().Get()
                .OrderBy(service => service.Name),
                "Id",
                "Name");

            var natoCommunity = GetRepository<Community>().GetNatoCommunity();
            model.Nationalities =
                GetRepository<Nation>()
                .Get()
                .Select(nation => new DataSelectListItem
                    {
                        Value = nation.Id.ToString(),
                        Text = nation.Name,
                        DataAttributes = new Dictionary<string, string> { { "NatoMember", natoCommunity.Nations.Contains(nation).ToString() } }
                    })
                .OrderBy(nation => nation.Text);

            return model;
        }

        /// <summary>
        /// Gets the initial page load select list for the <see cref="IAccessRequest.UserType"/> field.
        /// </summary>
        /// <param name="accessRequest">The access request to get the initial user types for.</param>
        /// <returns>Populated select list for initial page load.</returns>
        /// <remarks>
        /// The select list is changed via JavaScript depending on selections the user makes.
        /// This method only returns the initial select list to show on page load.
        /// </remarks>
        private SelectList GetInitialUserTypes(IAccessRequest accessRequest)
        {
            var allowedRolesBuilder = new AllowedRolesBuilder(
                GetRepository<Group>(),
                GetRepository<Nation>(),
                GetRepository<SupportStaff>());

            var allowedRoles = allowedRolesBuilder
                .SetAccessRequest(accessRequest)
                .Build();

            return WebEnumHelper.GetSelectListFromEnumList(allowedRoles);
        }

        /// <summary>
        /// Get a select list of <see cref="SupportStaff"/> entities, that have a group association.
        /// </summary>
        /// <returns>A select list of <see cref="SupportStaff"/> entities, that have a group association.</returns>
        private SelectList GetSupportStaffSelectList()
        {
            var supportStaffService = new SupportStaffService(UnitOfWork);
            return new SelectList(
                    supportStaffService.GetSupportStaffWithGroups()
                    .OrderBy(supportStaff => supportStaff.Name),
                "Id",
                "Name");
        }

        /// <summary>
        /// Gets an ordered list of NATO <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <returns>List of symbols ordered by alpha.</returns>
        private SelectList GetOfficeSymbolSelectList()
        {
            var orderedOfficeSymbols = GetRepository<OfficeSymbol>().Get().OrderBy(officeSymbol => officeSymbol.Name);
            return new SelectList(orderedOfficeSymbols, "Id", "Name");
        }

        /// <summary>
        /// Gets a list of NATO agencies from the DB with the NHQC3S organisation added to it.
        /// </summary>
        /// <returns>List of NATO agencies.</returns>
        private List<NatoAgency> GetOrganisations()
        {
            var organisations = GetRepository<NatoAgency>().Get().ToList();
            var nhqc3sBody = new NatoBody("NHQC3S", (int)NatoOrganisations.NHQC3S);
            organisations.Add(new NatoAgency("NHQC3S", nhqc3sBody, (int)NatoOrganisations.NHQC3S));
            organisations = organisations.OrderBy(natoBody => natoBody.Name).ToList();

            return organisations;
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
    }
}
