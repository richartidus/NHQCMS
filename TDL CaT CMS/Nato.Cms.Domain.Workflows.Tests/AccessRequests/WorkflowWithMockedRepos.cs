using Moq;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Holds a work flow and the mocked repositories it was created with.
    /// </summary>
    internal struct WorkflowWithMockedRepos
    {
        /// <summary>
        /// The mocked unit of work used in the work flow.
        /// </summary>
        public Mock<UnitOfWork> MockUnitOfWork { get; set; }

        /// <summary>
        /// The NatoRankTitle repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<NatoRankTitle>> MockRankTitleRepo { get; set; }

        /// <summary>
        /// The ParticipatingEntity repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<Nation>> MockNationRepo { get; set; }

        /// <summary>
        /// The user repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<User>> MockUserRepo { get; set; }

        /// <summary>
        /// The account repository used in the work flow.
        /// </summary>
        public Mock<GenericRepository<Account>> MockAccountRepo { get; set; }

        /// <summary>
        /// The URL service used in the work flow.
        /// </summary>
        public Mock<IUrlService> MockUrlService { get; set; }

        /// <summary>
        /// The mail handler used in the work flow.
        /// </summary>
        public Mock<IMailHandler> MockMailHandler { get; set; }

        /// <summary>
        /// The work flow that has been created with mock repositories.
        /// </summary>
        public AccessRequestBaseWorkflow Workflow { get; set; }
    }
}
