using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Models.Domain;
using Nato.Cms.Domain.Repositories.Exceptions;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extensions for the releasability repository.
    /// </summary>
    public static class ReleasabilityRepository
    {
        /// <summary>
        /// The name of the Originators Choice releasability in the database.
        /// </summary>
        private const string ORIGINATORS_CHOICE = "Originators Choice";

        /// <summary>
        /// Gets the Originators Choice releasability from the database.
        /// </summary>
        /// <param name="repository">Releasability repository to use for data access.</param>
        /// <returns>Originators Choice releasability.</returns>
        public static Releasability GetOriginatorsChoice(this GenericRepository<Releasability> repository)
        {
            var originatorsChoice = repository
                .Get(releasability => releasability.Name == ORIGINATORS_CHOICE)
                .FirstOrDefault();

            if (originatorsChoice == null)
            {
                throw new EntityNotFoundException(
                    "Originators Choice releasability could not be found in the repository.");
            }

            return originatorsChoice;
        }

        /// <summary>
        /// Gets all displayable releasabilities for use in drop-downs.
        /// </summary>
        /// <param name="repository">The releasability repository being extended.</param>
        /// <returns>List of releasabilities that should be used in views.</returns>
        public static IEnumerable<Releasability> GetDisplayableReleasabilities(
            this GenericRepository<Releasability> repository)
        {
            return repository.Get(releasability => !releasability.OriginatorsChoice);
        }
    }
}
