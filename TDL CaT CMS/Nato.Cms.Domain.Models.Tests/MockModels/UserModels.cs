using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked user models for use in tests.
    /// </summary>
    public static class UserModels
    {
        /// <summary>
        /// ID to be considered valid in tests.
        /// </summary>
        private const int ValidUserId = 1;

        /// <summary>
        /// Gets a user to be considered valid in tests.
        /// </summary>
        /// <param name="id">Database ID for the sample user.</param>
        /// <param name="accounts">Accounts to add to the sample user.</param>
        /// <returns>Valid user.</returns>
        public static User GetValidUser(int id, ICollection<Account> accounts)
        {
            return new User(id)
            {
                Nationality = NationModels.GetValidNation(),
                FirstName = "Foo",
                LastName = "Bar",
                Organisation = "borwell",
                Position = "test",
                Email = "foo.bar@borwell.com",
                AdditionalEmail = "bar.foo@borwell.com",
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
                OfficeSymbol = OfficeSymbolModels.GetValidOfficeSymbol(),
                Accounts = accounts
            };
        }

        /// <summary>
        /// Gets a user to be considered valid in tests.
        /// </summary>
        /// <param name="id">Id of the user that is being created.</param>
        /// <returns>Valid user.</returns>
        public static User GetValidUser(int id = 1)
        {
            return GetValidUser(id, new List<Account>());
        }

        /// <summary>
        /// Gets a support staff user to be considered valid in tests.
        /// </summary>
        /// <param name="id">The Id of the user that is being created.</param>
        /// <returns>A valid support staff user.</returns>
        public static User GetValidSupportStaffUser(int id = 1)
        {
            var user = GetValidUser(id);
            user.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();
            return user;
        }

        /// <summary>
        /// Gets a super user to be considered valid in tests.
        /// </summary>
        /// <returns>Valid super user.</returns>
        public static User GetValidSuperUser()
        {
            var user = GetValidUser(ValidUserId, new List<Account>());
            user.SuperUser = true;
            user.Email = "super.user@nato.systems.ltd";
            return user;
        }

        /// <summary>
        /// Gets a user assigned with a valid account assigned.
        /// </summary>
        /// <returns>A populated user with accounts and groups.</returns>
        /// <param name="id">Optional Id to set.</param>
        public static User GetValidUserWithAccount(int id = 1)
        {
            return GetValidUser(id, new[] { AccountModels.CreateUserAccountLinkedToGroup(GroupModels.GetValidGroup()) });
        }
    }
}
