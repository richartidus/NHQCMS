using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="DgwmWorkflowReviewLine"/>(s).
    /// </summary>
    public static class DgwmWorkflowReviewLineExtensions
    {
        /// <summary>
        /// Method for filtering out all the <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="DgwmWorkflowReviewLine.ReviewerType"/> is a <see cref="Nhqc3sGlobalRole"/>.
        /// </summary>
        /// <param name="reviewLines">The <see cref="DgwmWorkflowReviewLine"/>(s) to filter.</param>
        /// <returns><see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="DgwmWorkflowReviewLine.ReviewerType"/> is not a <see cref="Nhqc3sGlobalRole"/> holder.</returns>
        public static IEnumerable<DgwmWorkflowReviewLine> ExcludeGlobalRoleReviewers(this IEnumerable<DgwmWorkflowReviewLine> reviewLines)
        {
            return reviewLines
                .Exclude(DgwmReviewerType.Director)
                .Exclude(DgwmReviewerType.DeputyDirector)
                .Exclude(DgwmReviewerType.NationalCoViceChairman)
                .Exclude(DgwmReviewerType.Dgims)
                .Exclude(DgwmReviewerType.IHubPublishing);
        }

        /// <summary>
        /// Method for excluding <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="DgwmReviewerType"/> matches the one given.
        /// </summary>
        /// <param name="reviewLines">The <see cref="DgwmWorkflowReviewLine"/>(s) to filter.</param>
        /// <param name="reviewerType">The <see cref="DgwmReviewerType"/> to exclude.</param>
        /// <returns><see cref="DgwmWorkflowReviewLine"/>(s) excluding ones that matched the given <see cref="DgwmReviewerType"/>.</returns>
        public static IEnumerable<DgwmWorkflowReviewLine> Exclude(this IEnumerable<DgwmWorkflowReviewLine> reviewLines, DgwmReviewerType reviewerType)
        {
            return reviewLines
                .Where(line =>
                    line.ReviewerType != reviewerType);
        }

        /// <summary>
        /// Method for excluding <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="DgwmReviewerType"/> matches the one given.
        /// </summary>
        /// <param name="reviewLines">The <see cref="DgwmWorkflowReviewLine"/>(s) to filter.</param>
        /// <param name="reviewLineState">The <see cref="DgwmWorkflowReviewLineState"/> to exclude.</param>
        /// <returns><see cref="DgwmWorkflowReviewLine"/>(s) excluding ones that matched the given <see cref="DgwmWorkflowReviewLineState"/>.</returns>
        public static IEnumerable<DgwmWorkflowReviewLine> Exclude(this IEnumerable<DgwmWorkflowReviewLine> reviewLines, DgwmWorkflowReviewLineState reviewLineState)
        {
            return reviewLines
                .Where(line =>
                    line.ReviewLineState != reviewLineState);
        }

        /// <summary>
        /// Method for only including <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="DgwmReviewerType"/> matches the one given.
        /// </summary>
        /// <param name="reviewLines">The <see cref="DgwmWorkflowReviewLine"/>(s) to filter.</param>
        /// <param name="reviewerType">The <see cref="DgwmReviewerType"/> to include.</param>
        /// <returns><see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="DgwmReviewerType"/> matches the <see cref="DgwmWorkflowReviewLine.ReviewerType"/>.</returns>
        public static IEnumerable<DgwmWorkflowReviewLine> Only(this IEnumerable<DgwmWorkflowReviewLine> reviewLines, DgwmReviewerType reviewerType)
        {
            return reviewLines
                .Where(line =>
                    line.ReviewerType == reviewerType);
        }

        /// <summary>
        /// Method for only including <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="DgwmReviewerType"/> matches the one given.
        /// </summary>
        /// <param name="reviewLines">The <see cref="DgwmWorkflowReviewLine"/>(s) to filter.</param>
        /// <param name="reviewLineState">The <see cref="DgwmWorkflowReviewLineState"/> to include.</param>
        /// <returns><see cref="DgwmWorkflowReviewLine"/>(s) where the given <see cref="DgwmWorkflowReviewLineState"/> matches the <see cref="DgwmWorkflowReviewLine.ReviewerType"/>.</returns>
        public static IEnumerable<DgwmWorkflowReviewLine> Only(this IEnumerable<DgwmWorkflowReviewLine> reviewLines, DgwmWorkflowReviewLineState reviewLineState)
        {
            return reviewLines
                .Where(line =>
                    line.ReviewLineState == reviewLineState);
        }
    }
}
