namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Sample <see cref="SectionHeader"/> models for use in tests.
    /// </summary>
    public static class SectionHeaderModels
    {
        /// <summary>
        /// Gets a <see cref="SectionHeader"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static SectionHeader GetValidSectionHeader(int id = 0)
        {
            return new SectionHeader(id)
            {
                Meeting = MeetingModels.GetValidMeeting()
            };
        }
    }
}
