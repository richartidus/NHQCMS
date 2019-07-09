using System.Collections.Generic;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Contains extension methods for a <see cref="RevisionStatus"/> value.
    /// </summary>
    public static class RevisionStatusExtensions
    {
        /// <summary>
        /// Returns a boolean value as to whether a <see cref="RevisionStatus"/> is considered a draft status.
        /// </summary>
        /// <param name="status"><see cref="RevisionStatus"/> to determine is a draft status.</param>
        /// <returns>A boolean value as to whether a <see cref="RevisionStatus"/> is considered a draft status.</returns>
        public static bool IsDraft(this RevisionStatus status)
        {
            var draftStatuses = new List<RevisionStatus>
            {
                RevisionStatus.Draft,
                RevisionStatus.ApprovalPending,
                RevisionStatus.UnderCollaboration,
                RevisionStatus.UnderReview,
                RevisionStatus.ApprovedForComments
            };

            return draftStatuses.Contains(status);
        }

        /// <summary>
        /// Returns a boolean value as to whether a draft with a <see cref="RevisionStatus"/> can be deleted.
        /// </summary>
        /// <param name="status"><see cref="RevisionStatus"/> of draft to check is deletable.</param>
        /// <returns>A boolean value as to whether a draft with a <see cref="RevisionStatus"/> can be deleted.</returns>
        public static bool IsDeletable(this RevisionStatus status)
        {
            var deletableStatuses = new List<RevisionStatus>
            {
                RevisionStatus.Draft,
                RevisionStatus.ApprovalPending
            };

            return deletableStatuses.Contains(status);
        }

        /// <summary>
        /// Returns a boolean value as to whether a draft is in approval.
        /// </summary>
        /// <param name="status"><see cref="RevisionStatus"/> of draft to check is in approval.</param>
        /// <returns>A boolean value as to whether a draft is in approval</returns>
        public static bool InApproval(this RevisionStatus status)
        {
            return status == RevisionStatus.ApprovalPending;
        }

        /// <summary>
        /// Returns a string value indicating whether the revision is draft or published.
        /// </summary>
        /// <param name="status"><see cref="RevisionStatus"/> of revision to check.</param>
        /// <returns>A string value indicating whether the revision is draft or published.</returns>
        public static string GetPublishedOrDraftStatus(this RevisionStatus status)
        {
            var returnValue = "Draft";
            if (status == RevisionStatus.Approved || status == RevisionStatus.ApprovedForComments)
            {
                returnValue = "Published";
            }

            return returnValue;
        }
    }
}
