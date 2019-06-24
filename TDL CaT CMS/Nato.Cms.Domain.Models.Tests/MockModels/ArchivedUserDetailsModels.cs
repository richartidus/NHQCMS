namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock models class to build and return <see cref="ArchivedUserDetails"/> models for use in tests.
    /// </summary>
    public static class ArchivedUserDetailsModels
    {
        /// <summary>
        /// Method for building and returning a <see cref="ArchivedUserDetails"/> for use in tests.
        /// </summary>
        /// <param name="id">Optional Id to set on the entity.</param>
        /// <returns>An <see cref="ArchivedUserDetails"/> entity for use in tests.</returns>
        public static ArchivedUserDetails GetArchivedUserDetails(int id = 1)
        {
            return new ArchivedUserDetails(UserModels.GetValidUserWithAccount(id));
        }
    }
}
