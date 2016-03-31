using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Helpers
{
    public class ReleasabilityHelper
    {
        private GenericRepository<Releasability> m_releasabilityRepository;

        private SystemUser m_user;

        public ReleasabilityHelper(SystemUser user, GenericRepository<Releasability> releasabilityRepository)
        {
            m_user = user;
            m_releasabilityRepository = releasabilityRepository;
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
        /// Builds the select list of releasabilties
        /// </summary>
        /// <param name="releasabilities">Releasabilities</param>
        /// <returns></returns>
        private SelectList BuildSelectListFromReleasabilities(IEnumerable<Releasability> releasabilities)
        {
            return new SelectList(releasabilities.OrderBy(r => r.DisplayName), "Id", "DisplayName");
        }

        /// <summary>
        /// Generate select list of releasabilities for the given document
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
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
        /// Gets a list of releasabilities that the current user can choose from when creating a document.
        /// </summary>
        /// <returns>List of releasabilities the user can choose.</returns>
        private IEnumerable<Releasability> GetReleasabilitiesChoicesForCurrentUser()
        {
            var choices = m_releasabilityRepository.GetDisplayableReleasabilities()
                .Where(
                    releasability =>
                        m_user.CmsUser.Nationality.IsInReleasability(releasability) ||
                        releasability.Id == m_releasabilityRepository.GetOriginatorsChoice().Id);

            return choices;
        }
    }
}
