using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Unit tests for <see cref="AccessRequestNhqc3sWorkflow"/>.
    /// </summary>
    [TestClass]
    public class AccessRequestNhqc3sWorkflowTests
    {
        /// <summary>
        /// Ensures that <see cref="AccessRequestNhqc3sWorkflow.CreateRequest"/> throws
        /// if an invalid role is specified for a support staff request.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenInvalidRoleForSupportStaff_Throws()
        {
            const Role InvalidNhqc3sRole = Role.NatoHeadOfDelegation;

            var workflow = GetNhqc3sWorkflowWithMocks().Workflow;
            var supportStaffRequest = AccessRequestTestShared.GetSampleAccessRequest();
            supportStaffRequest.Status = Statuses.NATO;
            supportStaffRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            supportStaffRequest.AssociatedBodyId = 1;
            supportStaffRequest.UserType = InvalidNhqc3sRole;

            try
            {
                workflow.CreateRequest(supportStaffRequest);
                Assert.Fail("Argument exception not thrown.");
            }
            catch (InvalidRoleException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures that <see cref="AccessRequestNhqc3sWorkflow.CreateRequest"/> stores
        /// the role if valid.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenValidRoleForSupportStaff_UsesRole()
        {
            const Role ValidNhqc3sRole = Role.NatoUser;

            var workflowMocks = GetNhqc3sWorkflowWithMocks();

            var createdAccount = default(Account);
            workflowMocks
                .MockAccountRepo
                .Setup(accountRepository => accountRepository.Save(It.IsAny<Account>()))
                .Callback<Account>(account => createdAccount = account);

            var supportStaffRequest = AccessRequestTestShared.GetSampleAccessRequest(Statuses.NATO);
            supportStaffRequest.Status = Statuses.NATO;
            supportStaffRequest.OrganisationId = (int)NatoOrganisations.NHQC3S;
            supportStaffRequest.AssociatedBodyId = 1;
            supportStaffRequest.UserType = ValidNhqc3sRole;

            workflowMocks.Workflow.CreateRequest(supportStaffRequest);

            Assert.AreEqual(ValidNhqc3sRole, createdAccount.Role);
        }

        /// <summary>
        /// Gets an instance of <see cref="AccessRequestNhqc3sWorkflow"/> with mocked repositories.
        /// </summary>
        /// <param name="account">Account to use in the work flow.</param>
        /// <returns>Object containing work flow and the mocked repositories it was created with.</returns>
        private static WorkflowWithMockedRepos GetNhqc3sWorkflowWithMocks(Account account = null)
        {
            var workflowTestObject = AccessRequestTestShared.GetPreparedReposForMockWorkflow();
            workflowTestObject.Workflow = new AccessRequestNhqc3sWorkflow(
                workflowTestObject.MockUnitOfWork.Object,
                workflowTestObject.MockUrlService.Object,
                workflowTestObject.MockMailHandler.Object,
                account);

            return workflowTestObject;
        }
    }
}
