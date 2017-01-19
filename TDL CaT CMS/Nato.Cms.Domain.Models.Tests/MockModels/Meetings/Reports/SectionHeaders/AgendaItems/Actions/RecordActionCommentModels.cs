using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders.AgendaItems.Actions
{
    /// <summary>
    /// Sample <see cref="RecordActionComment"/> models for use in tests.
    /// </summary>
    public static class RecordActionCommentModels
    {
        /// <summary>
        /// Gets a <see cref="RecordActionComment"/> considered valid in tests.
        /// </summary>
        /// <returns>Valid entity.</returns>
        public static RecordActionComment GetValidRecordActionComment()
        {
            const int validId = 1;

            return new RecordActionComment(validId)
            {
                Position = 1,
                Comment = "Test comment.",
                RecordAction = RecordActionModels.GetValidRecordAction()
            };
        }
    }
}
