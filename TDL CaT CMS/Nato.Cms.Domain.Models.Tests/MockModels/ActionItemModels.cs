namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="ActionItem"/> models for use in tests.
    /// </summary>
    public static class ActionItemModels
    {
        /// <summary>
        /// Gets a <see cref="ActionItem"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static ActionItem GetValidActionItem(int id = 0)
        {
            return new ActionItem(id)
            {
                Number = 1,
                Report = ReportModels.GetValidReport()
            };
        }
    }
}
