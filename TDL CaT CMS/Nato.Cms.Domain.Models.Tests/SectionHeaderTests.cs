using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the plain data object pertaining to the Section Header object.
    /// These unit tests test the "glue logic" within the properties.
    /// </summary>
    [TestClass]
    public class SectionHeaderTests
    {
        /// <summary>
        /// We should not be able to set the name of the property to null.
        /// We should be thrown an ArgumentNullException.
        /// </summary>
        [TestMethod]
        public void When_Setting_Null_Name_Exception_Is_Thrown()
        {
            var sectionHeader = new AgendaSectionHeader();

            try
            {
                sectionHeader.Name = null;
                Assert.Fail(); // We should never get this far, thus we force fail at this point.
            }
            catch (ArgumentNullException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// We should not be able to set the string to String.Empty.
        /// We should be thrown an ArgumentException
        /// </summary>
        [TestMethod]
        public void When_Setting_String_To_Empty_Exception_Is_Thown()
        {
            var sectionHeader = new AgendaSectionHeader();

            try
            {
                sectionHeader.Name = string.Empty; // Same as "" and " ".
                Assert.Fail();
            }
            catch (ArgumentException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// When we set a name, we expect the whitespace at the start and at the end to be removed.
        /// </summary>
        [TestMethod]
        public void When_Setting_Name_Ensure_That_Result_Is_Trimmed()
        {
            var sectionHeader = new AgendaSectionHeader();
            var expected = "Some Section Header";

            sectionHeader.Name = "  Some Section Header  ";

            Assert.AreEqual(expected, sectionHeader.Name);
        }
    }
}
