namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Tests for the <see cref="MilitaryService"/> class.
    /// </summary>
    public static class MilitaryServiceModel
    {
        /// <summary>
        /// Return a new <see cref="MilitaryService"/> for test cases.
        /// </summary>
        /// <param name="militaryServiceId">ID to use for the military service.</param>
        /// <returns>Test <see cref="MilitaryService"/> for test cases.</returns>
        public static MilitaryService GetValidMilitaryService(int militaryServiceId = 1)
        {
            return new MilitaryService("A Test Service", "AT", militaryServiceId)
            {
                Archived = false
            };
        }
    }
}
