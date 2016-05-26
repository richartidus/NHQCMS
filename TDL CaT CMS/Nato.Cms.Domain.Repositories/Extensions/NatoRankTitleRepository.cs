using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="GenericRepository{NatoRankTitle}"/>.
    /// </summary>
    public static class NatoRankTitleRepository
    {
        /// <summary>
        /// Gets only ranks or only titles.
        /// </summary>
        /// <param name="repository">The repository this extension will be applied to.</param>
        /// <param name="rankOrTitle">Whether to return only ranks or only titles.</param>
        /// <returns>Filtered <see cref="NatoRankTitle"/> based on passed argument.</returns>
        public static IEnumerable<NatoRankTitle> GetByRankOrTitle(
            this GenericRepository<NatoRankTitle> repository, RankTitle rankOrTitle)
        {
            return repository.Get(natoRankTitle => natoRankTitle.RankOrTitle == rankOrTitle);
        }
    }
}
