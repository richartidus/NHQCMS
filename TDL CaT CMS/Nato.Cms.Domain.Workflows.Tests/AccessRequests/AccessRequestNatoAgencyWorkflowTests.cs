using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;
using System.Linq;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Test class for the <see cref="AccessRequestNatoAgencyWorkflow"/> class.
    /// </summary>
    [TestClass]
    public class AccessRequestNatoAgencyWorkflowTests
    {
        /// <summary>
        /// Ensure that retrieving the available roles returns the <see cref="Role.NatoUser"/> role.
        /// </summary>
        [TestMethod]
        public void GetAvailableRoles_GivenWorkflow_ReturnsRoles()
        {
            var expectedRole = Role.NatoUser;
            var workflowRoles = AccessRequestNatoAgencyWorkflow.GetAvailableRoles();

            Assert.IsTrue(workflowRoles.Count() == 1);
            Assert.IsTrue(workflowRoles.Contains(expectedRole));
        }
    }
}
