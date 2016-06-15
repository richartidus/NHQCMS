using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Holds a work flow and the mocked objects it was created with.
    /// </summary>
    internal struct WorkflowWithMockedRepos
    {
        /// <summary>
        /// Gets or sets the mocked unit of work used in the work flow.
        /// </summary>
        public Mock<UnitOfWork> MockUnitOfWork { get; set; }

        /// <summary>
        /// Gets or sets the NatoRankTitle repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<NatoRankTitle>> MockRankTitleRepo { get; set; }

        /// <summary>
        /// Gets or sets the ParticipatingEntity repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<Nation>> MockNationRepo { get; set; }

        /// <summary>
        /// Gets or sets the user repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<User>> MockUserRepo { get; set; }

        /// <summary>
        /// Gets or sets the account repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<Account>> MockAccountRepo { get; set; }

        /// <summary>
        /// Gets or sets the group repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<Group>> MockGroupRepo { get; set; }

        /// <summary>
        /// Gets or sets the URL service used in the work flow.
        /// </summary>
        public Mock<IUrlService> MockUrlService { get; set; }

        /// <summary>
        /// Gets or sets the mail handler used in the work flow.
        /// </summary>
        public Mock<IMailHandler> MockMailHandler { get; set; }

        /// <summary>
        /// Gets or sets the work flow that has been created with mock repositories.
        /// </summary>
        public AccessRequestBaseWorkflow Workflow { get; set; }
    }
}
