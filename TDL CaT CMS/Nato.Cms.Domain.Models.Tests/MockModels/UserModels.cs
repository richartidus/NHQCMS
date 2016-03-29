using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mocked user models for use in tests.
    /// </summary>
    public static class UserModels
    {
        /// <summary>
        /// Gets a user to be considered valid in tests.
        /// </summary>
        /// <returns>Valid user.</returns>
        public static User GetValidUser()
        {
            const int VALID_USER_ID = 1;
            var mockUser = new Mock<User>(VALID_USER_ID);
            mockUser.SetupGet(user => user.Nationality).Returns(NationModels.GetValidNation);

            return mockUser.Object;
        }
    }
}
