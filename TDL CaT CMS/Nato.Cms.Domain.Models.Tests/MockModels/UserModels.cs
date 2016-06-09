using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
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
            mockUser.NatoRankTitle = NatoRankTitleModels.GetValidTitle();
            mockUser.Status = Statuses.Industry;
            mockUser.OfficeSymbol = OfficeSymbolModels.GetValidOfficeSymbol();

            return mockUser;
        }
    }
}
