using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.DistributionLists;
using Nato.Cms.Domain.Models.Tests.MockModels.DistributionLists;

namespace Nato.Cms.App.Web.Tests.Models.DistributionLists
{
    /// <summary>
    /// Unit tests for <see cref="DistributionListItemViewModel"/>.
    /// </summary>
    [TestClass]
    public class DistributionListItemViewModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="DistributionListItemViewModel"/> correctly sets properties when provided
        /// a valid list.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsProperties()
        {
            var validDistributionList = DistributionListModels.GetValidDistributionList();

            var viewModel = new DistributionListItemViewModel(validDistributionList);

            Assert.AreEqual(validDistributionList.Id, viewModel.Id);
            Assert.AreEqual(validDistributionList.Name, viewModel.Name);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="DistributionListItemViewModel"/> throws if provided a null list.
        /// </summary>
        [TestMethod]
        public void Constructor_Null_Throws()
        {
            try
            {
                new DistributionListItemViewModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("distributionList", exception.ParamName);
            }
        }
    }
}
