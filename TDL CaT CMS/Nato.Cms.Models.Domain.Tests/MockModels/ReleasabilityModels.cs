namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample releasabilities for use in tests.
    /// </summary>
    public static class ReleasabilityModels
    {
        /// <summary>
        /// Gets a releasability considered to be valid in tests.
        /// </summary>
        /// <returns>Releasability named "Valid Releasability".</returns>
        public static Releasability GetValidReleasability()
        {
            const int VALID_RELEASABILITY_ID = 1;
            var validReleasability = new Releasability("Valid Releasability", VALID_RELEASABILITY_ID);
            validReleasability.Nations.Add(NationModels.GetValidNation());
            return validReleasability;
        }

        /// <summary>
        /// Gets a releasability considered to be invalid in tests.
        /// </summary>
        /// <returns>Releasability named "Invalid Releasability".</returns>
        public static Releasability GetInvalidReleasability()
        {
            const int INVALID_RELEASABILITY_ID = 2;
            return new Releasability("Invalid Releasability", INVALID_RELEASABILITY_ID);
        }
    }
}
