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
        /// <returns>Configuration Item considered valid in tests.</returns>
        public static ConfigurationItem GetValidConfigurationItem()
        {
            return new ConfigurationItem("Example Configuration Item", "ECI", DocumentOwnerModels.GetValidSupportStaff());
        }
    }
}
