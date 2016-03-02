namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock groups for use in tests.
    /// </summary>
    public static class GroupModels
    {
        /// <summary>
        /// Gets a group that is considered to be valid for use in tests.
        /// </summary>
        /// <returns>Valid group model.</returns>
        public static CapabilityTeam GetValidGroup()
        {
            const int VALID_GROUP_ID = 1;
            return new CapabilityTeam(VALID_GROUP_ID, "Valid Group")
            {
                FullName = "Valid Group Full Name",
                DocumentPrefix = "VGF"
            };
        }

        /// <summary>
        /// Gets a group that is considered to be invalid for use in tests.
        /// </summary>
        /// <returns>Invalid group model.</returns>
        public static CapabilityTeam GetInvalidGroup()
        {
            const int INVALID_GROUP_ID = 2;
            return new CapabilityTeam(INVALID_GROUP_ID, "Invalid Group");
        }
    }
}
