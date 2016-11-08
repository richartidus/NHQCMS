using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Sample <see cref="RecordSectionHeader"/> models for use in tests.
    /// </summary>
    public static class RecordSectionHeaderModels
    {
        /// <summary>
        /// Gets a <see cref="RecordSectionHeader"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static RecordSectionHeader GetValidRecordSectionHeader(int id = 0)
        {
            return new RecordSectionHeader(id)
            {
                Record = RecordModels.GetValidRecord()
            };
        }
    }
}
