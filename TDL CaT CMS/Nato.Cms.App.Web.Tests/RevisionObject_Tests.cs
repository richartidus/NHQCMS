using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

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
        public static DateTime ApprovedRevisionDate
        {
            get { return new DateTime(1998, 12, 24); }
        }

        /// <summary>
        /// Given a revision, ensure that the time can be set when the revision is approved.
        /// </summary>
        [TestMethod]
        public void Approve_MustBeCreatedWithDateTime_TimeIsSet()
        {
            var revisionUnderTest = GetARevisionObject();
            revisionUnderTest.SetToApproved(ApprovedRevisionDate);
            Assert.AreEqual(ApprovedRevisionDate, revisionUnderTest.ApprovedDate);
        }

        /// <summary>
        /// Given a revision, ensure that when the revision is approved, that the <see cref="RevisionStatus"/>
        /// is set to Approved.
        /// </summary>
        [TestMethod]
        public void Approve_SetsStatus_StatusSetToApproved()
        {
            var revisionUnderTest = GetARevisionObject();
            revisionUnderTest.SetToApproved(ApprovedRevisionDate);
            Assert.AreEqual(RevisionStatus.Approved, revisionUnderTest.Status);
        }

        /// <summary>
        /// Factory method to create revision objects.
        /// </summary>
        /// <returns>A <see cref="Revision"/> object set up with the global variables.</returns>
        private static Revision GetARevisionObject()
        {
            var testDocument = new Paper("Test Document", null, null, GroupModels.GetValidGroup(), 0);

            var revisionNumber = 8123;
            var meetingStart = new DateTime(1999, 12, 20);
            var meetingEnd = new DateTime(1999, 12, 21);
            var meetingId = 1234;
            var meetingNumber = 4567;
            var meeting = new Meeting(
                meetingNumber,
                meetingStart,
                meetingEnd,
                new Group("Test Group"),
                meetingId);
            var classification = new Classification("Test Classification");
            var releasability = new Releasability("Test Releasability");
            var revisionUnderTest = new Revision(revisionNumber, meeting, classification, releasability, testDocument);

            return revisionUnderTest;
        }
    }
}
