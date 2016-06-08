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
        /// <returns>Valid community.</returns>
        public static Community GetValidCommunity()
        {
            var community = new Community("North Atlantic Treaty Organisation", "NATO", 1)
            {
                IsNatoCommunity = true
            };
            return community;
        }
    }
}
