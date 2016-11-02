using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports
{
    /// <summary>
    /// Sample <see cref="Record"/> models for use in tests.
    /// </summary>
    public static class ReportModels
    {
        /// <summary>
        /// Gets a <see cref="Record"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static Record GetValidReport(int id = 0)
        {
            return new Record(id)
            {
                Meeting = MeetingModels.GetValidMeeting(),
                ReportSectionHeaders = new List<RecordSectionHeader>()
            };
        }
    }
}
