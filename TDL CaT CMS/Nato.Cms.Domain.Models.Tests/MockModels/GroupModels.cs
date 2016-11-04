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
        /// The ID of the valid Capability Team group provided.
        /// </summary>
        private const int ValidCapabilityTeamGroupId = 2;

        /// <summary>
        /// Gets a group that is considered to be valid for use in tests.
        /// </summary>
        /// <returns>Valid group model.</returns>
        /// <remarks>
        /// Parameterless overload so sample capability teams can be lazy loaded and not cause errors.
        /// </remarks>
        public static Group GetValidGroup()
        {
            return new Group("Valid Group", ValidGroupId)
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
        public static Mock<Group> GetValidGroupMock(int id)
        {
            var mockGroup = new Mock<Group>("Valid Group", id);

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
        public static Group GetInvalidGroup()
        {
            return new Group("Invalid Group", 2)
            {
                Accounts = new List<Account>()
            };
        }

        /// <summary>
        /// Gets a board level group that is considered to be valid for use in tests.
        /// </summary>
        /// <returns>Valid board level group.</returns>
        public static Group GetValidBoardGroup()
        {
            var panelGroup = GetValidGroup();

            // Make the group board level.
            panelGroup.GroupType = GroupType.Board;
            panelGroup.Name = "Board Group";
            panelGroup.FullName = "Board Level Group";

            // Add child capability team to the board.
            panelGroup.Children.Add(GetValidCapabilityTeamGroup());

            return panelGroup;
        }

        /// <summary>
        /// Gets a capability team level group that is considered valid for use in tests.
        /// </summary>
        /// <returns>Valid capability team level group.</returns>
        public static Group GetValidCapabilityTeamGroup()
        {
            var group = GetValidGroup();
            group.Name = "Valid Capability Team";
            group.FullName = "Valid Capability Team Full Name";

            // Add a subordinate group to the capability team.
            group.Children.Add(GetValidGroup());

            return group;
        }
    }
}
