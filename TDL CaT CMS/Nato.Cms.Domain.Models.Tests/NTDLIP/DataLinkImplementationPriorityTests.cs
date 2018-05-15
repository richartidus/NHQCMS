using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="DataLinkImplementationPriority"/>.
    /// </summary>
    [TestClass]
    public class DataLinkImplementationPriorityTests
    {
        /// <summary>
        /// Ensures that when given a valid name, the name gets set.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidName_SetName()
        {
            string priorityName = "PriorityName";
            DataLinkImplementationPriority dataLinkImplementationPriority = new DataLinkImplementationPriority(
                priorityName);

            Assert.AreEqual(dataLinkImplementationPriority.Name, priorityName);
        }
    }
}
