using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the object <see cref="Revision"/>.
    /// </summary>
    [TestClass]
    public class RevisionObject_Tests
    {
        /// <summary>
        /// The date that a revision was approved for.
        /// </summary>
        public static DateTime RevisionApproivedDate 
        {
            get { return new DateTime(1998, 12, 24); }
        }

        /// <summary>
        /// Factory method to create revision objects.
        /// </summary>
        /// <returns>A <see cref="Revision"/> object set up with the global variables.</returns>
        private static Revision GetARevisionObject()
        {
            var revisionNumber = 8123;
            var meetingStart = new DateTime(1999, 12, 20);
            var meetingEnd = new DateTime(1999, 12, 21);
            var meetingId = 1234;
            var meetingNumber = 4567;
            var meeting = new Meeting(meetingNumber, meetingStart, meetingEnd, new Group("Test Group"), meetingId);
            var classification = new Classification("Test Classification", true);
            var releasability = new Releasability("Test Releasability");
            var revisionUnderTest = new Revision(RevisionApproivedDate, revisionNumber, meeting, classification, releasability);

            return revisionUnderTest;
        }

        /// <summary>
        /// Given a revision, ensure that the time is set.
        /// </summary>
        [TestMethod]
        public void Revision_MustBeCreatedWithDateTime_TimeIsSet()
        {
            var revisionUnderTest = GetARevisionObject();
            Assert.AreEqual(new DateTime(1998, 12, 24), revisionUnderTest.ApprovedDate);
        }
    }
}
