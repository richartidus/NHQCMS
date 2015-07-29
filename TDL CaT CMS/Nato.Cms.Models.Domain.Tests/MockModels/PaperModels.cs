using System.Collections.Generic;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample paper models for use in tests.
    /// </summary>
    public static class PaperModels
    {
        public static Paper GetLosCommsCatWorkingPaper()
        {
            var mockPaper = new Mock<Paper>(
                "GBR-M11-WP08-ATDLP-7 33(A)(1)-CI-Baseline", NationModels.GetUnitedKingdom(), DocumentTypeModels.GetWorkingPaper(), 6000);
            mockPaper.SetupGet(paper => paper.Revisions).Returns()
        }

        /// <summary>
        /// Gets a TDL CaT working paper.
        /// </summary>
        /// <returns>Mocked TDL CaT working paper.</returns>
        public static Paper GetTdlCatWorkingPaper()
        {
            var mockPaper = new Mock<Paper>(
                "GBR-M11-WP08-ATDLP-7 33(A)(1)-CI-Baseline", NationModels.GetUnitedKingdom(), DocumentTypeModels.GetWorkingPaper(), 7105);
            mockPaper.SetupGet(paper => paper.Revisions).Returns(GetTdlCatWorkingPaperRevisions);
            
            return mockPaper.Object;
        }

        /// <summary>
        /// Gets a collection of revisions for the GetTdlCatWorkingPaper() document.
        /// </summary>
        /// <returns>Collection of revisions for the paper.</returns>
        private static ICollection<Revision> GetTdlCatWorkingPaperRevisions()
        {
            var paperRevisions = new List<Revision>
            {
                GetTdlCatWorkingPaperRevision()
            };

            return paperRevisions;
        }

        /// <summary>
        /// Gets a single revision for the working paper returned by GetTdlCatWorkingPaper()
        /// </summary>
        /// <returns>Revision for the GetTdlCatWorkingPaper.</returns>
        private static Revision GetTdlCatWorkingPaperRevision()
        {
            var mockRevision = new Mock<Revision>(
                1, MeetingModels.GetTdlCatMeeting(),
                ClassificationModels.GetNatoUnclassified(), ReleasabilityModels.GetEapcAndAustraliaReleasability(), 10528);
            mockRevision.Object.Status = RevisionStatus.Approved;
            mockRevision.SetupGet(revision => revision.Meeting).Returns(MeetingModels.GetTdlCatMeeting);

            return mockRevision.Object;
        }
    }
}
