using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Factory for getting the appropriate work flows for passed access requests.
    /// </summary>
    public static class AccessRequestFactory
    {
        /// <summary>
        /// Returns an appropriate work flow for the passed user type.
        /// </summary>
        /// <param name="request">The access request to use to determine the required work flow.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public static IAccessRequestWorkflow GetWorkflowFromAccessRequest(
            IAccessRequest request,
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler)
        {
            return GetWorkflow(
                request.Status,
                request.UserType,
                request.OrganisationId,
                unitOfWork,
                urlService,
                mailHandler);
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed account.
        /// </summary>
        /// <param name="account">The account to get the work flow for.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        public static IAccessRequestWorkflow GetWorkflowForAccount(
            Account account,
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler)
        {
            var organisationId = default(int);

            if (account.Role == Role.GroupManager
                && account.Group.SupportStaff != null)
            {
                organisationId = (int)NatoOrganisations.NHQC3S;
            }

            return GetWorkflow(
                account.User.Status,
                account.Role,
                organisationId,
                unitOfWork,
                urlService,
                mailHandler,
                account);
        }

        /// <summary>
        /// Returns an appropriate work flow for the passed user type. Optionally gets a work flow for an account.
        /// </summary>
        /// <param name="status">The status the user belongs to (e.g. NATO, Industry, National etc.).</param>
        /// <param name="requestedRole">The role that has been requested by the user.</param>
        /// <param name="organisationId">The ID of the NATO organisation the request is for (or null for a non-NATO status).</param>
        /// <param name="unitOfWork">The unit of work for interaction with the database.</param>
        /// <param name="urlService">Service for getting system URLs.</param>
        /// <param name="mailHandler">Handler to use when send mail messages.</param>
        /// <param name="account">The account to get the work flow for. Null for a new access request work flow.</param>
        /// <returns>Work flow for the passed accessRequest.</returns>
        private static IAccessRequestWorkflow GetWorkflow(
            Statuses? status,
            Role? requestedRole,
            int? organisationId,
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler,
            Account account = null)
        {
            var workflow = default(IAccessRequestWorkflow);

            if (status == Statuses.Industry)
            {
                workflow = new AccessRequestIndustryWorkflow(unitOfWork, urlService, mailHandler, account);
            }
            else if (status == Statuses.National)
            {
                workflow = new AccessRequestNationalWorkflow(unitOfWork, urlService, mailHandler, account);
            }
            else if (status == Statuses.NATO && organisationId == (int)NatoOrganisations.NHQC3S)
            {
                workflow = new AccessRequestNhqc3sWorkflow(unitOfWork, urlService, mailHandler, account);
            }
            else if (requestedRole == Role.GroupManager && status == Statuses.NATO)
            {
                throw new NotImplementedException("Non NHQC3S agencies are not yet implemented.");
            }

            return workflow;
        }
    }
}
