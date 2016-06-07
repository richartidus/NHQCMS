using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock groups for use in tests.
    /// </summary>
    public static class GroupModels
    {
        /// <summary>
        /// The id of the invalid group provided.
        /// </summary>
        private const int InvalidGroupId = 2;

        /// <summary>
        /// The id of the valid group provided.
        /// </summary>
        private const int ValidGroupId = 1;

        /// <summary>
        /// Gets a group that is considered to be valid for use in tests.
        /// </summary>
        /// <returns>Valid group model.</returns>
        public static CapabilityTeam GetValidCapabilityTeam()
        {
            return new CapabilityTeam("Valid Group", ValidGroupId)
            {
                FullName = "Valid Group Full Name",
                DocumentPrefix = "VGF",
                GroupType = GroupType.CATLevel,
                Accounts = new[] { AccountModels.GetValidAccount(Role.GroupManager) },
                SupportStaff = DocumentOwnerModels.GetValidSupportStaff(),
                Meetings = new List<Meeting>() { MeetingModels.GetValidMeeting() }
            };
        }

        /// <summary>
        /// Gets a group that is considered to be invalid for use in tests.
        /// </summary>
        /// <returns>Invalid group model.</returns>
        public static CapabilityTeam GetInvalidGroup()
        {
            return new CapabilityTeam("Invalid Group", InvalidGroupId)
            {
                Accounts = new List<Account>()
            };
        }
    }
}
