using System;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.Domain.Workflows.AccessRequests.Workflows
{
    /// <summary>
    /// Work flow for dealing with access requests for users that have selected a <see cref="NatoBody"/> as their
    /// Organisation.
    /// </summary>
    public class AccessRequestNatoBodyWorkflow : AccessRequestBaseWorkflow
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRequestNatoBodyWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for repository access.</param>
        /// <param name="urlService">Service for working with URLs.</param>
        /// <param name="mailHandler">Handler to use to send email.</param>
        /// <param name="account">The account the work flow is for. Null if work flow is for a new access request.</param>
        public AccessRequestNatoBodyWorkflow(
            UnitOfWork unitOfWork,
            IUrlService urlService,
            IMailHandler mailHandler,
            Account account = null)
                : base(unitOfWork, urlService, mailHandler, account)
        {
        }

        /// <summary>
        /// Activates a user's account.
        /// </summary>
        /// <param name="invoker">The user performing the activation.</param>
        /// <param name="actualRole">The actual role of the access request (if a HoD was unavailable to select one).</param>
        public override void Activate(User invoker, Role? actualRole = default(Role?))
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Marks an account as approved by heads of delegation, sets status to awaiting manager activation and notifies managers.
        /// </summary>
        /// <param name="invoker">The user performing the approval.</param>
        /// <param name="actualRole">The actual role of the access request.</param>
        public override void Approve(User invoker, Role actualRole)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Stores an <see cref="IAccessRequest"/> in the database ready for approval.
        /// </summary>
        /// <param name="request">Access request to store within the database.</param>
        public override void CreateRequest(IAccessRequest request)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Stores a new <see cref="Account"/> for an existing user in the database ready for approval.
        /// </summary>
        /// <param name="request">Request to create a new <see cref="Account"/> for.</param>
        /// <param name="user">User to create account for.</param>
        public override void CreateRequestForExistingUser(IAccessRequest request, User user)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Notifies relevant users of a new access request submission.
        /// </summary>
        public override void NotifySubmission()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a Account object for a standard user using data in the work flows access request.
        /// </summary>
        /// <param name="request">Request to create <see cref="Account"/> object for.</param>
        /// <returns>Account with User role created from access request data.</returns>
        protected override Account GetAccountFromRequestAndUser(IAccessRequest request)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the pending status to use for the passed group and access request.
        /// </summary>
        /// <param name="request">The access request to determine the pending status for.</param>
        /// <param name="group">The group the account is for.</param>
        /// <returns>
        /// <see cref="Account.AccountStatus.AwaitingApproval"/> if a HoD can approve the pending account,
        /// <see cref="Account.AccountStatus.AwaitingActivation"/> otherwise.
        /// </returns>
        protected override Account.AccountStatus GetPendingStatus(IAccessRequest request, Group group)
        {
            throw new NotImplementedException();
        }
    }
}
