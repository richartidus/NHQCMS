using System.Collections.Generic;
using Moq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock groups for use in tests.
    /// </summary>
    public static class GroupModels
    {
        /// <summary>
        /// The id of the valid group provided.
        /// </summary>
        private const int ValidGroupId = 1;

        /// <summary>
        /// Gets a group that is considered to be valid for use in tests.
        /// </summary>
        /// <returns>Valid group model.</returns>
        /// <remarks>
        /// Parameterless overload so sample capability teams can be lazy loaded and not cause errors.
        /// </remarks>
        public static CapabilityTeam GetValidCapabilityTeam()
        {
            return new CapabilityTeam("Valid Group", ValidGroupId)
            {
                FullName = "Valid Group Full Name",
                DocumentPrefix = "VGF",
                GroupType = GroupType.CATLevel,
                Accounts = new List<Account> { AccountModels.GetValidAccount(AccountRole.GroupManager) },
                SupportStaff = DocumentOwnerModels.GetValidSupportStaff(),
                Meetings = new List<Meeting>() { MeetingModels.GetValidMeeting() }
            };
        }

        /// <summary>
        /// Gets a group that is considered to be valid for use in tests.
        /// </summary>
        /// <param name="id">ID for the sample group.</param>
        /// <returns>Valid group model.</returns>
        public static Mock<CapabilityTeam> GetValidCapabilityTeamMock(int id)
        {
            var mockGroup = new Mock<CapabilityTeam>("Valid Group", id);

            mockGroup.SetupAllProperties();
            mockGroup.Object.FullName = "Valid Group Full Name";
            mockGroup.Object.DocumentPrefix = "VGF";
            mockGroup.Object.GroupType = GroupType.CATLevel;
            mockGroup.SetupGet(group => group.Accounts).Returns(new[] { AccountModels.GetValidAccount(AccountRole.GroupManager) });
            mockGroup.SetupGet(group => group.SupportStaff).Returns(DocumentOwnerModels.GetValidSupportStaff);
            mockGroup.SetupGet(group => group.Meetings).Returns(new List<Meeting>() { MeetingModels.GetValidMeeting() });

            return mockGroup;
        }

        /// <summary>
        /// Gets a group that is considered to be invalid for use in tests.
        /// </summary>
        /// <returns>Invalid group model.</returns>
        public static CapabilityTeam GetInvalidGroup()
        {
            return new CapabilityTeam("Invalid Group", 2)
            {
                Accounts = new List<Account>()
            };
        }
    }
}
