using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="DataLinkCategory"/>.
    /// </summary>
    [TestClass]
    public class DataLinkCategoryTests
    {
        /// <summary>
        /// Ensures that when given a valid name, The name gets set.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidName_SetName()
        {
            string dataLinkCategoryName = "DataLinkCategoryName";
            DataLinkCategory dataLinkCategory = new DataLinkCategory(
                dataLinkCategoryName);

            Assert.AreEqual(dataLinkCategory.Name, dataLinkCategoryName);
        }
    }
}
