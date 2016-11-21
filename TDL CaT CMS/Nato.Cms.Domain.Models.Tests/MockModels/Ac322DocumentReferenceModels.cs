using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="Ac322DocumentReference"/> models for use in tests.
    /// </summary>
    public static class Ac322DocumentReferenceModels
    {
        /// <summary>
        /// Gets a valid <see cref="Ac322DocumentReference"/> for use in tests.
        /// </summary>
        /// <returns>New valid model.</returns>
        public static Ac322DocumentReference GetValidAc322DocumentReference()
        {
            return new Ac322DocumentReference(
                DocumentModels.GetValidAc322DocumentModel(),
                RevisionModels.GetValidRevision(),
                1);
        }
    }
}
