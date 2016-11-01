using System.Collections.Generic;
using Nato.Cms.Domain.Models.Meetings.Reports;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports
{
    /// <summary>
    /// Sample <see cref="Report"/> models for use in tests.
    /// </summary>
    public static class ReportModels
    {
        /// <summary>
        /// Gets a <see cref="Report"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static Report GetValidReport(int id = 0)
        {
            return new Report(id)
            {
                Meeting = MeetingModels.GetValidMeeting(),
                ReportSectionHeaders = new List<ReportSectionHeader>()
            };
        }
    }
}
