using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Test class for classes that derive from the <see cref="DocumentOwner"/> class.
    /// </summary>
    public static class DocumentOwnerModels
    {
        /// <summary>
        /// The id of the valid group provided.
        /// </summary>
        private const int ValidGroupId = 1;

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
        /// <param name="id">Id for the sample model to use.</param>
        /// <returns>Support staff that is considered valid in tests.</returns>
        public static SupportStaff GetValidSupportStaff(int id)
        {
            return new SupportStaff("A Support Staff", "SS", id);
        }

        /// <summary>
        /// Gets a <see cref="SupportStaff"/> which is considered to be valid in tests.
        /// </summary>
        /// <param name="id">Id for the sample model to use.</param>
        /// <returns>Support staff that is considered valid in tests.</returns>
        public static SupportStaff GetValidSupportStaff()
        {
            return GetValidSupportStaff(ValidGroupId);
        }
    }
}
