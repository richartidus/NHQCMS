using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.DistributionLists;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.DistributionLists
{
    /// <summary>
    /// Unit tests for <see cref="PeoplePickerItemViewModel"/>.
    /// </summary>
    [TestClass]
    public class PeoplePickerItemViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="PeoplePickerItemViewModel"/> correctly sets all properties.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsProperties()
        {
            var validUser = UserModels.GetValidUser();

            var viewModel = new PeoplePickerItemViewModel(validUser);

            Assert.AreEqual(validUser.Id, viewModel.Id);
            Assert.AreEqual(validUser.DisplayName, viewModel.DisplayName);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="PeoplePickerItemViewModel"/> throws if a null value is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_Null_Throws()
        {
            try
            {
                new PeoplePickerItemViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("user", exception.ParamName);
            }
        }
    }
}
