namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked community models for using in tests.
    /// </summary>
    public static class CommunityModels
    {
        /// <summary>
        /// Gets a community considered valid in tests.
        /// </summary>
        /// <param name="id">Optional Id to set.</param>
        /// <returns>Valid community.</returns>
        public static Community GetValidCommunity(int id = 1)
        {
            var community = new Community("North Atlantic Treaty Organisation", "NATO", id)
            {
                IsNatoCommunity = true
            };
            return community;
        }
    }
}
