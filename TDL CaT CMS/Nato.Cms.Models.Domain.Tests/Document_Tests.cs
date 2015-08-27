using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the Document model class.
    /// Document is abstract, so tests use classes that inherit from Document.
    /// </summary>
    [TestClass]
    public class Document_Tests
    {
        /// <summary>
        /// Ensures GetLatestRevision returns the latest revision when one exists.
        /// </summary>
        [TestMethod]
        public void GetLatestRevision_ReturnsWhenExists_Test()
        {
            var testLatestRevision = GetRevisionWithNumber(3);
            var document = new Paper(null, null, null)
            {
                Revisions =
                {
                    GetRevisionWithNumber(2),
                    GetRevisionWithNumber(0),
                    GetRevisionWithNumber(1),
                    testLatestRevision
                }
            };

            Assert.AreSame(testLatestRevision, document.GetLatestRevision());
        }

        /// <summary>
        /// Ensures that the GetLatestRevision method return null if there are no revisions.
        /// </summary>
        [TestMethod]
        public void GetLatestRevision_ReturnsNullWhenNotExist_Test()
        {
            var document = new Paper(null, null, null);

            Assert.IsNull(document.GetLatestRevision());
        }

        /// <summary>
        /// Gets a test revision with the passed revision number.
        /// </summary>
        /// <param name="revisionNumber">Revision number to create the revision with.</param>
        /// <returns>Test revision using passed number.</returns>
        private static Revision GetRevisionWithNumber(int revisionNumber)
        {
            return new Revision(revisionNumber, MeetingModels.GetValidMeeting(),
                ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());
        }
    }
}
