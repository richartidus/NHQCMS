using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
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
        /// <param name="membershipService">Service to use when working with ASP.NET membership.</param>
        /// <param name="profileService">Service to use when accessing ASP.NET profile data.</param>
        /// <param name="urlService">Service to create system specific URLs.</param>
        /// <param name="mailHandler">Service for sending messages to users.</param>
        public RequestAccessController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService,
            IUrlService urlService,
            IMailHandler mailHandler)
            : base(logger, unitOfWork, membershipService, profileService)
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
            model.UserType = GetCorrectUserType(model);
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
            model.UserTypes =
                WebEnumHelper.GetSelectListWithOnlyAttributes<Role>(typeof(ShowOnRequestAccessPageAttribute));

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

            model.Nations = new SelectList(GetRepository<Nation>().Get().OrderBy(nation => nation.Name), "Id", "Name");

            model.Organisations = new SelectList(GetOrganisations(), "Id", "Name");
            model.SupportStaffs = GetSupportStaffSelectList();

            model.NatoNations = GetRepository<Community>().GetNatoCommunity().Nations;

            model.MilitaryServices = new SelectList(
                GetRepository<MilitaryService>().Get()
                .OrderBy(service => service.Name),
                "Id",
                "Name");

            return model;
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
        /// Gets a list of NATO agencies from the DB with the NHQC3S organisation added to it.
        /// </summary>
        /// <returns>List of NATO agencies.</returns>
        private List<NatoAgency> GetOrganisations()
        {
            var organisations = GetRepository<NatoAgency>().Get().ToList();
            var nhqc3sBody = new NatoBody("NHQC3S", (int)CmsUser.NatoOrganisations.NHQC3S);
            organisations.Add(new NatoAgency("NHQC3S", nhqc3sBody, (int)CmsUser.NatoOrganisations.NHQC3S));
            organisations = organisations.OrderBy(natoBody => natoBody.Name).ToList();

            return organisations;
        }

        /// <summary>
        /// Gets a list of NATO Agencies associated with a senior NATO body.
        /// </summary>
        /// <param name="id">The database ID of the NATO organisation.</param>
        /// <returns>JSON of associated NATO agencies.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public JsonResult GetAssociatedAgencies(int id)
        {
            var result = default(JsonResult);

            var associatedAgencies = GetRepository<NatoAgency>().Get(agency => agency.SeniorNatoBody.Id == id).ToList();

            if (!associatedAgencies.Any())
            {
                var errorModel = new ErrorAlertView
                {
                    Title = "No Associated Agencies",
                    Description = "No associated agencies could be found for the selected NATO body."
                };

                result = errorModel.ErrorJsonResult;
            }
            else
            {
                var container = new JsonContainer
                {
                    Success = true,
                    Values = associatedAgencies
                        .Select(agency => new { agency.Id, agency.Name })
                        .OrderBy(agency => agency.Name)
                };

                result = Json(container);
            }

            return result;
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
        /// Returns a JSON result as to whether a specified support staffs associated group has a Group Manager.
        /// </summary>
        /// <param name="supportStaffId">The Id of the <see cref="SupportStaff"/> to check.</param>
        /// <returns>True or False depending on the outcome.</returns>
        public JsonResult SupportStaffGroupHasGroupManager(int supportStaffId)
        {
            var supportStaff = GetRepository<SupportStaff>().Get(supportStaffId);
            var result = new
            {
                HasGroupManager = _requestAccessService.SupportStaffGroupHasGroupManager(supportStaff)
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Return the correct user type for an access request, depending on whether a group has users of a specified nation.
        /// </summary>
        /// <param name="model">Access request provided from the view.</param>
        /// <returns>The correct user type for an access request.</returns>
        private Role? GetCorrectUserType(AccessRequestViewModel model)
        {
            var userType = model.UserType;
            if (model.GroupId.HasValue)
            {
                var group = GetRepository<Group>().Get(model.GroupId.Value);
                var nation = GetRepository<Nation>().Get(model.NationId);
                var groupHasUsers = _requestAccessService.GroupHasUsersExcludingGroupManagers(group, nation);
                if (!groupHasUsers)
                {
                    userType = Role.NatoHeadOfDelegation;
                }
            }

            return userType;
        }
    }
}
