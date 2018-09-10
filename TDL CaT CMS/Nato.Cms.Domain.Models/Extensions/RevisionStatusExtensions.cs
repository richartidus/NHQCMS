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
    }
}
