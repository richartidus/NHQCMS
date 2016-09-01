namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample releasabilities for use in tests.
    /// </summary>
    public static class ReleasabilityModels
    {
        /// <summary>
        /// Gets a releasability considered to be valid in tests.
        /// </summary>
        /// <param name="id">Id of the releasability.</param>
        /// <returns>Releasability named "Valid Releasability".</returns>
        public static Releasability GetValidReleasability(int id = 1)
        {
            var validReleasability = new Releasability("Valid Releasability", id);
            validReleasability.Nations.Add(NationModels.GetValidNation());
            return validReleasability;
        }

        /// <summary>
        /// Gets a releasability considered to be invalid in tests.
        /// </summary>
        /// <param name="id">Id of the releasability.</param>
        /// <returns>Releasability named "Invalid Releasability".</returns>
        public static Releasability GetInvalidReleasability(int id = 2)
        {
            return new Releasability("Invalid Releasability", id);
        }
    }
}
