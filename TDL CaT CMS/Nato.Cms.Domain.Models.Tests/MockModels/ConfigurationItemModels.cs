using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock models for the <see cref="ConfigurationItem"/> class.
    /// </summary>
    public static class ConfigurationItemModels
    {
        /// <summary>
        /// Return a <see cref="ConfigurationItem"/>, considered valid in tests.
        /// </summary>
        /// <param name="id">The id of the configuration item.</param>
        /// <returns>Configuration Item considered valid in tests.</returns>
        public static ConfigurationItem GetValidConfigurationItem(int id = 1)
        {
            return new ConfigurationItem(id, "Example Configuration Item", "ECI", new User() { FirstName = "John", LastName = "Smith", Nationality = new Nation("United Kingdom", 1) { Abbreviation = "GBR", ShortAbbreviation = "GB" } }, new Nation("United Kingdom", 1) { Abbreviation = "GBR", ShortAbbreviation = "GB" });
        }
    }
}
