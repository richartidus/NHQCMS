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
        public static Group GetValidGroup()
        {
            const int VALID_GROUP_ID = 1;
            return new Group(VALID_GROUP_ID, "Valid Group");
        }

        /// <summary>
        /// Gets a group that is considered to be invalid for use in tests.
        /// </summary>
        /// <returns>Invalid group model.</returns>
        public static Group GetInvalidGroup()
        {
            const int INVALID_GROUP_ID = 2;
            return new Group(INVALID_GROUP_ID, "Invalid Group");
        }
    }
}
