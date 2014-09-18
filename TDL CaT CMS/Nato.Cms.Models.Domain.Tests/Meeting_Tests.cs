using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the <see cref="Meeting"/> class
    /// </summary>
    [TestClass]
    public class Meeting_Tests
    {
        /// <summary>
        /// Checks that constructor for meeting works
        /// </summary>
        [TestMethod]
        public void SimpleConstructor_Test()
        {
            int meetingNumber = 2,id=1;
            var meeting = new Meeting(meetingNumber, id);

            Assert.AreEqual(meetingNumber, meeting.Number);
            Assert.AreEqual(id, meeting.Id);
        }
    }
}
