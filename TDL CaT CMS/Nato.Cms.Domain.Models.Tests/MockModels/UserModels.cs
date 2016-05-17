using Nato.Cms.Models.Domain.Enums;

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
            var mockUser = new User(VALID_USER_ID);
            mockUser.Nationality = NationModels.GetValidNation();
            mockUser.Email = "ExampleUser@Example.com";
            mockUser.FirstName = "Foo";
            mockUser.LastName = "Bar";
            mockUser.Organisation = "borwell";
            mockUser.Position = "test";
            mockUser.Email = "foo.bar@borwell.com";
            mockUser.Phone = "54619169615";
            mockUser.AddressLine1 = "Malvern Hills Science Park";
            mockUser.AddressLine2 = "Unit 32";
            mockUser.AddressLine3 = "Geraldine Road";
            mockUser.City = "Malvern";
            mockUser.State = "Worcestershire";
            mockUser.ZipCode = "WR14 3SZ";
            mockUser.Country = NationModels.GetValidNation();
            mockUser.NatoRankTitle = NatoRankTitleModels.GetValidNatoRankTitle();
            mockUser.Status = Statuses.Industry;

            return mockUser;
        }
    }
}
