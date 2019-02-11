using Moq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocks <see cref="Nhqc3sGlobalRole"/> for use in tests.
    /// </summary>
    public static class Nhqc3sGlobalRoleModels
    {
        /// <summary>
        /// Method for getting a <see cref="Nhqc3sGlobalRole"/> for use in tests.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to set.</param>
        /// <param name="globalRole">The <see cref="GlobalRole"/> to set.</param>
        /// <returns>A <see cref="Nhqc3sGlobalRole"/> for use in tests.</returns>
        public static Nhqc3sGlobalRole GetNhqc3sGlobalRole(int id = 1, GlobalRole globalRole = GlobalRole.Director)
        {
            return new Nhqc3sGlobalRole()
            {
                User = UserModels.GetValidSupportStaffUser(id),
                UserId = id,
                Role = globalRole
            };
        }

        /// <summary>
        /// Method for getting a mock <see cref="Nhqc3sGlobalRole"/> for use in tests.
        /// </summary>
        /// <param name="id">The Id of the <see cref="User"/> to set.</param>
        /// <param name="globalRole">The <see cref="GlobalRole"/> to set.</param>
        /// <returns>A mock <see cref="Nhqc3sGlobalRole"/> for use in tests.</returns>
        public static Mock<Nhqc3sGlobalRole> GetMockNhqc3sGlobalRole(int id = 1, GlobalRole globalRole = GlobalRole.Director)
        {
            var mockGlobalRole = new Mock<Nhqc3sGlobalRole>();
            mockGlobalRole.Object.Role = globalRole;
            mockGlobalRole.Object.UserId = id;
            mockGlobalRole.Object.User = UserModels.GetValidSupportStaffUser(id);
            return mockGlobalRole;
        }
    }
}
