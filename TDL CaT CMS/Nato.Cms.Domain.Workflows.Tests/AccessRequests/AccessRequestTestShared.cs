using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Methods that are used throughout access request tests.
    /// </summary>
    static class AccessRequestTestShared
    {
        /// <summary>
        /// Gets a valid access request for use in testing.
        /// </summary>
        /// <returns>Access request containing valid data.</returns>
        public static IAccessRequest GetValidAccessRequest()
        {
            var validRequest = new AccessRequest
            {
                TitleId = 1,
                LastName = "Newman",
                FirstName = "Ben",
                NationId = 1,
                Status = User.Statuses.Industry,
                Organisation = "borwell Ltd.",
                Position = "Software Engineer",
                AddressLine1 = "Unit 32",
                AddressLine2 = "Malvern Hills Science Park",
                City = "Malvern",
                State = "Worcestershire",
                ZipCode = "WR14 3SZ",
                CountryId = 1,
                UserType = Account.Roles.User,
                GroupId = 1,
                Email = "Ben.Newman@borwell.com",
                Phone = "441684377980"
            };

            return validRequest;
        }
    }
}
