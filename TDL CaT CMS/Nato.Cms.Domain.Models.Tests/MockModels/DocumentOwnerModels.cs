namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Test class for classes that derive from the <see cref="DocumentOwner"/> class.
    /// </summary>
    public static class DocumentOwnerModels
    {
        /// <summary>
        /// Return a valid new <see cref="NatoBody"/> for test cases.
        /// </summary>
        /// <param name="natoBodyId">Id of the NATO body, which will be used to construct the object.</param>
        /// <returns>Test <see cref="NatoBody"/> for test cases.</returns>
        public static NatoBody GetValidNatoBody(int natoBodyId)
        {
            return new NatoBody("New Body", natoBodyId);
        }

        /// <summary>
        /// Gets a <see cref="SupportStaff"/> which is considered to be valid in tests.
        /// </summary>
        /// <returns>Support staff that is considered valid in tests.</returns>
        public static SupportStaff GetValidSupportStaff()
        {
            return new SupportStaff("A Support Staff", 1)
            {
                Group = GroupModels.GetValidGroup()
            };
        }
    }
}
