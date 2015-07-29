using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Gets sample support staff models for use in tests.
    /// </summary>
    static class SupportStaffModels
    {
        /// <summary>
        /// Creates a mocked support staff model.
        /// </summary>
        /// <param name="id">The database ID of the support staff.</param>
        /// <param name="name">The name of the support staff.</param>
        /// <param name="abbreviation">The abbreviation for the support staff group (used in document numbers).</param>
        /// <returns>Mocked support staff object.</returns>
        public static SupportStaff GetMockedSupportStaff(int id, string name, string abbreviation)
        {
            var mockSupportStaff = new Mock<SupportStaff>(name, id);
            mockSupportStaff.Object.Abbreviation = abbreviation;

            return mockSupportStaff.Object;
        }

        /// <summary>
        /// Gets the Data Link Support Staff support staff.
        /// </summary>
        /// <returns>Mocked Data Link Support Staff.</returns>
        public static SupportStaff GetDataLinkSupportStaff()
        {
            return GetMockedSupportStaff(308, "Data Link Support Staff", "DLS");
        }

        public static SupportStaff GetLosCommsCatSupportStaff()
        {
            return GetMockedSupportStaff(315, "LOS Comms CaT Support Staff", "LCS");
        }
    }
}
