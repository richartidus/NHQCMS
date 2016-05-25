namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="McmDocument"/> models for use in tests.
    /// </summary>
    internal static class McmDocumentModels
    {
        /// <summary>
        /// Gets an <see cref="McmDocument"/> which is considered to be valid in tests.
        /// </summary>
        /// <returns>MCM Document that is considered valid in tests.</returns>
        public static McmDocument GetValidMcmDocument()
        {
            return new McmDocument(
                GroupModels.GetValidCapabilityTeam(),
                UserModels.GetValidUser(),
                "MCM-0032-2016",
                DocumentOwnerModels.GetValidSupportStaff(),
                DocumentTypeModels.GetValidImsDocumentType());
        }
    }
}
