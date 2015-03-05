using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web.Mvc;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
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
        /// Service for working with URLs.
        /// </summary>
        private readonly IUrlService m_urlService = default(IUrlService);

        /// <summary>
        /// Handler to use for sending emails.
        /// </summary>
        private readonly IMailHandler m_mailHandler = default(IMailHandler);

        /// <summary>
        /// Service for storing log messages.
        /// </summary>
        private readonly ILogger m_logger = default(ILogger);

        /// <summary>
        /// Create a new RequestAccessController and set repository members.
        /// </summary>
        /// <param name="repositoryFacade">Repositories to use for data access.</param>
        /// <param name="urlService">Service to create system specific URLs.</param>
        /// <param name="mailHandler">Service for sending messages to users.</param>
        /// <param name="logger">Service for adding log entries.</param>
        public RequestAccessController(RepositoryFacade repositoryFacade, IUrlService urlService, IMailHandler mailHandler, ILogger logger)
        {
            m_repositoryFacade = repositoryFacade;
            m_urlService = urlService;
            m_mailHandler = mailHandler;
            m_logger = logger;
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

            var validationResult = new AccessRequestValidator(model).Validate();

            if (!ModelState.IsValid || !validationResult.IsValid)
            {
                ModelState.AddModelError(string.Empty, "One or more fields have errors. Correct them and send the request again.");
                AddValidationResultErrorsToModelState(validationResult);

                view = GetRequestAccessViewWithPopulatedModel(model);
            }
            else
            {
                using (var transaction = NewDbTransaction())
                {
                    try
                    {
                        //TODO: Remove this IF block once other user type work flows have been implemented.
                        if (model.OrganisationId != null ||
                            (model.UserType != Account.Roles.User && model.UserType != Account.Roles.HeadOfDelegation))
                        {
                            var error = new ErrorAlertView
                            {
                                Title = "Not yet implemented",
                                Message = "Selected user type is not yet implemented."
                            };

                            return error.ErrorViewResult;
                        }

                        var workflow = AccessRequestFactory.GetWorkflowForUserType(model.UserType,
                            m_repositoryFacade.NatoRankTitleRepository, m_repositoryFacade.ParticipatingEntityRepository,
                            m_repositoryFacade.UserRepository, m_repositoryFacade.AccountRepository,
                            m_repositoryFacade.NotificationRepository, m_repositoryFacade.GroupRepository, m_urlService,
                            m_mailHandler);

                        workflow.CreateRequest(model);
                        workflow.NotifySubmission();

                        transaction.Commit();
                        view = RedirectToLoginWithPendingSuccessMessage();
                    }
                    catch (SmtpException exception)
                    {
                        transaction.Rollback();

                        m_logger.Fatal(exception.Message);

                        ModelState.AddModelError(string.Empty, "Unable to send email. If problems persist contact system support.");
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
            return m_repositoryFacade.UserRepository.BeginTransaction();
        }

        /// <summary>
        /// Gets the RequestAccess view model with the SelectLists filled with database data.
        /// </summary>
        /// <param name="model">The view model containing SelectLists to populate.</param>
        /// <returns>AccessRequestViewModel with populated SelectLists.</returns>
        private AccessRequestViewModel GetModelWithPopulatedSelectLists(AccessRequestViewModel model)
        {
            model.Groups = new SelectList(m_repositoryFacade.GroupRepository.Get(group => group.Accounts.Any(account => account.Role == Account.Roles.Manager && account.Status == Account.AccountStatus.Activated)).OrderBy(group => group.Name), "Id", "Name");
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
    }
}