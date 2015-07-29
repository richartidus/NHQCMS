using System;
using System.Linq;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mocked user models for use in tests.
    /// </summary>
    public static class UserModels
    {
        /// <summary>
        /// Gets a mock Industry user.
        /// </summary>
        /// <returns>Mocked user that belongs to the Industry status.</returns>
        public static User GetIndustryUser()
        {
            var mockUser = new Mock<User>(1);
            mockUser.Object.LastName = "Newman";
            mockUser.Object.FirstName = "Ben";
            mockUser.Object.Organisation = "borwell Ltd.";
            mockUser.Object.Position = "Software Engineer";
            mockUser.Object.Email = "ben.newman@borwell.com";
            mockUser.Object.AdditionalEmail = null;
            mockUser.Object.Phone = "441684377980";
            mockUser.Object.NsnDsn = null;
            mockUser.Object.Fax = null;
            mockUser.Object.City = "Malvern";
            mockUser.Object.ZipCode = "WR14 3SZ";
            mockUser.Object.State = "Worcestershire";
            mockUser.SetupGet(user => user.Nationality).Returns(NationModels.GetUnitedKingdom);
            mockUser.SetupGet(user => user.NatoRankTitle).Returns(NatoRankTitleModels.GetMr);
            mockUser.Object.AspNetMembershipId = new Guid("8d465d02-0cdc-43ee-b7fa-c85eeebbd33d");
            mockUser.SetupGet(user => user.Country).Returns(NationModels.GetUnitedKingdom);
            mockUser.Object.Status = User.Statuses.Industry;
            mockUser.Object.AddressLine1 = "Unit 32";
            mockUser.Object.AddressLine2 = "Malvern Hills Science Park";
            mockUser.Object.AddressLine3 = "Geraldine Road";

            mockUser.SetupGet(user => user.Accounts).Returns(() => AccountModels.GetAllMockAccounts().Where(account => account.User.Id == mockUser.Object.Id).ToList());

            return mockUser.Object;
        }
    }
}
