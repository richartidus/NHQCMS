using System.Collections.Generic;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock groups for use in tests.
    /// </summary>
    static class GroupModels
    {
        /// <summary>
        /// Gets a mocked C3 Board group.
        /// </summary>
        /// <returns>Mocked C3 Board group.</returns>
        private static Group GetC3Board()
        {
            var mockGroup = new Mock<Group>(4, "C3 Board");
            mockGroup.Object.GroupType = GroupType.Board;
            mockGroup.Object.DocumentPrefix = "AC/322";
            mockGroup.SetupGet(group => group.SupportStaff)
                .Returns(SupportStaffModels.GetMockedSupportStaff(300, "C3S Support Staff", "C3S"));
            mockGroup.SetupGet(group => group.Children).Returns(GetC3BoardChildren);

            return mockGroup.Object;
        }

        /// <summary>
        /// Gets the child groups for the C3 Board group.
        /// </summary>
        /// <returns>Collection of C3 Board child groups.</returns>
        private static ICollection<Group> GetC3BoardChildren()
        {
            var childGroups = new List<Group>
            {
                GetCaP1Cis()
            };

            return childGroups;
        }

        /// <summary>
        /// Gets a mocked CaP/1 CIS group.
        /// </summary>
        /// <returns>Mocked CaP/1 CIS group.</returns>
        private static Group GetCaP1Cis()
        {
            var mockGroup = new Mock<Group>(11, "CaP/1 CIS");
            mockGroup.Object.GroupType = GroupType.CAP;
            mockGroup.Object.DocumentPrefix = "AC/322(CP1)";
            mockGroup.SetupGet(group => group.SupportStaff)
                .Returns(SupportStaffModels.GetMockedSupportStaff(307, "CaP/1 CIS Support Staff", "CIS"));
            mockGroup.SetupGet(group => group.Parent).Returns(GetC3Board);
            mockGroup.SetupGet(group => group.Children).Returns(GetCaP1CisChildren);

            return mockGroup.Object;
        }

        /// <summary>
        /// Gets the child groups for the CaP/1 CIS group.
        /// </summary>
        /// <returns>Collection of CaP/1 CIS child groups.</returns>
        private static ICollection<Group> GetCaP1CisChildren()
        {
            var childGroups = new List<Group>
            {
                GetTdlCat()
            };

            return childGroups;
        }

        /// <summary>
        /// Gets a mocked TDL CaT group.
        /// </summary>
        /// <returns>Mocked TDL CaT group.</returns>
        public static Group GetTdlCat()
        {
            var mockGroup = new Mock<Group>(3, "TDL CaT");
            mockGroup.Object.GroupType = GroupType.CATLevel;
            mockGroup.Object.DocumentPrefix = "TDL";
            mockGroup.SetupGet(group => group.SupportStaff).Returns(SupportStaffModels.GetDataLinkSupportStaff);
            mockGroup.SetupGet(group => group.Parent).Returns(GetCaP1Cis);
            mockGroup.SetupGet(group => group.Children).Returns(new List<Group>()); //TDL CaT has no children, return empty list.

            return mockGroup.Object;
        }

        /// <summary>
        /// Gets a mocked LOS Comms CaT group.
        /// </summary>
        /// <returns>Mocked LOS Comms CaT group.</returns>
        public static Group GetLosCommsCat()
        {
            var mockGroup = new Mock<Group>(18, "LOS Comms CaT");
            mockGroup.Object.GroupType = GroupType.CATLevel;
            mockGroup.Object.DocumentPrefix = "LOS Comms";
            mockGroup.SetupGet(group => group.SupportStaff).Returns(SupportStaffModels.GetLosCommsCatSupportStaff);
            mockGroup.SetupGet(group => group.Parent).Returns(GetCaP1Cis);
            mockGroup.SetupGet(group => group.Children).Returns(new List<Group>()); //LOS Comms CaT has no children, return empty list.

            return mockGroup.Object;
        }
    }
}
