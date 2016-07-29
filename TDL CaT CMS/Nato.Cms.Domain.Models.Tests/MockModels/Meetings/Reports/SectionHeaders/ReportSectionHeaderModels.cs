namespace Nato.Cms.Domain.Models.Tests.MockModels.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Sample <see cref="ReportSectionHeader"/> models for use in tests.
    /// </summary>
    public static class ReportSectionHeaderModels
    {
        /// <summary>
        /// Gets a <see cref="ReportSectionHeader"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static ReportSectionHeader GetValidReportSectionHeader(int id = 0)
        {
            return new ReportSectionHeader(id)
            {
                Report = ReportModels.GetValidReport()
            };
        }
    }
}
