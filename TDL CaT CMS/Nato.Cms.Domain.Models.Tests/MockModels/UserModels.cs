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
            const int validUserId = 1;

            return new User(validUserId)
            {
                Nationality = NationModels.GetValidNation(),
                FirstName = "Foo",
                LastName = "Bar",
                Organisation = "borwell",
                Position = "test",
                Email = "foo.bar@borwell.com",
                Phone = "54619169615",
                AddressLine1 = "Malvern Hills Science Park",
                AddressLine2 = "Unit 32",
                AddressLine3 = "Geraldine Road",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                Country = NationModels.GetValidNation(),
                NatoRankTitle = NatoRankTitleModels.GetValidTitle(),
                Status = Statuses.Industry,
                MilitaryService = MilitaryServiceModel.GetValidMilitaryService(),
                OfficeSymbol = OfficeSymbolModels.GetValidOfficeSymbol()
            };
        }
    }
}
