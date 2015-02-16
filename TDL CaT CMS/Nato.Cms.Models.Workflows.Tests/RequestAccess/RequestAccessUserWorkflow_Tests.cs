using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Workflows.RequestAccess;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Models.Workflows.Tests.RequestAccess
{
    /// <summary>
    /// Tests for the request access User work flow.
    /// </summary>
    [TestClass]
    public class RequestAccessUserWorkflow_Tests
    {
        /// <summary>
        /// Ensures that valid models return a result which is states the model is valid.
        /// </summary>
        [TestMethod]
        public void ValidateValidModel_Test()
        {
            var validModel = GetValidRequestAccessViewModel();
            var workflow = new RequestAccessUserWorkflow();

            var result = workflow.Validate(validModel);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0, result.InvalidFields.Count);
            Assert.AreEqual(0, result.GlobalErrors.Count);
        }

        /// <summary>
        /// Gets a valid request access view model for a standard industry user.
        /// </summary>
        /// <returns>Valid request access view model.</returns>
        private RequestAccessViewModel GetValidRequestAccessViewModel()
        {
            var viewModel = new RequestAccessViewModel
            {
                TitleId = 1,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = 1,
                Status = User.Statuses.Industry,
                Organisation = "borwell Ltd.",
                Position = "Software Engineer",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                CountryId = 1,
                UserType = Account.Roles.User,
                GroupId = 1,
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980"
            };

            return viewModel;
        }
    }
}
