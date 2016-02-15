using Moq;
using Nato.Cms.Domain.Repositories.Tests.Mocks;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Services.Tests.MockModels
{
    /// <summary>
    /// Mock SystemUser models for use in tests.
    /// </summary>
    public static class SystemUserModels
    {
        /// <summary>
        /// Gets a system user for the user returned by UserModels.GetValidUser().
        /// </summary>
        /// <returns>Mock SystemUser for use in tests.</returns>
        public static SystemUser GetValidSystemUser()
        {
            var mockMembershipService = new Mock<IMembershipService>();
            return new SystemUser(
                null, 
                null, 
                UserModels.GetValidUser(), 
                UnitOfWorkMocks.GetValidUnitOfWork(), 
                mockMembershipService.Object);
        }
    }
}
