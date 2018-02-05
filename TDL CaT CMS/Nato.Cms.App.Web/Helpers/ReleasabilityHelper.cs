using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helper for <see cref="Releasability"/> construction.
    /// </summary>
    public class ReleasabilityHelper
    {
        /// <summary>
        /// Gets the ID to use for the Originators Choice releasability option.
        /// </summary>
        public const int OriginatorsChoiceId = -1;

        /// <summary>
        /// Repository for <see cref="Releasability"/> entities.
        /// </summary>
        private readonly GenericRepository<Releasability> _releasabilityRepository;

        /// <summary>
        /// User performing the operation.
        /// </summary>
        private readonly User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityHelper"/> class.
        /// </summary>
        /// <param name="user">User performing the operation.</param>
        /// <param name="releasabilityRepository">Repository for <see cref="Releasability"/> entities.</param>
        public ReleasabilityHelper(User user, GenericRepository<Releasability> releasabilityRepository)
        {
            _user = user;
            _releasabilityRepository = releasabilityRepository;
        }

        /// <summary>
        /// Gets a SelectList of releasabilities ordered by name.
        /// </summary>
        /// <returns>SelectList of releasabilities ordered by name.</returns>
        public SelectList GetReleasabilitiesSelectList()
        {
            var releasabilitiesList = BuildSelectListFromReleasabilities(GetReleasabilitiesChoicesForCurrentUser());
            return releasabilitiesList;
        }

        /// <summary>
        /// Generate select list of <see cref="Releasability"/> entities, within a <see cref="SelectList"/>, for the given document.
        /// </summary>
        /// <param name="document">
        /// <see cref="Document"/> to retrieve <see cref="SelectList"/> containing <see cref="Releasability"/> entities.
        /// </param>
        /// <returns><see cref="SelectList"/> containing <see cref="Releasability"/> entities for the provided <see cref="Document"/>.</returns>
        public SelectList GetReleasabilitiesSelectListForDocument(Document document)
        {
            var releasabilitiesList = GetReleasabilitiesChoicesForCurrentUser().ToList();

            if (document.Releasability.OriginatorsChoice)
            {
                releasabilitiesList.Add(document.Releasability);
            }

            return BuildSelectListFromReleasabilities(releasabilitiesList);
        }

        /// <summary>
        /// Builds the <see cref="SelectList"/> of <see cref="Releasability"/> entities.
        /// </summary>
        /// <param name="releasabilities">Releasabilities to construct <see cref="SelectList"/> with.</param>
        /// <returns><see cref="SelectList"/> of <see cref="Releasability"/> entities.</returns>
        private SelectList BuildSelectListFromReleasabilities(IEnumerable<Releasability> releasabilities)
        {
            return new SelectList(releasabilities.OrderBy(r => r.DisplayName), "Id", "DisplayName");
        }

        /// <summary>
        /// Gets a list of releasabilities that the current user can choose from when creating a document.
        /// </summary>
        /// <returns>List of releasabilities the user can choose.</returns>
        private IEnumerable<Releasability> GetReleasabilitiesChoicesForCurrentUser()
        {
            var choices = _releasabilityRepository.GetDisplayableReleasabilities()
                .Where(
                    releasability =>
                        _user.Nationality.IsInReleasability(releasability));

            return choices;
        }
    }
}
