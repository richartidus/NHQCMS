using System.Collections.Generic;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample paper models for use in tests.
    /// </summary>
    public static class PaperModels
    {
        /// <summary>
        /// Gets a paper that is considered valid in tests.
        /// </summary>
        /// <returns>Paper that is valid in tests.</returns>
        public static Paper GetValidPaper()
        {
            var mockRevisions = new List<Revision>
            {
                RevisionModels.GetValidRevision()
            };

            var mockPaper = new Mock<Paper>();
            mockPaper.SetupGet(paper => paper.Revisions).Returns(mockRevisions);

            return mockPaper.Object;
        }
    }
}
