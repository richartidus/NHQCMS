using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="OfficeSymbol"/> domain model.
    /// </summary>
    [TestClass]
    public class OfficeSymbolTests
    {
        /// <summary>
        /// Ensure that the constructor correctly sets the <see cref="OfficeSymbol.Name"/> property.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenValidName_StoresName()
        {
            const string validName = "ISB";

            var officeSymbol = new OfficeSymbol(validName);

            Assert.AreEqual(validName, officeSymbol.Name);
        }

        /// <summary>
        /// Ensures that the constructor throws if a null name is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_GivenNullName_Throws()
        {
            try
            {
                new OfficeSymbol(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException)
            {
                // Expected.
            }
        }
    }
}
