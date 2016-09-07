using Nato.Cms.Domain.Repositories.Extensions;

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
        /// Gets a mock <see cref="Releasability"/> which is the Originators Choice releasability.
        /// </summary>
        /// <returns>Originators Choice releasability for use in tests.</returns>
        public static Releasability GetOriginatorsChoiceReleasability()
        {
            // Id used in tests for Originators Choice.
            const int originatorsChoiceTestId = 99999;

            var originatorsChoiceReleasability = GetValidReleasability(originatorsChoiceTestId);
            originatorsChoiceReleasability.Name = ReleasabilityRepository.ORIGINATORS_CHOICE;
            originatorsChoiceReleasability.OriginatorsChoice = true;

            return originatorsChoiceReleasability;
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
