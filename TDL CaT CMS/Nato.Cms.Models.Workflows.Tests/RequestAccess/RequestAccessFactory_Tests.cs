using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Workflows.RequestAccess;

namespace Nato.Cms.Models.Workflows.Tests.RequestAccess
{
    /// <summary>
    /// Tests for the RequestAccessFactory class.
    /// </summary>
    [TestClass]
    public class RequestAccessFactory_Tests
    {
        /// <summary>
        /// Ensures that an access request for a user returns the user work flow when passed Build().
        /// </summary>
        [TestMethod]
        public void GetWorkflowUserRequestReturnsUserWorkflow_Test()
        {
            var model = GetValidUserRequest();

            var workflow = RequestAccessFactory.GetWorkflow(model);

            Assert.IsInstanceOfType(workflow, typeof(RequestAccessUserWorkflow));
        }

        /// <summary>
        /// Gets a valid view model with a request for a standard user.
        /// </summary>
        /// <returns>A valid request access view model for a standard user request.</returns>
        private RequestAccessViewModel GetValidUserRequest()
        {
            var model = new RequestAccessViewModel
            {
                Status = User.Statuses.Industry,
                TitleId = 1,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = 1,
                Organisation = "borwell Ltd.",
                GroupId = 1,
                UserType = Account.Roles.User,
                Position = "Software Engineer",
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                AddressLine3 = "Geraldine Road",
                City = "Malvern",
                ZipCode = "WR14 3SZ",
                CountryId = 1
            };

            return model;
        }
    }
}
