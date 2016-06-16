using System;
using System.Linq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Factory for getting the appropriate work flows for passed access requests.
    /// </summary>
    public class AccessRequestWorkflowFactory
    {
        /// <summary>
        /// Unit of Work for access to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// URL service for resolving URLs.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Mail handler for sending emails.
        /// </summary>
        private readonly IMailHandler _mailHandler;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestWorkflowFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to the database.</param>
        /// <param name="urlService">URL service for resolving URLs.</param>
        /// <param name="mailHandler">Mail handler for sending emails.</param>
        public AccessRequestWorkflowFactory(UnitOfWork unitOfWork, IUrlService urlService, IMailHandler mailHandler)
        {
            _unitOfWork = unitOfWork;
            _urlService = urlService;
            _mailHandler = mailHandler;
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed user type.
        /// </summary>
        /// <param name="request">The access request to use to determine the required work flow.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public IAccessRequestWorkflow GetWorkflowFromAccessRequest(IAccessRequest request)
        {
            return GetWorkflow(
                request.Status,
                request.UserType,
                request.OrganisationId);
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed account.
        /// </summary>
        /// <param name="account">The account to get the work flow for.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public IAccessRequestWorkflow GetWorkflowForAccount(Account account)
        {
            var organisationId = account.User.OrganisationId;

            if (account.Role == Role.GroupManager
                && account.Group.SupportStaff != null)
            {
                organisationId = (int)NatoOrganisations.NHQC3S;
            }

            return GetWorkflow(
                account.User.Status,
                account.Role,
                organisationId,
                account);
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed user type. Optionally gets a work flow for an account.
        /// </summary>
        /// <param name="status">The status the user belongs to (e.g. NATO, Industry, National etc.).</param>
        /// <param name="requestedRole">The role that has been requested by the user.</param>
        /// <param name="organisationId">The ID of the NATO organisation the request is for (or null for a non-NATO status).</param>
        /// <param name="account">The account to get the work flow for. Null for a new access request work flow.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        private IAccessRequestWorkflow GetWorkflow(
            Statuses? status,
            Role? requestedRole,
            int? organisationId,
            Account account = null)
        {
            var workflow = default(IAccessRequestWorkflow);

            switch (status)
            {
                case Statuses.Industry:
                    workflow = new AccessRequestIndustryWorkflow(_unitOfWork, _urlService, _mailHandler, account);
                    break;
                case Statuses.National:
                    workflow = new AccessRequestNationalWorkflow(_unitOfWork, _urlService, _mailHandler, account);
                    break;
                case Statuses.NATO:
                    workflow = GetNatoWorkflow(account, organisationId);
                    break;
            }

            return workflow;
        }

        /// <summary>
        /// Retrieve a work flow for a <see cref="Statuses.NATO"/> user request.
        /// </summary>
        /// <param name="account">Account that is requesting the work flow.</param>
        /// <param name="organisationId">Id of the organisation that the access request is for.</param>
        /// <returns>Work flow for a <see cref="Statuses.NATO"/> user.</returns>
        private IAccessRequestWorkflow GetNatoWorkflow(Account account, int? organisationId)
        {
            var workflow = default(IAccessRequestWorkflow);
            if (organisationId.HasValue == false)
            {
                throw new ArgumentNullException(nameof(organisationId), $"{nameof(organisationId)} is required for NATO requests.");
            }

            if (organisationId == (int)NatoOrganisations.NHQC3S)
            {
                workflow = new AccessRequestNhqc3sWorkflow(_unitOfWork, _urlService, _mailHandler, account);
            }
            else
            {
                // Retrieve the NATO Agency.
                var organisation = _unitOfWork.GetRepository<NatoAgency>().Get().SingleOrDefault(agency => agency.Id == organisationId.Value);
                if (organisation != null)
                {
                    workflow = new AccessRequestNatoAgencyWorkflow(_unitOfWork, _urlService, _mailHandler, account);
                }
                else
                {
                    // If not NATO Agency exists.
                    workflow = new AccessRequestNatoBodyWorkflow(_unitOfWork, _urlService, _mailHandler, account);
                }
            }

            return workflow;
        }
    }
}
