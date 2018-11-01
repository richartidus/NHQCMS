using Moq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocks <see cref="CmsGlobalRole"/> for use in tests.
    /// </summary>
    public static class CmsGlobalRoleModels
    {
        /// <summary>
        /// Method for getting a <see cref="CmsGlobalRole"/> for use in tests.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to set.</param>
        /// <param name="globalRole">The <see cref="GlobalRole"/> to set.</param>
        /// <returns>A <see cref="CmsGlobalRole"/> for use in tests.</returns>
        public static CmsGlobalRole GetCmsGlobalRole(int id = 1, GlobalRole globalRole = GlobalRole.Director)
        {
            return new CmsGlobalRole()
            {
                User = UserModels.GetValidSupportStaffUser(id),
                UserId = id,
                Role = globalRole
            };
        }

        /// <summary>
        /// Method for getting a mock <see cref="CmsGlobalRole"/> for use in tests.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to set.</param>
        /// <param name="globalRole">The <see cref="GlobalRole"/> to set.</param>
        /// <returns>A mock <see cref="CmsGlobalRole"/> for use in tests.</returns>
        public static Mock<CmsGlobalRole> GetMockCmsGlobalRole(int id = 1, GlobalRole globalRole = GlobalRole.Director)
        {
            var mockGlobalRole = new Mock<CmsGlobalRole>();
            mockGlobalRole.Object.Role = globalRole;
            mockGlobalRole.Object.UserId = id;
            mockGlobalRole.Object.User = UserModels.GetValidSupportStaffUser(id);
            return mockGlobalRole;
        }
    }
}
