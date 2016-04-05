using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Domain.Workflows.AccessRequests.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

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
        /// if an invalid user type is specified for a support staff request.
        /// </summary>
        [TestMethod]
        public void CreateRequest_GivenInvalidUserTypeForSupportStaff_Throws()
        {
            var workflow = GetNhqc3sWorkflowWithMocks().Workflow;
            var supportStaffRequest = AccessRequestTestShared.GetSampleAccessRequest();
            supportStaffRequest.Status = User.Statuses.NATO;
            supportStaffRequest.OrganisationId = (int)User.NatoOrganisations.NHQC3S;
            supportStaffRequest.AssociatedBodyId = 1;
            supportStaffRequest.UserType = Role.NatoHeadOfDelegation;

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
