using System;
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
            mockUser.SetupAllProperties();
            mockUser.Object.AspNetMembershipId = new Guid("8d465d02-0cdc-43ee-b7fa-c85eeebbd33d");
            mockUser.Object.FirstName = "Ben";
            mockUser.Object.LastName = "Newman";
            mockUser.Object.Email = "ben.newman@borwell.com";
            mockUser.Object.AddressLine1 = "Unit 32";
            mockUser.Object.AddressLine2 = "Malvern Hills Science Park";
            mockUser.Object.AddressLine3 = "Geraldine Road";
            mockUser.Object.City = "Malvern";
            mockUser.Object.State = "Worcestershire";
            mockUser.Object.ZipCode = "WR14 3SZ";
            mockUser.Object.Organisation = "borwell Ltd.";
            mockUser.Object.Position = "Software Engineer";
            mockUser.Object.Status = User.Statuses.Industry;
            mockUser.SetupGet(user => user.AssociatedBody).Returns(NationModels.GetUnitedKingdom);
            mockUser.SetupGet(user => user.Country).Returns(NationModels.GetUnitedKingdom);
            mockUser.SetupGet(user => user.Nationality).Returns(NationModels.GetUnitedKingdom);

            return mockUser.Object;
        }
    }
}
