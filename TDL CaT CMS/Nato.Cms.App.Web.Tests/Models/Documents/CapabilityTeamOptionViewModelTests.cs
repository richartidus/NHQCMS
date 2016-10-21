using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.Documents
{
    /// <summary>
    /// Tests for <see cref="CapabilityTeamOptionViewModel"/>.
    /// </summary>
    [TestClass]
    public class CapabilityTeamOptionViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="CapabilityTeamOptionViewModel"/> sets properties.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsProperties()
        {
            var capabilityTeam = GroupModels.GetValidGroup();

            var viewModel = new CapabilityTeamOptionViewModel(capabilityTeam);

            Assert.AreEqual(capabilityTeam.Id, viewModel.Id);
            Assert.AreEqual(capabilityTeam.Name, viewModel.Name);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="CapabilityTeamOptionViewModel"/> throws if a null
        /// <see cref="Group"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_Null_Throws()
        {
            try
            {
                new CapabilityTeamOptionViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("capabilityTeam", exception.ParamName);
            }
        }
    }
}
