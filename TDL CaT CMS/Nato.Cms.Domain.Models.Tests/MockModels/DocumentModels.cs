using System;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock <see cref="Document"/> models for use in tests.
    /// </summary>
    public static class DocumentModels
    {
        /// <summary>
        /// Gets a valid Ac322 document.
        /// </summary>
        /// <param name="id">Id of the Ac322 document.</param>
        /// <returns>Valid Ac322 document</returns>
        public static Ac322Document GetValidAc322DocumentModel(int id = 1)
        {
           var document = new Ac322Document(
                DateTime.UtcNow.Year,
                1,
                Ac322DocumentSubType.Document,
                CommunityModels.GetValidCommunity(),
                GroupModels.GetValidCapabilityTeam(),
                UserModels.GetValidUser(),
                "Bl2342342342",
                DocumentOwnerModels.GetValidNatoBody(1),
                new PaperDocumentType("Type", false),
                id);

            document.NewRevision(ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());

            return document;
        }

        /// <summary>
        /// Gets a valid <see cref="ImsmDocument"/>.
        /// </summary>
        /// <returns>Valid document.</returns>
        public static ImsmDocument GetValidImsmDocument()
        {
            var document = new ImsmDocument(
                GroupModels.GetValidCapabilityTeam(),
                UserModels.GetValidUser(),
                "Bl2342342342",
                DocumentOwnerModels.GetValidNatoBody(1),
                new PaperDocumentType("Type", false),
                1);

            document.NewRevision(ClassificationModels.GetValidClassification(), ReleasabilityModels.GetValidReleasability());

            return document;
        }
    }
}
