using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.MeetingAttendance;

namespace Nato.Cms.App.Web.Tests.Models.MeetingAttendance
{
    /// <summary>
    /// Tests for the <see cref="MeetingAttendanceIndexViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class MeetingAttendanceIndexViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided
        /// to the constructor.
        /// </summary>
        [TestMethod]
        public void MeetingAttendanceIndexViewModel_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new MeetingAttendanceIndexViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("meetingAttendanceService", exception.ParamName);
            }
        }
    }
}
